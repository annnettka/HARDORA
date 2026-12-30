using System.Collections.Concurrent;
using System.Net;
using System.Threading.Channels;
using CompZona.Api.Data;
using CompZona.Api.Features.Chat;
using CompZona.Api.Models;
using CompZona.Api.Options;
using CompZona.Api.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Npgsql;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Xunit;

namespace CompZona.Api.Tests;

public sealed class TelegramPollingTests
{
    private const long SupportChat = -100123456;
    private static readonly IOptions<TelegramChatOptions> Settings = Microsoft.Extensions.Options.Options.Create(
        new TelegramChatOptions { Enabled = true, BotToken = "123456:synthetic-test-only", SupportChatId = SupportChat });

    [PostgresFact]
    public async Task ConcurrentAcquisitionGrantsOnlyOneSessionAndDisposalReleasesIt()
    {
        await using var fixture = await Database.CreateAsync();
        using var deadline = Deadline();
        var store = fixture.Store();
        var contenders = await Task.WhenAll(store.TryAcquireAsync(deadline.Token), store.TryAcquireAsync(deadline.Token));
        var owner = Assert.Single(contenders, item => item is not null)!;
        try
        {
            Assert.Equal(0, await owner.ReadOffsetAsync(deadline.Token));
            Assert.Null(await store.TryAcquireAsync(deadline.Token));
            await owner.VerifyOwnershipAsync(deadline.Token);
        }
        finally { await owner.DisposeAsync(); }
        await using var successor = await store.TryAcquireAsync(deadline.Token);
        Assert.NotNull(successor);
        Assert.Equal(0, await successor.ReadOffsetAsync(deadline.Token));
    }

    [PostgresFact]
    public async Task HostedPollersCompeteDeduplicateAndTakeOverAfterGracefulShutdown()
    {
        await using var fixture = await Database.CreateAsync();
        await fixture.SeedChatsAsync();
        using var deadline = Deadline();
        await using var first = new Poller(fixture.Store());
        await using var second = new Poller(fixture.Store());
        await first.Service.StartAsync(deadline.Token);
        var request = await first.Source.NextAsync(deadline.Token);
        Assert.Equal(0, request.Offset);
        await second.Service.StartAsync(deadline.Token);
        await second.Log.Standby.Task.WaitAsync(deadline.Token); // A real competing lock attempt completed.
        Assert.Equal(0, second.Source.RequestCount);
        request.Complete(Reply(101, 501, 22, "guest two"), Reply(100, 500, 11, "guest one"), Reply(100, 500, 11, "duplicate"));
        request = await first.Source.NextAsync(deadline.Token);
        Assert.Equal(102, request.Offset);
        request.Complete(Reply(102, 500, 11, "same message, different update"));
        request = await first.Source.NextAsync(deadline.Token);
        Assert.Equal(103, request.Offset);

        await first.Service.StopAsync(deadline.Token);
        await request.Cancelled.Task.WaitAsync(deadline.Token);
        var takeover = await second.Source.NextAsync(deadline.Token);
        Assert.Equal(103, takeover.Offset);
        takeover.Complete(Reply(103, 502, 22, "after takeover"));
        Assert.Equal(104, (await second.Source.NextAsync(deadline.Token)).Offset);
        await second.Service.StopAsync(deadline.Token);

        await using var db = fixture.Context();
        var replies = await db.ChatMessages.Where(item => item.Direction == ChatMessageDirection.AdminToUser).OrderBy(item => item.Id).ToListAsync();
        Assert.Equal(3, replies.Count);
        Assert.Equal(fixture.FirstGuest, replies[0].SessionId);
        Assert.Equal(fixture.SecondGuest, replies[1].SessionId);
        Assert.Equal(fixture.SecondGuest, replies[2].SessionId);
        Assert.Equal(4, await db.Set<TelegramUpdateReceipt>().CountAsync());
        Assert.Equal(104, (await db.Set<TelegramPollingCheckpoint>().SingleAsync()).NextOffset);
        await using var released = await fixture.Store().TryAcquireAsync(deadline.Token);
        Assert.NotNull(released);
    }

