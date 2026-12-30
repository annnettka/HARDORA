using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using CompZona.Api.Data;
using CompZona.Api.Features.AdminAuth;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Xunit;

namespace CompZona.Api.Tests;

public sealed partial class ApiContractTests
{
    private static readonly Lazy<Task<string>> SecurityDatabase = new(CreateDatabaseAsync);

    private static async Task<TestHost> StartSecurityAsync(bool provision = true)
    {
        // Only this class uses this uniquely generated disposable database. xUnit serializes its tests.
        // Reset synthetic identity state rather than copying an entire PostgreSQL template per case.
        var host = await TestHost.StartAsync(await SecurityDatabase.Value);
        await using var scope = host.App.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Database.MigrateAsync();
        await db.Database.ExecuteSqlRawAsync("TRUNCATE TABLE \"AspNetUsers\", \"AdminAuditEvents\" RESTART IDENTITY CASCADE");
        if (provision) await scope.ServiceProvider.GetRequiredService<AdminProvisioning>().ExecuteAsync("bootstrap", "fixture-admin", host.FixturePassword);
        return host;
    }

    private static string SyntheticPassword() => "Fixture-" + Convert.ToHexString(RandomNumberGenerator.GetBytes(24));

    [PostgresFact]
    public async Task ProductionStartupCannotApplyMigrationsWithoutExplicitOperatorAction()
    {
        await using var host = await StartSecurityAsync(provision: false);
        host.App.Configuration["APPLY_MIGRATIONS"] = "true";
        await Assert.ThrowsAsync<InvalidOperationException>(() => CompZona.Api.Hosting.ApiApplication.InitializeDatabaseAsync(host.App));
        await CompZona.Api.Hosting.ApiApplication.InitializeDatabaseAsync(host.App, explicitMigration: true);
    }

    private static async Task ProvisionAsync(TestHost host, string action, string username, string? password = null, bool owner = false)
    {
        await using var scope = host.App.Services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<AdminProvisioning>().ExecuteAsync(action, username, password, owner);
    }

    [PostgresFact]
    public async Task AdministrativeHttpRequiresTlsOutsideLoopbackAndResponsesAreNotCached()
    {
        await using var host = await StartSecurityAsync();
        using var insecure = new HttpRequestMessage(HttpMethod.Post, "/api/admin/auth/login")
        {
            Content = JsonContent.Create(new { username = "fixture-admin", password = "incorrect" })
        };
        insecure.Headers.Add("X-Forwarded-For", "203.0.113.20");
        insecure.Headers.Add("X-Forwarded-Proto", "http");
        Assert.Equal((HttpStatusCode)426, (await host.Client.SendAsync(insecure)).StatusCode);
        host.UseToken((await host.LoginAsync()).GetProperty("token").GetString());
        using var response = await host.Client.GetAsync("/api/orders");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.True(response.Headers.CacheControl?.NoStore);
    }

    [PostgresFact]
    public async Task IssuedSessionsAreShortLivedAndAuditRowsContainNoCredentialPayloads()
    {
        await using var host = await StartSecurityAsync();
        var login = await host.LoginAsync();
        var token = new JwtSecurityTokenHandler().ReadJwtToken(login.GetProperty("token").GetString());
        Assert.InRange(token.ValidTo - token.ValidFrom, TimeSpan.FromMinutes(5), TimeSpan.FromMinutes(30));
        await using var scope = host.App.Services.CreateAsyncScope();
        var audit = await scope.ServiceProvider.GetRequiredService<AppDbContext>().AdminAuditEvents.ToListAsync();
        Assert.Contains(audit, item => item.Action == "login");
        var json = System.Text.Json.JsonSerializer.Serialize(audit);
        Assert.DoesNotContain(host.FixturePassword, json);
        Assert.DoesNotContain(login.GetProperty("token").GetString()!, json);
    }

