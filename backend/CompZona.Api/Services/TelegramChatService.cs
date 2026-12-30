using System;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using CompZona.Api.Data;
using CompZona.Api.Models;
using CompZona.Api.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Telegram.Bot;

namespace CompZona.Api.Services
{
    public class TelegramChatService : ITelegramChatService
    {
        private readonly TelegramBotClient _botClient;
        private readonly TelegramChatOptions _options;
        private readonly IServiceScopeFactory _scopeFactory;

        public TelegramChatService(
            TelegramBotClient botClient,
            IOptions<TelegramChatOptions> options,
            IServiceScopeFactory scopeFactory)
        {
            _botClient = botClient;
            _options = options.Value;
            _scopeFactory = scopeFactory;
        }

        public async Task ForwardUserMessageAsync(ChatSession session, ChatMessage message, CancellationToken ct = default)
        {
            if (!_options.Enabled) return;
            if (string.IsNullOrWhiteSpace(_options.BotToken)) return;
            if (_options.SupportChatId == 0) return;

            var text = BuildTelegramUserMessage(session, message);

            var sent = await _botClient.SendMessage(
                chatId: _options.SupportChatId,
                text: text.Length > 4096 ? text[..4095] + "…" : text,
                cancellationToken: ct);

            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            var dbMessage = await db.Set<ChatMessage>()
                .FirstOrDefaultAsync(x => x.Id == message.Id, ct);

            if (dbMessage != null)
            {
                dbMessage.TelegramAdminMessageId = sent.MessageId;
                await db.SaveChangesAsync(ct);
            }
        }

        private static string BuildTelegramUserMessage(ChatSession session, ChatMessage message)
        {
            var sb = new StringBuilder();

            sb.AppendLine("🔔 Нове повідомлення із сайту");
            sb.AppendLine();
            sb.AppendLine($"👤 Ім’я: {session.Name}");
            sb.AppendLine($"📞 Телефон: {session.Phone}");
            sb.AppendLine($"🆔 Session: {session.Id}");
            sb.AppendLine();
            sb.AppendLine("💬 Повідомлення:");
            sb.AppendLine(message.Text);
            sb.AppendLine();
            sb.AppendLine("↩️ Щоб відповісти саме цій людині — зробіть reply на це повідомлення.");

            return sb.ToString();
        }
    }
}