    [PostgresFact]
    public async Task DatabaseConnectionLossCancelsLongPollAndOldSessionCannotCommit()
    {
        await using var fixture = await Database.CreateAsync();
        await fixture.SeedChatsAsync();
        using var deadline = Deadline();
        await using var poller = new Poller(fixture.Store());
        await poller.Service.StartAsync(deadline.Token);
        var request = await poller.Source.NextAsync(deadline.Token);
        await fixture.SqlAsync("""
            SELECT pg_terminate_backend(pid, 5000) FROM pg_stat_activity
            WHERE datname = current_database() AND application_name = 'CompZona.TelegramPolling'
            """);
        await using var successor = await fixture.Store().TryAcquireAsync(deadline.Token);
        Assert.NotNull(successor);
        await request.Cancelled.Task.WaitAsync(deadline.Token); // The ownership heartbeat detected the broken session.
        await successor.ProcessAsync(Reply(100, 500, 11, "recovered"), deadline.Token);
        Assert.Equal(101, await successor.ReadOffsetAsync(deadline.Token));
        await poller.Service.StopAsync(deadline.Token);
        await using var db = fixture.Context();
        Assert.Single(await db.ChatMessages.Where(item => item.Direction == ChatMessageDirection.AdminToUser).ToListAsync());

        var oldPid = successor.BackendProcessId;
        await fixture.SqlAsync($"SELECT pg_terminate_backend({oldPid}, 5000)");
        await Assert.ThrowsAnyAsync<Exception>(() => successor.ProcessAsync(Reply(101, 501, 22, "stale owner"), deadline.Token));
        await using var next = await fixture.Store().TryAcquireAsync(deadline.Token);
        Assert.NotNull(next);
        Assert.Equal(101, await next.ReadOffsetAsync(deadline.Token));
        await next.ProcessAsync(Reply(101, 501, 22, "new owner"), deadline.Token);
        Assert.Equal(2, await db.ChatMessages.CountAsync(item => item.Direction == ChatMessageDirection.AdminToUser));
    }

    [PostgresFact]
    public async Task RestartUsesDurableCheckpointAndIgnoresRepeatedUpdateIdentifiers()
    {
        await using var fixture = await Database.CreateAsync();
        await fixture.SeedChatsAsync();
        using var deadline = Deadline();
        await using (var owner = await fixture.Store().TryAcquireAsync(deadline.Token))
        {
            Assert.NotNull(owner);
            await owner.ProcessAsync(Reply(700, 500, 11, "committed"), deadline.Token);
        }
        await using var poller = new Poller(fixture.Store());
        await poller.Service.StartAsync(deadline.Token);
        var request = await poller.Source.NextAsync(deadline.Token);
        Assert.Equal(701, request.Offset);
        request.Complete(Reply(700, 999, 22, "same update must not reach another guest"));
        Assert.Equal(701, (await poller.Source.NextAsync(deadline.Token)).Offset);
        await using var db = fixture.Context();
        Assert.Single(await db.Set<TelegramUpdateReceipt>().ToListAsync());
        var reply = await db.ChatMessages.SingleAsync(item => item.Direction == ChatMessageDirection.AdminToUser);
        Assert.Equal(fixture.FirstGuest, reply.SessionId);
        Assert.Equal("committed", reply.Text);
    }

    [PostgresFact]
    public async Task ProcessingFailureDoesNotAdvanceOrSkipAndRetriesTheWholeUncommittedSuffix() =>
        await AssertFailureRecoveryAsync(checkpointFailure: false);

    [PostgresFact]
    public async Task CheckpointFailureRollsBackTheAlreadySavedReplyAndReceipt() =>
        await AssertFailureRecoveryAsync(checkpointFailure: true);