    [PostgresFact]
    public async Task ProductionHasNoDefaultAdminAndNoPublicBootstrap()
    {
        await using var host = await StartSecurityAsync(provision: false);
        await using var scope = host.App.Services.CreateAsyncScope();
        Assert.Empty(await scope.ServiceProvider.GetRequiredService<AppDbContext>().Users.ToListAsync());
        Assert.Equal(HttpStatusCode.Unauthorized, (await host.Client.PostAsJsonAsync("/api/admin/auth/login", new { username = "fixture-admin", password = SyntheticPassword() })).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await host.Client.PostAsJsonAsync("/api/admin/bootstrap", new { username = "intruder", password = SyntheticPassword() })).StatusCode);
    }

    [PostgresFact]
    public async Task ExplicitBootstrapRejectsDuplicatesAndProtectsLastOwner()
    {
        await using var host = await StartSecurityAsync(provision: false);
        await ProvisionAsync(host, "bootstrap", "owner-fixture", SyntheticPassword());
        await Assert.ThrowsAsync<InvalidOperationException>(() => ProvisionAsync(host, "bootstrap", "second-fixture", SyntheticPassword()));
        await Assert.ThrowsAsync<InvalidOperationException>(() => ProvisionAsync(host, "disable", "owner-fixture"));
        await Assert.ThrowsAsync<InvalidOperationException>(() => ProvisionAsync(host, "role", "owner-fixture", owner: false));
        await using var scope = host.App.Services.CreateAsyncScope();
        var owner = await scope.ServiceProvider.GetRequiredService<AppDbContext>().Users.SingleAsync();
        Assert.True(owner.IsOwner);
        Assert.False(owner.Disabled);
    }

    [PostgresFact]
    public async Task ConcurrentBootstrapCommitsExactlyOneOwner()
    {
        await using var host = await StartSecurityAsync(provision: false);
        async Task<bool> Attempt(string username)
        {
            try { await ProvisionAsync(host, "bootstrap", username, SyntheticPassword()); return true; }
            catch (InvalidOperationException) { return false; }
        }
        var results = await Task.WhenAll(Attempt("first-fixture"), Attempt("second-fixture"));
        Assert.Single(results, result => result);
        await using var scope = host.App.Services.CreateAsyncScope();
        Assert.Equal(1, await scope.ServiceProvider.GetRequiredService<AppDbContext>().Users.CountAsync());
    }

    [PostgresFact]
    public async Task ConcurrentDisableCannotRemoveBothEnabledOwners()
    {
        await using var host = await StartSecurityAsync();
        await ProvisionAsync(host, "create", "backup-owner", SyntheticPassword(), owner: true);
        async Task<bool> Disable(string username)
        {
            try { await ProvisionAsync(host, "disable", username); return true; }
            catch (InvalidOperationException) { return false; }
        }
        var results = await Task.WhenAll(Disable("fixture-admin"), Disable("backup-owner"));
        Assert.Single(results, result => result);
        await using var scope = host.App.Services.CreateAsyncScope();
        Assert.Equal(1, await scope.ServiceProvider.GetRequiredService<AppDbContext>().Users.CountAsync(u => u.IsOwner && !u.Disabled));
    }

    [PostgresTheory]
    [InlineData("short")]
    [InlineData("aaaaaaaaaaaaaaaaaaaaaaaa")]
    [InlineData("passwordpassword")]
    public async Task BootstrapRejectsWeakPasswords(string password)
    {
        await using var host = await StartSecurityAsync(provision: false);
        await Assert.ThrowsAsync<InvalidOperationException>(() => ProvisionAsync(host, "bootstrap", "weak-fixture", password));
    }

    [PostgresFact]
    public async Task ImportedConfigurationHashPreservesCredentialWithoutAutomaticStartupAccount()
    {
        await using var host = await StartSecurityAsync(provision: false);
        await using var scope = host.App.Services.CreateAsyncScope();
        var hash = host.App.Configuration["AdminAuth:PasswordHash"];
        await scope.ServiceProvider.GetRequiredService<AdminProvisioning>().ExecuteAsync("import-config", "fixture-admin", importedHash: hash);
        Assert.Equal(hash, (await scope.ServiceProvider.GetRequiredService<AppDbContext>().Users.SingleAsync()).PasswordHash);
        Assert.NotNull((await host.LoginAsync()).GetProperty("token").GetString());
    }

    [PostgresFact]
    public async Task PersistentLockoutCountsConcurrentFailuresAndUsesGenericResponses()
    {
        await using var host = await StartSecurityAsync();
        var failures = await Task.WhenAll(Enumerable.Range(0, 5).Select(_ => host.Client.PostAsJsonAsync("/api/admin/auth/login", new { username = "fixture-admin", password = "incorrect" })));
        Assert.All(failures, response => Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode));
        var bodies = await Task.WhenAll(failures.Select(response => response.Content.ReadAsStringAsync()));
        Assert.Single(bodies.Distinct());
        await using var scope = host.App.Services.CreateAsyncScope();
        var account = await scope.ServiceProvider.GetRequiredService<AppDbContext>().Users.SingleAsync();
        Assert.True(account.LockoutEnd > DateTimeOffset.UtcNow);
        Assert.Equal(HttpStatusCode.Unauthorized, (await host.Client.PostAsJsonAsync("/api/admin/auth/login", new { username = "fixture-admin", password = host.FixturePassword })).StatusCode);
        await ProvisionAsync(host, "enable", "fixture-admin");
        Assert.NotNull((await host.LoginAsync()).GetProperty("token").GetString());
    }

    [PostgresFact]
    public async Task LogoutRevokesOnlyTheAuthenticatedSession()
    {
        await using var host = await StartSecurityAsync();
        var first = (await host.LoginAsync()).GetProperty("token").GetString();
        var second = (await host.LoginAsync()).GetProperty("token").GetString();
        host.UseToken(first);
        Assert.Equal(HttpStatusCode.NoContent, (await host.Client.PostAsync("/api/admin/auth/logout", null)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await host.Client.GetAsync("/api/admin/auth/me")).StatusCode);
        host.UseToken(second);
        Assert.Equal(HttpStatusCode.OK, (await host.Client.GetAsync("/api/admin/auth/me")).StatusCode);
    }

    [PostgresFact]
    public async Task PasswordRotationRejectsOldPasswordAndEveryOldSession()
    {
        await using var host = await StartSecurityAsync();
        host.UseToken((await host.LoginAsync()).GetProperty("token").GetString());
        var password = SyntheticPassword();
        await ProvisionAsync(host, "password", "fixture-admin", password);
        Assert.Equal(HttpStatusCode.Unauthorized, (await host.Client.GetAsync("/api/admin/auth/me")).StatusCode);
        host.UseToken(null);
        Assert.Equal(HttpStatusCode.Unauthorized, (await host.Client.PostAsJsonAsync("/api/admin/auth/login", new { username = "fixture-admin", password = host.FixturePassword })).StatusCode);
        var login = await ReadAsync(await host.Client.PostAsJsonAsync("/api/admin/auth/login", new { username = "fixture-admin", password }));
        host.UseToken(login.GetProperty("token").GetString());
        Assert.Equal(HttpStatusCode.OK, (await host.Client.GetAsync("/api/admin/auth/me")).StatusCode);
        await using var scope = host.App.Services.CreateAsyncScope();
        var account = await scope.ServiceProvider.GetRequiredService<AppDbContext>().Users.SingleAsync();
        Assert.DoesNotContain(password, account.PasswordHash!);
        Assert.True(await scope.ServiceProvider.GetRequiredService<UserManager<AdminUser>>().CheckPasswordAsync(account, password));
    }

    [PostgresFact]
    public async Task DisableAndExplicitRevocationInvalidatePreviouslyIssuedTokens()
    {
        await using var host = await StartSecurityAsync();
        await ProvisionAsync(host, "create", "backup-owner", SyntheticPassword(), owner: true);
        var token = (await host.LoginAsync()).GetProperty("token").GetString();
        host.UseToken(token);
        await ProvisionAsync(host, "disable", "fixture-admin");
        Assert.Equal(HttpStatusCode.Unauthorized, (await host.Client.GetAsync("/api/orders")).StatusCode);
        host.UseToken(null);
        Assert.Equal(HttpStatusCode.Unauthorized, (await host.Client.PostAsJsonAsync("/api/admin/auth/login", new { username = "fixture-admin", password = host.FixturePassword })).StatusCode);
        await ProvisionAsync(host, "enable", "fixture-admin");
        host.UseToken((await host.LoginAsync()).GetProperty("token").GetString());
        await ProvisionAsync(host, "revoke", "fixture-admin");
        Assert.Equal(HttpStatusCode.Unauthorized, (await host.Client.GetAsync("/api/admin/auth/me")).StatusCode);
    }

    [PostgresFact]
    public async Task AdditionalAdminsCannotEscalateRoleThroughLoginPayload()
    {
        await using var host = await StartSecurityAsync();
        var password = SyntheticPassword();
        await ProvisionAsync(host, "create", "ordinary-admin", password);
        var login = await ReadAsync(await host.Client.PostAsJsonAsync("/api/admin/auth/login", new { username = "ordinary-admin", password, role = "Owner", isOwner = true }));
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(login.GetProperty("token").GetString());
        Assert.DoesNotContain(jwt.Claims, c => c.Value == "Owner");
        await ProvisionAsync(host, "role", "ordinary-admin", owner: true);
        host.UseToken(login.GetProperty("token").GetString());
        Assert.Equal(HttpStatusCode.Unauthorized, (await host.Client.GetAsync("/api/admin/auth/me")).StatusCode);
    }

    [PostgresFact]
    public async Task InvalidSignatureUnsignedTokenAndMissingSessionAreRejected()
    {
        await using var host = await StartSecurityAsync();
        var login = await host.LoginAsync();
        var original = new JwtSecurityTokenHandler().ReadJwtToken(login.GetProperty("token").GetString());
        var wrong = new SigningCredentials(new SymmetricSecurityKey(RandomNumberGenerator.GetBytes(64)), SecurityAlgorithms.HmacSha256);
        foreach (var credentials in new SigningCredentials?[] { null, wrong })
        {
            var token = new JwtSecurityToken("Test.Api", "Test.Admin", original.Claims, DateTime.UtcNow.AddMinutes(-1), DateTime.UtcNow.AddMinutes(10), credentials);
            host.UseToken(new JwtSecurityTokenHandler().WriteToken(token));
            Assert.Equal(HttpStatusCode.Unauthorized, (await host.Client.GetAsync("/api/admin/auth/me")).StatusCode);
        }
        host.UseToken(host.CreateTokenWithoutSession());
        Assert.Equal(HttpStatusCode.Unauthorized, (await host.Client.GetAsync("/api/admin/auth/me")).StatusCode);
    }

    [PostgresTheory]
    [InlineData("GET", "/api/orders")]
    [InlineData("GET", "/api/orders/1")]
    [InlineData("PUT", "/api/orders/1")]
    [InlineData("DELETE", "/api/orders/1")]
    [InlineData("POST", "/api/products")]
    [InlineData("PUT", "/api/products/1")]
    [InlineData("PATCH", "/api/products/1")]
    [InlineData("DELETE", "/api/products/1")]
    [InlineData("POST", "/api/products/import-excel")]
    [InlineData("POST", "/api/products/export-excel")]
    [InlineData("POST", "/api/uploads/data-url")]
    public async Task EveryPrivilegedEndpointFamilyDeniesAnonymousAndInsufficientRoles(string method, string path)
    {
        await using var host = await StartSecurityAsync();
        async Task<HttpResponseMessage> Send()
        {
            HttpContent content = JsonContent.Create(new { });
            if (path.EndsWith("import-excel", StringComparison.Ordinal))
            {
                var upload = new MultipartFormDataContent();
                upload.Add(new ByteArrayContent([1, 2]), "file", "synthetic.xlsx");
                content = upload;
            }
            return await host.Client.SendAsync(new HttpRequestMessage(new HttpMethod(method), path) { Content = content });
        }
        Assert.Equal(HttpStatusCode.Unauthorized, (await Send()).StatusCode);
        await host.LoginAsync();
        host.UseToken(host.CreateToken(role: "Customer"));
        Assert.Equal(HttpStatusCode.Forbidden, (await Send()).StatusCode);
    }
}

public sealed class PostgresTheoryAttribute : TheoryAttribute
{
    public PostgresTheoryAttribute()
    {
        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(PostgresFactAttribute.Setting)))
            Skip = "A disposable PostgreSQL database is required.";
    }
}
