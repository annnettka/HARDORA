using CompZona.Api.Data;
using CompZona.Api.Features.AdminAuth;
using Microsoft.EntityFrameworkCore;

namespace CompZona.Api.Hosting;

public static class AdminCommand
{
    public static async Task<int> RunAsync(string[] args)
    {
        try
        {
            if (args.Length is < 3 or > 4 || args[0] != "--admin" ||
                !new[] { "bootstrap", "import-config", "create", "disable", "enable", "password", "revoke", "role" }.Contains(args[1]) ||
                args.Length == 4 && (args[1] is not ("create" or "role") || args[3] is not ("owner" or "admin")))
                throw new InvalidOperationException("Usage: --admin bootstrap|import-config|create|disable|enable|password|revoke|role USERNAME [owner|admin]. Passwords are read from standard input.");
            if (args[1] == "role" && args.Length != 4) throw new InvalidOperationException("Role must be owner or admin.");
            await using var app = ApiApplication.Build([]);
            await using var scope = app.Services.CreateAsyncScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            if ((await db.Database.GetPendingMigrationsAsync()).Any())
                throw new InvalidOperationException("Apply reviewed migrations explicitly before provisioning administrators.");
            var password = args[1] is "bootstrap" or "create" or "password" ? Console.ReadLine() : null;
            var legacy = app.Configuration.GetSection("AdminAuth").Get<CompZona.Api.Options.AdminAuthOptions>();
            var hash = args[1] == "import-config" && legacy?.Username == args[2] ? legacy.PasswordHash : null;
            await scope.ServiceProvider.GetRequiredService<AdminProvisioning>().ExecuteAsync(
                args[1], args[2], password, args.Length == 4 && args[3] == "owner", hash);
            Console.WriteLine("Administrator operation completed. No credential values were logged.");
            return 0;
        }
        catch (InvalidOperationException error) { Console.Error.WriteLine(error.Message); return 1; }
        catch { Console.Error.WriteLine("Administrator operation failed. Check database connectivity and reviewed migrations; no credentials were logged."); return 1; }
    }
}