    private static async Task AssertFailureRecoveryAsync(bool checkpointFailure)
    {
        await using var fixture = await Database.CreateAsync();
        await fixture.SeedChatsAsync();
        using var deadline = Deadline();
        await using var poller = new Poller(fixture.Store());
        await poller.Service.StartAsync(deadline.Token);
        var request = await poller.Source.NextAsync(deadline.Token);
        var table = checkpointFailure ? "TelegramPollingCheckpoints" : "ChatMessages";
        var action = checkpointFailure ? "UPDATE" : "INSERT";
        await fixture.SqlAsync($$"""
            CREATE FUNCTION test_polling_failure() RETURNS trigger LANGUAGE plpgsql AS $body$
            BEGIN RAISE EXCEPTION 'synthetic-private-transcript-and-token'; END; $body$;
            CREATE TRIGGER test_polling_failure BEFORE {{action}} ON "{{table}}"
                FOR EACH ROW EXECUTE FUNCTION test_polling_failure();
            """);
        request.Complete(Reply(101, 501, 22, "second"), Reply(100, 500, 11, "first"));
        var retry = await poller.Source.NextAsync(deadline.Token);
        Assert.Equal(0, retry.Offset);
        await using var db = fixture.Context();
        Assert.Empty(await db.ChatMessages.Where(item => item.Direction == ChatMessageDirection.AdminToUser).ToListAsync());
        Assert.Empty(await db.Set<TelegramUpdateReceipt>().ToListAsync());
        Assert.Equal(0, (await db.Set<TelegramPollingCheckpoint>().SingleAsync()).NextOffset);
        await fixture.SqlAsync($"DROP TRIGGER test_polling_failure ON \"{table}\"; DROP FUNCTION test_polling_failure()");
        retry.Complete(Reply(101, 501, 22, "second"), Reply(100, 500, 11, "first"));
        Assert.Equal(102, (await poller.Source.NextAsync(deadline.Token)).Offset);
        Assert.Equal(2, await db.ChatMessages.CountAsync(item => item.Direction == ChatMessageDirection.AdminToUser));
        Assert.Equal(2, await db.Set<TelegramUpdateReceipt>().CountAsync());
        Assert.DoesNotContain(poller.Log.Messages, text => text.Contains("synthetic-private") || text.Contains("synthetic-test-only"));
    }

    [PostgresFact]
    public async Task IdleCheckpointAcceptsLowerRandomIdentifiersAndRetainsDeduplication()
    {
        await using var fixture = await Database.CreateAsync();
        await fixture.SeedChatsAsync();
        using var deadline = Deadline();
        await using (var owner = await fixture.Store().TryAcquireAsync(deadline.Token))
        {
            Assert.NotNull(owner);
            await owner.ProcessAsync(Reply(900000, 500, 11, "before idle"), deadline.Token);
        }
        await using var db = fixture.Context();
        await db.Set<TelegramPollingCheckpoint>().ExecuteUpdateAsync(update => update.SetProperty(item => item.LastUpdateAtUtc, DateTime.UtcNow.AddDays(-6.5)));
        await using var restarted = await fixture.Store().TryAcquireAsync(deadline.Token);
        Assert.NotNull(restarted);
        Assert.Equal(0, await restarted.ReadOffsetAsync(deadline.Token));
        await restarted.ProcessAsync(Reply(20, 501, 22, "after idle"), deadline.Token);
        Assert.Equal(21, await restarted.ReadOffsetAsync(deadline.Token));
        await restarted.ProcessAsync(Reply(20, 501, 22, "duplicate after idle"), deadline.Token);
        Assert.Equal(2, await db.Set<TelegramUpdateReceipt>().CountAsync());
        Assert.Equal(2, await db.ChatMessages.CountAsync(item => item.Direction == ChatMessageDirection.AdminToUser));
    }

