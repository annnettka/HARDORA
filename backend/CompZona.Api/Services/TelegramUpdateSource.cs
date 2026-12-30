using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace CompZona.Api.Services;

public sealed class TelegramUpdateSource(TelegramBotClient bot) : ITelegramUpdateSource
{
    public Task<Update[]> GetUpdatesAsync(int offset, CancellationToken ct) => bot.GetUpdates(
        offset: offset, limit: 100, timeout: 30, allowedUpdates: [UpdateType.Message], cancellationToken: ct);
}
