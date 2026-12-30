using System;
using System.Collections.Generic;

namespace CompZona.Api.DTO
{
    public class StartChatRequest
    {
        public Guid? ExistingSessionId { get; set; }
        public string Name { get; set; } = "";
        public string Phone { get; set; } = "";
    }

    public class StartChatResponse
    {
        public bool Ok { get; set; }
        public Guid SessionId { get; set; }
        public string Name { get; set; } = "";
        public string Phone { get; set; } = "";
    }

    public class SendChatMessageRequest
    {
        public Guid SessionId { get; set; }
        public string Text { get; set; } = "";
    }

    public class ChatMessageDto
    {
        public int Id { get; set; }
        public string Role { get; set; } = "";
        public string Text { get; set; } = "";
        public DateTime CreatedAtUtc { get; set; }
    }

    public class ChatMessagesResponse
    {
        public bool Ok { get; set; }
        public List<ChatMessageDto> Items { get; set; } = new();
        public bool HasMore { get; set; }
    }
}