    [PostgresFact]
    public async Task IncomingFiltersPreserveAssociationAndConfigurationMismatchFailsClosed()
    {
        await using var fixture = await Database.CreateAsync();
        await fixture.SeedChatsAsync();
        using var deadline = Deadline();
        await using (var owner = await fixture.Store().TryAcquireAsync(deadline.Token))
        {
            Assert.NotNull(owner);
            var wrongChat = Reply(1, 501, 11, "wrong chat"); wrongChat.Message!.Chat.Id = SupportChat - 1;
            var bot = Reply(2, 502, 11, "bot"); bot.Message!.From!.IsBot = true;
            var noReply = Reply(3, 503, 11, "not a reply"); noReply.Message!.ReplyToMessage = null;
            var noText = Reply(4, 504, 11, " ");
            foreach (var update in new[] { wrongChat, bot, noReply, noText, Reply(5, 505, 999, "unmapped"), new Update { Id = 6 } })
                await owner.ProcessAsync(update, deadline.Token);
            await owner.ProcessAsync(Reply(7, 506, 22, "correct guest"), deadline.Token);
        }
        await using var db = fixture.Context();
        var response = await db.ChatMessages.SingleAsync(item => item.Direction == ChatMessageDirection.AdminToUser);
        Assert.Equal(fixture.SecondGuest, response.SessionId);
        Assert.Equal(7, await db.Set<TelegramUpdateReceipt>().CountAsync());
        var changed = Microsoft.Extensions.Options.Options.Create(new TelegramChatOptions
        { Enabled = true, BotToken = Settings.Value.BotToken, SupportChatId = SupportChat - 1 });
        await Assert.ThrowsAsync<InvalidOperationException>(() => new TelegramPollingStore(fixture.Connection, changed).TryAcquireAsync(deadline.Token));
        await using var correct = await fixture.Store().TryAcquireAsync(deadline.Token);
        Assert.NotNull(correct); // A rejected configuration did not retain the lock.
    }

    [PostgresFact]
    public async Task AdditiveMigrationPreservesChatsAndPendingOutboxAndMatchesTheModel()
    {
        await using var fixture = await Database.CreateAsync(migrate: false);
        await using var db = fixture.Context();
        await db.GetService<IMigrator>().MigrateAsync("20261105090000_CommerceIntegrity");
        var session = new ChatSession { Name = "Synthetic guest", Phone = "fixture" };
        var message = new ChatMessage { Session = session, Direction = ChatMessageDirection.UserToAdmin, Text = "preserve", TelegramAdminMessageId = 11 };
        db.ChatMessages.Add(message);
        db.Add(new NotificationJob { ChatMessage = message });
        await db.SaveChangesAsync();
        await db.Database.MigrateAsync();
        Assert.Equal("preserve", (await db.ChatMessages.AsNoTracking().SingleAsync()).Text);
        Assert.Equal(11, (await db.ChatMessages.AsNoTracking().SingleAsync()).TelegramAdminMessageId);
        Assert.Null((await db.Set<NotificationJob>().SingleAsync()).DeliveredAtUtc);
        Assert.Empty(await db.Set<TelegramPollingCheckpoint>().ToListAsync());
        Assert.Empty(await db.Database.GetPendingMigrationsAsync());
        Assert.False(db.Database.HasPendingModelChanges());
    }

    private static CancellationTokenSource Deadline() => new(TimeSpan.FromSeconds(45));

    private static Update Reply(int id, int messageId, int originalId, string text) => new()
    {
        Id = id,
        Message = new Message
        {
            Id = messageId, Chat = new Telegram.Bot.Types.Chat { Id = SupportChat, Type = ChatType.Supergroup },
            From = new User { Id = 42, IsBot = false, FirstName = "Synthetic staff" }, Text = text,
            ReplyToMessage = new Message { Id = originalId }
        }
    };

    private sealed class SyntheticUpdates : ITelegramUpdateSource
    {
        private readonly Channel<Request> requests = Channel.CreateUnbounded<Request>();
        private int count;
        public int RequestCount => Volatile.Read(ref count);
        public async Task<Update[]> GetUpdatesAsync(int offset, CancellationToken ct)
        {
            var request = new Request(offset);
            Interlocked.Increment(ref count);
            await requests.Writer.WriteAsync(request, ct);
            try { return await request.Response.Task.WaitAsync(ct); }
            catch (OperationCanceledException) { request.Cancelled.TrySetResult(); throw; }
        }
        public Task<Request> NextAsync(CancellationToken ct) => requests.Reader.ReadAsync(ct).AsTask();
    }

