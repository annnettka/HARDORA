namespace CompZona.Api.Models;

public sealed class NotificationJob
{
    public long Id { get; set; }
    public int? OrderId { get; set; }
    public Order? Order { get; set; }
    public int? ChatMessageId { get; set; }
    public ChatMessage? ChatMessage { get; set; }
    public int Attempts { get; set; }
    public DateTime NextAttemptUtc { get; set; } = DateTime.UtcNow;
    public DateTime? DeliveredAtUtc { get; set; }
}
