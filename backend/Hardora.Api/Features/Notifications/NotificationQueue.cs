using Hardora.Api.Data;
using Hardora.Api.Models;
using Hardora.Api.Options;
using Microsoft.Extensions.Options;

namespace Hardora.Api.Features.Notifications;

public sealed class NotificationQueue(AppDbContext db, IOptions<TelegramOptions> orderOptions, IOptions<TelegramChatOptions> chatOptions)
{
    public void Add(Order order)
    {
        if (!string.IsNullOrWhiteSpace(orderOptions.Value.BotToken) && !string.IsNullOrWhiteSpace(orderOptions.Value.ChatId))
            db.Set<NotificationJob>().Add(new() { Order = order });
    }

    public void Add(ChatMessage message)
    {
        if (chatOptions.Value.Enabled)
            db.Set<NotificationJob>().Add(new() { ChatMessage = message });
    }
}