    private sealed class Request(int offset)
    {
        public int Offset { get; } = offset;
        public TaskCompletionSource<Update[]> Response { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public TaskCompletionSource Cancelled { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public void Complete(params Update[] updates) => Response.SetResult(updates);
    }

    private sealed class PollingLog : ILogger<TelegramPollingService>
    {
        public ConcurrentQueue<string> Messages { get; } = new();
        public TaskCompletionSource Standby { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(LogLevel logLevel) => true;
        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        {
            var text = formatter(state, exception);
            Messages.Enqueue(text);
            if (text.Contains("held by another instance")) Standby.TrySetResult();
            Assert.Null(exception);
        }
    }

    private sealed class Poller(TelegramPollingStore store) : IAsyncDisposable
    {
        public SyntheticUpdates Source { get; } = new();
        public PollingLog Log { get; } = new();
        private TelegramPollingService? service;
        public TelegramPollingService Service => service ??= new(Source, store, Log);
        public async ValueTask DisposeAsync()
        {
            if (service is null) return;
            using var deadline = Deadline();
            await service.StopAsync(deadline.Token);
            service.Dispose();
        }
    }

    private sealed class Database(string connection) : IAsyncDisposable
    {
        public string Connection { get; } = connection;
        public Guid FirstGuest { get; } = Guid.NewGuid();
        public Guid SecondGuest { get; } = Guid.NewGuid();
        public TelegramPollingStore Store() => new(Connection, Settings);
        public AppDbContext Context() => new(new DbContextOptionsBuilder<AppDbContext>().UseNpgsql(Connection).Options);
        public static async Task<Database> CreateAsync(bool migrate = true)
        {
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
            var setup = new NpgsqlConnectionStringBuilder(Environment.GetEnvironmentVariable(PostgresFactAttribute.Setting));
            if (!IPAddress.TryParse(setup.Host, out var address) || !IPAddress.IsLoopback(address) || setup.Database != "compzona_test")
                throw new InvalidOperationException("Use only a disposable loopback compzona_test cluster.");
            await using var admin = new NpgsqlConnection(setup.ConnectionString);
            await admin.OpenAsync();
            var name = $"compzona_polling_it_{Guid.NewGuid():N}";
            await using var create = new NpgsqlCommand($"CREATE DATABASE {name}", admin);
            await create.ExecuteNonQueryAsync();
            setup.Database = name;
            var fixture = new Database(setup.ConnectionString);
            if (migrate)
            {
                await using var db = fixture.Context();
                await db.Database.MigrateAsync();
            }
            return fixture;
        }
        public async Task SeedChatsAsync()
        {
            await using var db = Context();
            db.ChatMessages.AddRange(
                new ChatMessage { Session = new ChatSession { Id = FirstGuest, Name = "First", Phone = "fixture" }, Direction = ChatMessageDirection.UserToAdmin, Text = "first", TelegramAdminMessageId = 11 },
                new ChatMessage { Session = new ChatSession { Id = SecondGuest, Name = "Second", Phone = "fixture" }, Direction = ChatMessageDirection.UserToAdmin, Text = "second", TelegramAdminMessageId = 22 });
            await db.SaveChangesAsync();
        }
        public async Task SqlAsync(string sql)
        {
            await using var db = Context();
            await db.Database.ExecuteSqlRawAsync(sql);
        }
        public ValueTask DisposeAsync()
        {
            // Each test has a unique database; its idle EF connections must not accumulate across the suite.
            using var pool = new NpgsqlConnection(Connection);
            NpgsqlConnection.ClearPool(pool);
            return ValueTask.CompletedTask; // The enclosing disposable cluster owns database cleanup.
        }
    }
}
