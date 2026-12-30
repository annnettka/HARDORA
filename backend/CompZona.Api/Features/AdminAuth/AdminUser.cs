using Microsoft.AspNetCore.Identity;

namespace CompZona.Api.Features.AdminAuth;

public sealed class AdminUser : IdentityUser
{
    public bool Disabled { get; set; }
    public bool IsOwner { get; set; }
}

public sealed class AdminSession
{
    public Guid Id { get; set; }
    public string UserId { get; set; } = "";
    public string SecurityStamp { get; set; } = "";
    public DateTimeOffset ExpiresAt { get; set; }
    public DateTimeOffset? RevokedAt { get; set; }
}

public sealed class AdminAuditEvent
{
    public long Id { get; set; }
    public DateTimeOffset At { get; set; } = DateTimeOffset.UtcNow;
    public string Action { get; set; } = "";
    public string? UserId { get; set; }
    public string Actor { get; set; } = "operator-cli";
}
