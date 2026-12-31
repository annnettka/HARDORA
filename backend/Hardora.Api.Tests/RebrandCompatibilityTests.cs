using System.Buffers.Binary;
using System.Net;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using Hardora.Api.Features.Chat;
using Hardora.Api.Features.Orders;
using Hardora.Api.Options;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Xunit;

namespace Hardora.Api.Tests;

public sealed partial class ApiContractTests
{
    [Theory]
    [InlineData("HARDORA7")]
    [InlineData("COMPZONA7")]
    [InlineData(" compzona7 ")]
    public async Task BrandedAndExistingCouponsKeepTheSameAuthoritativePrice(string code)
    {
        await using var host = await StartMigratedAsync();
        host.UseToken((await host.LoginAsync()).GetProperty("token").GetString());
        var productId = await CreateProductAsync(host, new { title = "Synthetic rebrand coupon", price = 1000, stock = "10", productType = "pc" });
        host.UseToken(null);
        var quote = await ReadAsync(await host.Client.PostAsJsonAsync("/api/orders/quote",
            new { items = new[] { new { productId, qty = 1 } }, promoCode = code }));
        Assert.True(quote.GetProperty("promoApplied").GetBoolean());
        Assert.Equal(70m, quote.GetProperty("discount").GetDecimal());
        Assert.Equal(930m, quote.GetProperty("total").GetDecimal());
        var receipt = await ReadAsync(await SubmitAsync(host, Checkout(productId, total: 930m, promo: code), Guid.NewGuid()));
        Assert.Equal(930m, receipt.GetProperty("total").GetDecimal());
    }

    [PostgresFact]
    public async Task ExistingGuestCookieRemainsAuthorizedAndRevocationInvalidatesBothNames()
    {
        await using var host = await StartMigratedAsync();
        using var start = await host.Client.PostAsJsonAsync("/api/chat/start", new { name = "Synthetic rebrand guest", phone = "fixture" });
        var cookie = Assert.Single(start.Headers.GetValues("Set-Cookie")).Split(';')[0];
        Assert.StartsWith(GuestChat.CookieName + "=", cookie);
        using var legacy = new HttpClient(new HttpClientHandler { UseCookies = false }) { BaseAddress = host.Client.BaseAddress };
        legacy.DefaultRequestHeaders.Add("Cookie", GuestChat.LegacyCookieName + cookie[GuestChat.CookieName.Length..]);
        Assert.Equal(HttpStatusCode.OK, (await legacy.GetAsync("/api/chat/session")).StatusCode);
        using var revoked = await legacy.DeleteAsync("/api/chat/session");
        Assert.Equal(HttpStatusCode.NoContent, revoked.StatusCode);
        var removed = revoked.Headers.GetValues("Set-Cookie").ToArray();
        Assert.Contains(removed, value => value.StartsWith(GuestChat.CookieName + "="));
        Assert.Contains(removed, value => value.StartsWith(GuestChat.LegacyCookieName + "="));
        Assert.Equal(HttpStatusCode.NotFound, (await legacy.GetAsync("/api/chat/session")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await host.Client.GetAsync("/api/chat/session")).StatusCode);
    }

    [PostgresFact]
    public async Task RebrandedPollerCannotBypassAnExistingDeploymentAdvisoryLock()
    {
        var connection = await CreateDatabaseAsync();
        await using var host = await TestHost.StartAsync(connection);
        await using (var scope = host.App.Services.CreateAsyncScope())
            await scope.ServiceProvider.GetRequiredService<Hardora.Api.Data.AppDbContext>().Database.MigrateAsync();
        await using var owner = new NpgsqlConnection(connection);
        await owner.OpenAsync();
        var lockKey = BinaryPrimitives.ReadInt64LittleEndian(SHA256.HashData(Encoding.UTF8.GetBytes("CompZona.TelegramPolling.v1:123456")));
        await using var command = new NpgsqlCommand("SELECT pg_advisory_lock(@key)", owner);
        command.Parameters.AddWithValue("key", lockKey);
        await command.ExecuteNonQueryAsync();
        var store = new TelegramPollingStore(connection, Microsoft.Extensions.Options.Options.Create(new TelegramChatOptions { BotToken = "123456:synthetic-test-only", SupportChatId = -42 }));
        Assert.Null(await store.TryAcquireAsync(CancellationToken.None));
        command.CommandText = "SELECT pg_advisory_unlock(@key)";
        await command.ExecuteNonQueryAsync();
        await using var acquired = await store.TryAcquireAsync(CancellationToken.None);
        Assert.NotNull(acquired);
    }
}
