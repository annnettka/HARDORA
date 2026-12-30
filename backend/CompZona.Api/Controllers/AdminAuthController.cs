using System.Security.Claims;
using CompZona.Api.DTO;
using CompZona.Api.Features.AdminAuth;
using CompZona.Api.Hosting;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace CompZona.Api.Controllers;

[ApiController]
[Route("api/admin/auth")]
public class AdminAuthController(AdminCredentials credentials) : ControllerBase
{
    [HttpPost("login")]
    [AllowAnonymous]
    [EnableRateLimiting(ApiLimits.AdminLogin)]
    [RequestSizeLimit(16 * 1024)]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<ActionResult<AdminLoginResponseDto>> Login([FromBody] AdminLoginDto dto, CancellationToken cancel)
    {
        var session = await credentials.SignInAsync(dto.Username, dto.Password, cancel);
        return session is null ? Unauthorized(new { message = "Невірний логін або пароль." }) : Ok(session);
    }

    [HttpGet("me")]
    [Authorize(Policy = AdminCredentials.Role)]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public IActionResult Me() => Ok(new
    {
        username = User.Identity?.Name ?? "",
        role = User.FindFirstValue(ClaimTypes.Role) ?? ""
    });

    [HttpPost("logout")]
    [Authorize(Policy = AdminCredentials.Role)]
    public async Task<IActionResult> Logout(CancellationToken cancel)
    {
        await credentials.RevokeSessionAsync(User, cancel);
        return NoContent();
    }
}
