namespace CompZona.Api.Models;

// No payload or customer information: this is a durable deduplication receipt.
public sealed class TelegramUpdateReceipt
{
    public long BotId { get; set; }
    public int UpdateId { get; set; }
    public DateTime ProcessedAtUtc { get; set; }
}
