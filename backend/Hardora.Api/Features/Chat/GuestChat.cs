using System.Security.Cryptography;
using System.Text;
using Hardora.Api.Data;
using Hardora.Api.DTO;
using Hardora.Api.Models;
using Hardora.Api.Features.Notifications;
using Microsoft.EntityFrameworkCore;

namespace Hardora.Api.Features.Chat;

public sealed class GuestChat(AppDbContext db, NotificationQueue notifications)
{
    public const string CookieName = "hardoraChat";
    // Existing authenticated guests keep their bounded seven-day session during rollout.
    public const string LegacyCookieName = "compzonaChat";
    public static string? ReadCredential(IRequestCookieCollection cookies) => cookies[CookieName] ?? cookies[LegacyCookieName];
    public static readonly TimeSpan Lifetime = TimeSpan.FromDays(7);
    private const int PageSize = 100;

    public async Task<ChatSession?> FindAsync(string? cookie, Guid? requestedId, CancellationToken ct)
    {
        if (cookie is not { Length: 101 } || cookie[36] != '.' ||
            !Guid.TryParseExact(cookie[..36], "D", out var id) ||
            (requestedId is { } requested && requested != id))
            return null;

        var hash = Digest(cookie[37..]);
        var activeAfter = DateTime.UtcNow - Lifetime;
        return await db.ChatSessions.FirstOrDefaultAsync(session =>
            session.Id == id && session.GuestAccessHash == hash && session.CreatedAtUtc >= activeAfter, ct);
    }

    public async Task<(ChatSession Session, string? Cookie)?> StartAsync(StartChatRequest request, string? cookie, CancellationToken ct)
    {
        var name = (request.Name ?? "").Trim();
        var phone = (request.Phone ?? "").Trim();
        if (name.Length is 0 or > 120 || phone.Length is 0 or > 64)
            return null;

        var session = request.ExistingSessionId is { } requested && requested != Guid.Empty
            ? await FindAsync(cookie, requested, ct)
            : null;
        string? credential = null;
        if (session is null)
        {
            var token = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
            session = new ChatSession { GuestAccessHash = Digest(token) };
            credential = $"{session.Id:D}.{token}";
            db.ChatSessions.Add(session);
        }
        session.Name = name;
        session.Phone = phone;
        session.UpdatedAtUtc = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
        return (session, credential);
    }

    public async Task<ChatMessageDto> SendAsync(ChatSession session, string text, CancellationToken ct)
    {
        var message = new ChatMessage
        {
            SessionId = session.Id,
            Direction = ChatMessageDirection.UserToAdmin,
            Text = text
        };
        session.UpdatedAtUtc = message.CreatedAtUtc;
        db.ChatMessages.Add(message);
        notifications.Add(message);
        await db.SaveChangesAsync(ct);
        return new() { Id = message.Id, Text = message.Text, Role = "user", CreatedAtUtc = message.CreatedAtUtc };
    }

    public async Task RevokeAsync(ChatSession session, CancellationToken ct)
    {
        session.GuestAccessHash = null;
        await db.SaveChangesAsync(ct);
    }

    public async Task<ChatMessagesResponse> ReadAsync(ChatSession session, int? afterId, CancellationToken ct)
    {
        var query = db.ChatMessages.AsNoTracking().Where(message => message.SessionId == session.Id);
        var ordered = afterId is { } cursor
            ? query.Where(message => message.Id > cursor).OrderBy(message => message.Id)
            : query.OrderByDescending(message => message.Id);
        var items = await ordered.Take(PageSize + (afterId.HasValue ? 1 : 0)).Select(message => new ChatMessageDto
        {
            Id = message.Id,
            Role = message.Direction == ChatMessageDirection.UserToAdmin ? "user" : "agent",
            Text = message.Text,
            CreatedAtUtc = message.CreatedAtUtc
        }).ToListAsync(ct);
        if (!afterId.HasValue)
            items.Reverse();
        var hasMore = items.Count > PageSize;
        if (hasMore)
            items.RemoveAt(PageSize);
        return new() { Ok = true, Items = items, HasMore = hasMore };
    }

    public static StartChatResponse Profile(ChatSession session) =>
        new() { Ok = true, SessionId = session.Id, Name = session.Name, Phone = session.Phone };

    private static string Digest(string token) => Convert.ToHexString(SHA256.HashData(Encoding.ASCII.GetBytes(token)));
}
