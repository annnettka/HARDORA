using System;

namespace CompZona.Api.Models
{
    public class ChatMessage
    {
        public int Id { get; set; }

        public Guid SessionId { get; set; }
        public ChatSession? Session { get; set; }

        public ChatMessageDirection Direction { get; set; }

        public string Text { get; set; } = "";

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public long? TelegramReplyChatId { get; set; }
        public int? TelegramReplyMessageId { get; set; }

        public int? TelegramAdminMessageId { get; set; }
    }
}
