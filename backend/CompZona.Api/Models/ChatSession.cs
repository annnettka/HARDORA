using System;
using System.Collections.Generic;

namespace CompZona.Api.Models
{
    public class ChatSession
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string Name { get; set; } = "";
        public string Phone { get; set; } = "";
        public string? GuestAccessHash { get; set; }

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;

        public List<ChatMessage> Messages { get; set; } = new();
    }
}
