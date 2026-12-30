namespace CompZona.Api.Models;

public sealed class TelegramPollingCheckpoint
{
    public long BotId { get; set; }
    public long SupportChatId { get; set; }
    public int NextOffset { get; set; }
    public DateTime? LastUpdateAtUtc { get; set; }
}
