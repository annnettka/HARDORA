using CompZona.Api.Data;
using CompZona.Api.Models;
using CompZona.Api.Services;
using Microsoft.EntityFrameworkCore;

namespace CompZona.Api.Features.Notifications;

internal sealed class NotificationWorker(IServiceScopeFactory scopes, ILogger<NotificationWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            try
            {
                if (await DispatchAsync(ct))
                    continue;
            }
            catch (Exception error) when (!ct.IsCancellationRequested)
            {
                logger.LogWarning("Notification queue unavailable ({ErrorType}).", error.GetType().Name);
            }
            await Task.Delay(TimeSpan.FromSeconds(3), ct);
        }
    }

    private async Task<bool> DispatchAsync(CancellationToken ct)
    {
        await using var scope = scopes.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var job = await ClaimAsync(db, ct);
        if (job is null)
            return false;

        try
        {
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(ct);
            timeout.CancelAfter(TimeSpan.FromSeconds(45));
            var dispatchToken = timeout.Token;
            if (job.OrderId is { } orderId)
            {
                var order = await db.Orders.AsNoTracking().Include(order => order.Items).SingleAsync(order => order.Id == orderId, ct);
                await scope.ServiceProvider.GetRequiredService<ITelegramService>().SendNewOrderAsync(order, dispatchToken);
            }
            else if (job.ChatMessageId is { } messageId)
            {
                var message = await db.ChatMessages.AsNoTracking().Include(message => message.Session)
                    .SingleAsync(message => message.Id == messageId, ct);
                if (message.TelegramAdminMessageId is null)
                    await scope.ServiceProvider.GetRequiredService<ITelegramChatService>()
                        .ForwardUserMessageAsync(message.Session ?? throw new InvalidOperationException("Chat session missing."),
                            message, dispatchToken);
            }
            job.DeliveredAtUtc = DateTime.UtcNow;
        }
        catch (Exception error) when (!ct.IsCancellationRequested)
        {
            var delayMinutes = Math.Min(60, 1 << Math.Min(job.Attempts, 6));
            job.NextAttemptUtc = DateTime.UtcNow.AddMinutes(delayMinutes);
            logger.LogWarning("Notification {JobId} attempt {Attempt} failed ({ErrorType}).",
                job.Id, job.Attempts, error.GetType().Name);
        }

        await db.SaveChangesAsync(ct);
        return true;
    }

    private static async Task<NotificationJob?> ClaimAsync(AppDbContext db, CancellationToken ct)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        var now = DateTime.UtcNow;
        var jobs = await db.Set<NotificationJob>().FromSqlInterpolated($"""
            SELECT * FROM "NotificationJobs"
            WHERE "DeliveredAtUtc" IS NULL AND "NextAttemptUtc" <= {now}
            ORDER BY "NextAttemptUtc", "Id" LIMIT 1 FOR UPDATE SKIP LOCKED
            """).ToListAsync(ct);
        var job = jobs.SingleOrDefault();
        if (job is null)
            return null;

        // A crashed worker leaves the job eligible again when its lease expires.
        job.NextAttemptUtc = now.AddMinutes(5);
        job.Attempts++;
        await db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
        return job;
    }
}
