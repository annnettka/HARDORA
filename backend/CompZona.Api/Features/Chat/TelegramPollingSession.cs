using System.Data;
using CompZona.Api.Data;
using CompZona.Api.Models;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Telegram.Bot.Types;

namespace CompZona.Api.Features.Chat;

public sealed class TelegramPollingSession : IAsyncDisposable
{
    private readonly NpgsqlConnection connection;
    private readonly long lockKey;
    private readonly long botId;
    private readonly long supportChatId;
    private readonly AppDbContext db;
    private readonly int backendProcessId;
    private bool disposed;

    internal TelegramPollingSession(NpgsqlConnection connection, long lockKey, long botId, long supportChatId)
    {
        this.connection = connection;
        this.lockKey = lockKey;
        this.botId = botId;
        this.supportChatId = supportChatId;
        backendProcessId = connection.ProcessID;
        db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseNpgsql(connection).Options);
    }

    public int BackendProcessId => backendProcessId;

    internal async Task InitializeAsync(CancellationToken ct)
    {
        var state = await db.Set<TelegramPollingCheckpoint>().FindAsync([botId], ct);
        if (state is null)
        {
            db.Add(new TelegramPollingCheckpoint { BotId = botId, SupportChatId = supportChatId });
            await db.SaveChangesAsync(ct);
        }
        else if (state.SupportChatId != supportChatId)
            throw new InvalidOperationException("Telegram polling support chat differs from the persisted stream configuration.");
        db.ChangeTracker.Clear();
    }

    public async Task VerifyOwnershipAsync(CancellationToken ct)
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        if (connection.State != ConnectionState.Open || connection.ProcessID != backendProcessId)
            throw new InvalidOperationException("Telegram polling database session was lost.");
        await using var command = new NpgsqlCommand("""
            SELECT EXISTS (SELECT 1 FROM pg_locks WHERE locktype = 'advisory' AND pid = pg_backend_pid()
                AND classid::bigint = @high AND objid::bigint = @low AND objsubid = 1 AND granted)
            """, connection);
        command.Parameters.AddWithValue("high", (long)(uint)((ulong)lockKey >> 32));
        command.Parameters.AddWithValue("low", (long)(uint)lockKey);
        if (await command.ExecuteScalarAsync(ct) is not true)
            throw new InvalidOperationException("Telegram polling ownership was lost.");
    }

    public async Task<int> ReadOffsetAsync(CancellationToken ct)
    {
        await VerifyOwnershipAsync(ct);
        var state = await db.Set<TelegramPollingCheckpoint>().AsNoTracking().SingleAsync(item => item.BotId == botId, ct);
        // Probe after one idle day, well before Telegram's week-long ID reset (a received update can already be delayed).
        // Receipts stay intact; this never acknowledges an unprocessed update.
        return IsIdle(state, DateTime.UtcNow) ? 0 : state.NextOffset;
    }

    public async Task ProcessAsync(Update update, CancellationToken ct)
    {
        if (update.Id < 0 || update.Id == int.MaxValue)
            throw new InvalidOperationException("Telegram update identifier is outside the supported range.");
        await VerifyOwnershipAsync(ct);
        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        try
        {
            await VerifyOwnershipAsync(ct);
            var state = await db.Set<TelegramPollingCheckpoint>().SingleAsync(item => item.BotId == botId, ct);
            if (!await db.Set<TelegramUpdateReceipt>().AnyAsync(item => item.BotId == botId && item.UpdateId == update.Id, ct))
            {
                await TelegramReplyWriter.ApplyAsync(db, update, supportChatId, ct);
                await db.SaveChangesAsync(ct);
                db.Add(new TelegramUpdateReceipt { BotId = botId, UpdateId = update.Id, ProcessedAtUtc = DateTime.UtcNow });
            }
            var now = DateTime.UtcNow;
            state.NextOffset = IsIdle(state, now) ? update.Id + 1 : Math.Max(state.NextOffset, update.Id + 1);
            state.LastUpdateAtUtc = now;
            await db.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
        }
        finally
        {
            // Failed work must not leak tracked replies/checkpoints into a retry.
            db.ChangeTracker.Clear();
        }
    }

    private static bool IsIdle(TelegramPollingCheckpoint state, DateTime now) =>
        state.LastUpdateAtUtc is { } last && last <= now.AddDays(-1);

    public async ValueTask DisposeAsync()
    {
        if (disposed) return;
        disposed = true;
        try
        {
            await db.DisposeAsync();
        }
        finally
        {
            // Closing the unpooled physical connection releases every session lock, even after cancellation/error.
            await connection.DisposeAsync();
        }
    }
}
