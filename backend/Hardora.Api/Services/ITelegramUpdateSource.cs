using Telegram.Bot.Types;

namespace Hardora.Api.Services;

public interface ITelegramUpdateSource
{
    Task<Update[]> GetUpdatesAsync(int offset, CancellationToken ct);
}
