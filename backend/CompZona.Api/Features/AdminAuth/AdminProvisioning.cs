using CompZona.Api.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CompZona.Api.Features.AdminAuth;

// Trusted operator interface only. There is no HTTP registration or management endpoint.
public sealed class AdminProvisioning(AppDbContext db, UserManager<AdminUser> users)
{
    public async Task ExecuteAsync(string action, string username, string? password = null, bool owner = false, string? importedHash = null)
    {
        if (username != username.Trim() || username.Length is 0 or > 128)
            throw new InvalidOperationException("A trimmed username of 1–128 characters is required.");
        var creating = action is "bootstrap" or "import-config" or "create";
        if ((creating && action != "import-config" || action == "password") && !AdminCredentials.IsStrongPassword(password))
            throw new InvalidOperationException("Use at least 16 characters and six distinct characters; common example passwords are rejected.");
        if (action == "import-config" && !AdminCredentials.IsPasswordHash(importedHash))
            throw new InvalidOperationException("A supported legacy Identity password hash is required.");
        await using var transaction = await db.Database.BeginTransactionAsync();
        // One transaction-owned database lock serializes bootstrap and last-owner decisions across operators.
        await db.Database.ExecuteSqlRawAsync("SELECT pg_advisory_xact_lock(591783021)");
        if (action is "bootstrap" or "import-config")
        {
            if (await db.Users.AnyAsync()) throw new InvalidOperationException("An administrator already exists; bootstrap/import refused.");
            owner = true;
        }
        else if (!await db.Users.AnyAsync(u => u.IsOwner && !u.Disabled))
            throw new InvalidOperationException("An active owner is required. Use the documented operator recovery procedure.");

        var account = await users.FindByNameAsync(username);
        if (creating)
        {
            if (account is not null) throw new InvalidOperationException("That administrator already exists.");
            account = new AdminUser { UserName = username, IsOwner = owner, LockoutEnabled = true };
            var result = action == "import-config" ? await users.CreateAsync(account) : await users.CreateAsync(account, password!);
            Require(result);
            if (action == "import-config") { account.PasswordHash = importedHash; Require(await users.UpdateAsync(account)); }
        }
        else
        {
            if (account is null) throw new InvalidOperationException("Administrator not found.");
            if ((action == "disable" || action == "role" && !owner) && account.IsOwner && !account.Disabled &&
                await db.Users.CountAsync(u => u.IsOwner && !u.Disabled) <= 1)
                throw new InvalidOperationException("Cannot disable or demote the last active owner.");
            switch (action)
            {
                case "disable": account.Disabled = true; break;
                case "enable": account.Disabled = false; account.LockoutEnd = null; account.AccessFailedCount = 0; break;
                case "role": account.IsOwner = owner; break;
                case "password":
                    account.PasswordHash = users.PasswordHasher.HashPassword(account, password!);
                    account.AccessFailedCount = 0;
                    account.LockoutEnd = null;
                    break;
                case "revoke": break;
                default: throw new InvalidOperationException("Unknown administrator operation.");
            }
            // Stamp rotation invalidates every old token; session rows independently support per-session logout.
            account.SecurityStamp = Guid.NewGuid().ToString();
            Require(await users.UpdateAsync(account));
            await db.AdminSessions.Where(s => s.UserId == account.Id && s.RevokedAt == null)
                .ExecuteUpdateAsync(update => update.SetProperty(s => s.RevokedAt, DateTimeOffset.UtcNow));
        }
        db.AdminAuditEvents.Add(new() { Action = action, UserId = account.Id });
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
    }

    private static void Require(IdentityResult result)
    {
        if (!result.Succeeded) throw new InvalidOperationException("Administrator validation failed: " + string.Join(", ", result.Errors.Select(e => e.Code)));
    }
}
