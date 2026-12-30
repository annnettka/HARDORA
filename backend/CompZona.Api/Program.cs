using CompZona.Api.Features.AdminAuth;
using CompZona.Api.Hosting;
using CompZona.Api.Data;
using Microsoft.EntityFrameworkCore;

if (args.FirstOrDefault() == "--admin")
{
    Environment.ExitCode = await AdminCommand.RunAsync(args);
    return;
}

if (args is ["--migrate"])
{
    await using var migrationApp = ApiApplication.Build(["--APPLY_MIGRATIONS=true", "--APPLY_SEED=false"]);
    await ApiApplication.InitializeDatabaseAsync(migrationApp, explicitMigration: true);
    return;
}

if (args is ["--check-migrations"])
{
    await using var checkApp = ApiApplication.Build([]);
    await using var scope = checkApp.Services.CreateAsyncScope();
    var pending = await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.GetPendingMigrationsAsync();
    Environment.ExitCode = pending.Any() ? 1 : 0;
    Console.WriteLine(pending.Any() ? "Reviewed migrations must be applied explicitly." : "No pending migrations.");
    return;
}

if (args is ["--hash-admin-password"])
{
    Environment.ExitCode = AdminCredentials.HashFromStandardInput();
    return;
}

var app = ApiApplication.Build(args);
await ApiApplication.InitializeDatabaseAsync(app);
await app.RunAsync();
