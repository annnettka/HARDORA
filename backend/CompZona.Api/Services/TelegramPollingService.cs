using CompZona.Api.Features.Chat;
using Telegram.Bot.Types;

namespace CompZona.Api.Services;

public sealed class TelegramPollingService(
    ITelegramUpdateSource updates,
    TelegramPollingStore store,
    ILogger<TelegramPollingService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        try
        {
            while (!ct.IsCancellationRequested)
            {
                try
                {
                    await using var owner = await store.TryAcquireAsync(ct);
                    if (owner is null)
                        logger.LogDebug("Telegram polling ownership held by another instance.");
                    else
                    {
                        logger.LogInformation("Telegram polling ownership acquired.");
                        while (!ct.IsCancellationRequested)
                        {
                            var offset = await owner.ReadOffsetAsync(ct);
                            var batch = await PollWhileOwnedAsync(owner, offset, ct);
                            // Stop on the first failed update; never acknowledge later updates around a failure.
                            foreach (var update in batch.OrderBy(item => item.Id))
                                await owner.ProcessAsync(update, ct);
                        }
                    }
                }
                catch (OperationCanceledException) when (ct.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception error) when (!ct.IsCancellationRequested)
                {
                    // Exception text/objects may contain token URLs, transcripts or database values.
                    logger.LogWarning("Telegram polling interrupted ({ErrorType}); ownership will be reacquired.", error.GetType().Name);
                }
                await Task.Delay(TimeSpan.FromSeconds(2), ct);
            }
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { }
        finally
        {
            logger.LogInformation("Telegram polling stopped.");
        }
    }

    private async Task<Update[]> PollWhileOwnedAsync(TelegramPollingSession owner, int offset, CancellationToken ct)
    {
        using var polling = CancellationTokenSource.CreateLinkedTokenSource(ct);
        var request = updates.GetUpdatesAsync(offset, polling.Token);
        try
        {
            while (!request.IsCompleted)
            {
                var heartbeat = Task.Delay(TimeSpan.FromSeconds(2), polling.Token);
                if (await Task.WhenAny(request, heartbeat) == request)
                    break;
                await owner.VerifyOwnershipAsync(ct);
            }
            return await request;
        }
        catch
        {
            polling.Cancel();
            try { await request; }
            catch { /* Observe the cancelled provider task without replacing the ownership failure. */ }
            throw;
        }
        finally
        {
            polling.Cancel();
        }
    }
}
