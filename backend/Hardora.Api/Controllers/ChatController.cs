using Hardora.Api.DTO;
using Hardora.Api.Features.Chat;
using Hardora.Api.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Hardora.Api.Controllers;

[ApiController]
[Route("api/chat")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class ChatController(GuestChat chat) : ControllerBase
{
    private string? Credential => GuestChat.ReadCredential(Request.Cookies);

    [HttpPost("start")]
    [EnableRateLimiting(ApiLimits.ChatWrite)]
    [RequestSizeLimit(16 * 1024)]
    public async Task<ActionResult<StartChatResponse>> Start([FromBody] StartChatRequest request, CancellationToken ct)
    {
        var result = await chat.StartAsync(request, Credential, ct);
        if (result is not { } started)
            return BadRequest("Ім'я та телефон обов'язкові.");

        if (started.Cookie is { } cookie)
            Response.Cookies.Append(GuestChat.CookieName, cookie, new()
            {
                HttpOnly = true,
                Secure = Request.IsHttps,
                SameSite = SameSiteMode.Strict,
                Path = "/api/chat",
                MaxAge = GuestChat.Lifetime,
                IsEssential = true
            });

        return Ok(GuestChat.Profile(started.Session));
    }

    [HttpGet("session")]
    [EnableRateLimiting(ApiLimits.ChatRead)]
    public async Task<ActionResult<StartChatResponse>> Session(CancellationToken ct) =>
        await chat.FindAsync(Credential, null, ct) is { } session ? Ok(GuestChat.Profile(session)) : NotFound();

    [HttpDelete("session")]
    [EnableRateLimiting(ApiLimits.ChatWrite)]
    public async Task<IActionResult> Revoke(CancellationToken ct)
    {
        var session = await chat.FindAsync(Credential, null, ct);
        if (session is null)
            return NotFound();

        await chat.RevokeAsync(session, ct);
        foreach (var name in new[] { GuestChat.CookieName, GuestChat.LegacyCookieName })
            Response.Cookies.Delete(name, new() { Path = "/api/chat", Secure = Request.IsHttps });
        return NoContent();
    }

    [HttpPost("message")]
    [EnableRateLimiting(ApiLimits.ChatWrite)]
    [RequestSizeLimit(32 * 1024)]
    public async Task<ActionResult> SendMessage([FromBody] SendChatMessageRequest request, CancellationToken ct)
    {
        var text = (request.Text ?? "").Trim();
        if (text.Length is 0 or > 4000)
            return BadRequest("Текст повідомлення обов'язковий.");

        var session = await chat.FindAsync(Credential, request.SessionId, ct);
        if (session is null)
            return NotFound();

        return Ok(new { ok = true, item = await chat.SendAsync(session, text, ct) });
    }

    [HttpGet("messages")]
    [HttpGet("messages/{sessionId:guid}")]
    [EnableRateLimiting(ApiLimits.ChatRead)]
    public async Task<ActionResult<ChatMessagesResponse>> GetMessages([FromRoute] Guid? sessionId, [FromQuery] int? afterId, CancellationToken ct)
    {
        if (afterId is < 0)
            return BadRequest();
        var session = await chat.FindAsync(Credential, sessionId, ct);
        return session is null ? NotFound() : Ok(await chat.ReadAsync(session, afterId, ct));
    }
}
