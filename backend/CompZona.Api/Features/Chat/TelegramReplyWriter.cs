using CompZona.Api.Data;
using CompZona.Api.Models;
using Microsoft.EntityFrameworkCore;
using Telegram.Bot.Types;

namespace CompZona.Api.Features.Chat;

internal static class TelegramReplyWriter
{
    // Uses the poll owner's context/transaction; never opens another session or sends externally.
    public static async Task ApplyAsync(AppDbContext db, Update update, long supportChatId, CancellationToken ct)
    {
        var message = update.Message;
        if (message?.Chat is not { } chat || chat.Id != supportChatId || message.From?.IsBot == true ||
            string.IsNullOrWhiteSpace(message.Text) || message.ReplyToMessage is not { } reply)
            return;

        if (await db.ChatMessages.AnyAsync(item => item.TelegramReplyChatId == message.Chat.Id &&
            item.TelegramReplyMessageId == message.MessageId, ct))
            return;

        var original = await db.ChatMessages.Include(item => item.Session).FirstOrDefaultAsync(item =>
            item.TelegramAdminMessageId == reply.MessageId && item.Direction == ChatMessageDirection.UserToAdmin, ct);
        if (original?.Session is null)
            return;

        var text = message.Text.Trim();
        var now = DateTime.UtcNow;
        db.ChatMessages.Add(new ChatMessage
        {
            SessionId = original.SessionId, Direction = ChatMessageDirection.AdminToUser,
            Text = text[..Math.Min(text.Length, 4000)], CreatedAtUtc = now,
            TelegramReplyChatId = message.Chat.Id, TelegramReplyMessageId = message.MessageId
        });
        original.Session.UpdatedAtUtc = now;
    }
}
