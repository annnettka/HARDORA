using Telegram.Bot.Types;

namespace CompZona.Api.Services;

public interface ITelegramUpdateSource
{
    Task<Update[]> GetUpdatesAsync(int offset, CancellationToken ct);
}
