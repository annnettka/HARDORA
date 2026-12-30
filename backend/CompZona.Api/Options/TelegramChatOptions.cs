namespace CompZona.Api.Options
{
    public class TelegramChatOptions
    {
        public string BotToken { get; set; } = "";
        public long SupportChatId { get; set; }
        public bool Enabled { get; set; }
    }
}