using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using CompZona.Api.Data;
using CompZona.Api.DTO;
using CompZona.Api.Options;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace CompZona.Api.Features.AdminAuth;

public sealed class AdminCredentials(UserManager<AdminUser> users, AppDbContext db, IOptions<JwtOptions> jwt)
{
    public const string Scheme = "AdminJwt";
    public const string Role = "Admin";
    public const string OwnerRole = "Owner";
    internal const int HashIterations = 210_000;
    private static readonly PasswordHasher<string> Hasher = new(
        Microsoft.Extensions.Options.Options.Create(new PasswordHasherOptions { IterationCount = HashIterations }));
    private static readonly string DummyHash = Hasher.HashPassword("", Convert.ToHexString(RandomNumberGenerator.GetBytes(32)));

    public async Task<AdminLoginResponseDto?> SignInAsync(string? user, string? password, CancellationToken cancel = default)
    {
        var username = user?.Trim() ?? "";
        if (username.Length is 0 or > 128 || string.IsNullOrWhiteSpace(password) || password.Length > 1024)
            return null;
        var normalized = users.NormalizeName(username);
        await using var transaction = await db.Database.BeginTransactionAsync(cancel);
        // Serialize attempts on this account across all API instances, not just per-process rate limits.
        var account = await db.Users.FromSqlInterpolated($"SELECT * FROM \"AspNetUsers\" WHERE \"NormalizedUserName\" = {normalized} FOR UPDATE")
            .SingleOrDefaultAsync(cancel);
        if (account is null)
        {
            Hasher.VerifyHashedPassword("", DummyHash, password);
            return null;
        }
        if (account.Disabled || await users.IsLockedOutAsync(account))
        {
            Hasher.VerifyHashedPassword("", DummyHash, password);
            return null;
        }
        if (!await users.CheckPasswordAsync(account, password))
        {
            var failed = await users.AccessFailedAsync(account);
            if (!failed.Succeeded) throw new InvalidOperationException("Account update failed.");
            db.AdminAuditEvents.Add(new() { Action = "login-rejected", UserId = account.Id, Actor = "login" });
            await db.SaveChangesAsync(cancel);
            await transaction.CommitAsync(cancel);
            return null;
        }
        await users.ResetAccessFailedCountAsync(account);
        var now = DateTime.UtcNow;
        var expires = now.AddMinutes(jwt.Value.ExpiresMinutes);
        var session = new AdminSession { Id = Guid.NewGuid(), UserId = account.Id, SecurityStamp = account.SecurityStamp!, ExpiresAt = expires };
        db.AdminSessions.Add(session);
        db.AdminAuditEvents.Add(new() { Action = "login", UserId = account.Id, Actor = "login" });
        await db.SaveChangesAsync(cancel);
        await transaction.CommitAsync(cancel);
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, account.Id), new(ClaimTypes.Name, account.UserName!),
            new(ClaimTypes.Role, Role), new("sid", session.Id.ToString()), new("stamp", session.SecurityStamp),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };
        if (account.IsOwner) claims.Add(new(ClaimTypes.Role, OwnerRole));
        var token = new JwtSecurityToken(jwt.Value.Issuer, jwt.Value.Audience, claims, now, expires,
            new SigningCredentials(SigningKey(jwt.Value), SecurityAlgorithms.HmacSha256));
        return new AdminLoginResponseDto { Token = new JwtSecurityTokenHandler().WriteToken(token), Username = account.UserName!, ExpiresAtUtc = expires };
    }

    public async Task<bool> IsSessionValidAsync(ClaimsPrincipal principal, CancellationToken cancel)
    {
        var id = principal.FindFirstValue(ClaimTypes.NameIdentifier);
        var stamp = principal.FindFirstValue("stamp");
        if (id is null || stamp is null || !Guid.TryParse(principal.FindFirstValue("sid"), out var sessionId)) return false;
        var now = DateTimeOffset.UtcNow;
        return await (from session in db.AdminSessions.AsNoTracking()
                      join account in db.Users.AsNoTracking() on session.UserId equals account.Id
                      where session.Id == sessionId && account.Id == id && !account.Disabled &&
                            session.RevokedAt == null && session.ExpiresAt > now &&
                            session.SecurityStamp == stamp && account.SecurityStamp == stamp &&
                            (!principal.IsInRole(OwnerRole) || account.IsOwner)
                      select session.Id).AnyAsync(cancel);
    }

    public async Task RevokeSessionAsync(ClaimsPrincipal principal, CancellationToken cancel)
    {
        if (!Guid.TryParse(principal.FindFirstValue("sid"), out var id)) return;
        var userId = principal.FindFirstValue(ClaimTypes.NameIdentifier);
        await db.AdminSessions.Where(s => s.Id == id && s.UserId == userId).ExecuteUpdateAsync(
            update => update.SetProperty(s => s.RevokedAt, DateTimeOffset.UtcNow), cancel);
        db.AdminAuditEvents.Add(new() { Action = "logout", UserId = userId, Actor = "session" });
        await db.SaveChangesAsync(cancel);
    }

    public static bool IsStrongPassword(string? password) => password is { Length: >= 16 and <= 1024 } &&
        password.Distinct().Count() >= 6 && !new[] { "passwordpassword", "1234567890123456", "abcdefghijklmnop", "hardorahardora123" }.Contains(password.ToLowerInvariant());

    internal static SymmetricSecurityKey SigningKey(JwtOptions jwt) => new(Encoding.UTF8.GetBytes(jwt.Key));

    internal static bool IsPasswordHash(string? value)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Length > 512)
            return false;

        Span<byte> bytes = stackalloc byte[384];
        if (!Convert.TryFromBase64String(value, bytes, out var count) || count < 61 || bytes[0] != 1)
            return false;

        var prf = System.Buffers.Binary.BinaryPrimitives.ReadUInt32BigEndian(bytes[1..5]);
        var iterations = System.Buffers.Binary.BinaryPrimitives.ReadUInt32BigEndian(bytes[5..9]);
        var saltLength = System.Buffers.Binary.BinaryPrimitives.ReadUInt32BigEndian(bytes[9..13]);
        return prf == 2 && iterations is >= HashIterations and <= 2_000_000 &&
            saltLength >= 16 && saltLength <= count - 29;
    }

    public static int HashFromStandardInput()
    {
        var password = Console.ReadLine();
        if (!IsStrongPassword(password))
        {
            Console.Error.WriteLine("Provide a password of at least 16 characters with six distinct characters via standard input.");
            return 1;
        }

        Console.WriteLine(Hasher.HashPassword("", password!));
        return 0;
    }
}
