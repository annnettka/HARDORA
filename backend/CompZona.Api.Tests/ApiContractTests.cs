using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Security.Cryptography;
using System.IdentityModel.Tokens.Jwt;
using System.Text;
using System.Text.Json;
using CompZona.Api.Data;
using CompZona.Api.Features.AdminAuth;
using CompZona.Api.Hosting;
using CompZona.Api.Models;
using CompZona.Api.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Npgsql;
using Xunit;

namespace CompZona.Api.Tests;

public sealed partial class ApiContractTests
{
    [Fact]
    public async Task AdministratorPolicyValidatesRoleIssuerAudienceAlgorithmAndLifetime()
    {
        await using var test = await TestHost.StartAsync();
        var login = await test.LoginAsync();
        var bearer = login.GetProperty("token").GetString();
        Assert.Equal("fixture-admin", login.GetProperty("username").GetString());

        Assert.Equal(HttpStatusCode.Unauthorized, (await test.Client.GetAsync("/api/orders")).StatusCode);
        test.UseToken(bearer);
        Assert.Equal(HttpStatusCode.OK, (await test.Client.GetAsync("/api/admin/auth/me")).StatusCode);

        test.UseToken(test.CreateToken(role: "Customer"));
        Assert.Equal(HttpStatusCode.Forbidden, (await test.Client.GetAsync("/api/orders")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await test.Client.DeleteAsync("/api/products/1")).StatusCode);

        foreach (var token in new[]
        {
            test.CreateToken(issuer: "wrong"),
            test.CreateToken(audience: "wrong"),
            test.CreateToken(algorithm: SecurityAlgorithms.HmacSha512),
            test.CreateToken(expired: true)
        })
        {
            test.UseToken(token);
            Assert.Equal(HttpStatusCode.Unauthorized, (await test.Client.GetAsync("/api/admin/auth/me")).StatusCode);
        }
    }

    [Fact]
    public async Task LoginRateLimitRejectsRepeatedIncorrectPasswords()
    {
        await using var test = await TestHost.StartAsync();
        for (var i = 0; i < 8; i++)
        {
            var response = await test.Client.PostAsJsonAsync("/api/admin/auth/login", new { username = "fixture-admin", password = "wrong" });
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        var blocked = await test.Client.PostAsJsonAsync("/api/admin/auth/login", new { username = "fixture-admin", password = "wrong" });
        Assert.Equal(HttpStatusCode.TooManyRequests, blocked.StatusCode);
    }

    [Fact]
    public async Task UploadRejectsActiveContentAndServesAllowedImages()
    {
        await using var test = await TestHost.StartAsync();
        const string png = "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/x8AAwMCAO+jP1sAAAAASUVORK5CYII=";
        var payload = new { dataUrl = "data:image/png;base64," + png };
        Assert.Equal(HttpStatusCode.Unauthorized,
            (await test.Client.PostAsJsonAsync("/api/uploads/data-url", payload)).StatusCode);
        test.UseToken((await test.LoginAsync()).GetProperty("token").GetString());

        var spoof = await test.Client.PostAsJsonAsync("/api/uploads/data-url", new { dataUrl = "data:image/png;base64,PHNjcmlwdD4=" });
        Assert.Equal(HttpStatusCode.BadRequest, spoof.StatusCode);
        var uploaded = await ReadAsync(await test.Client.PostAsJsonAsync("/api/uploads/data-url", payload));
        var file = await test.Client.GetAsync(uploaded.GetProperty("url").GetString());
        Assert.Equal(HttpStatusCode.OK, file.StatusCode);
        Assert.Equal("image/png", file.Content.Headers.ContentType?.MediaType);
        Assert.Contains("nosniff", file.Headers.GetValues("X-Content-Type-Options"));
        Assert.Equal(Convert.FromBase64String(png), await file.Content.ReadAsByteArrayAsync());
    }

    [Fact]
    public async Task ProductionCorsRequiresAnExplicitOrigin()
    {
        await using var test = await TestHost.StartAsync();
        using var request = new HttpRequestMessage(HttpMethod.Get, "/health");
        request.Headers.Add("Origin", "https://unlisted.example");
        using var response = await test.Client.SendAsync(request);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.False(response.Headers.Contains("Access-Control-Allow-Origin"));
    }

    [Fact]
    public async Task ConfiguredOriginAndApiSecurityHeadersAreReturned()
    {
        await using var test = await TestHost.StartAsync(settings: ["--Cors:Origins:0=https://store.example.test"]);
        using var request = new HttpRequestMessage(HttpMethod.Get, "/health");
        request.Headers.Add("Origin", "https://store.example.test");
        using var response = await test.Client.SendAsync(request);
        Assert.Equal("https://store.example.test", Assert.Single(response.Headers.GetValues("Access-Control-Allow-Origin")));
        Assert.Equal("DENY", Assert.Single(response.Headers.GetValues("X-Frame-Options")));
        Assert.Contains("frame-ancestors 'none'", Assert.Single(response.Headers.GetValues("Content-Security-Policy")));
        Assert.Equal("no-referrer", Assert.Single(response.Headers.GetValues("Referrer-Policy")));
    }

    [PostgresFact]
    public async Task MigrationsCatalogCheckoutAndAdminEditsWorkOnPostgres()
    {
        var connection = await CreateDatabaseAsync();
        await using var test = await TestHost.StartAsync(connection);
        await using var scope = test.App.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        const string beforeTrigger = "20260329152417_AddChatSupport";
        var migrator = db.GetService<IMigrator>();
        await migrator.MigrateAsync(beforeTrigger);
        const int productId = 987600;
        await db.Database.ExecuteSqlRawAsync("""
            INSERT INTO "Products" ("Id", "Title", "Short", "Description", "Price", "SalePrice", "Stock", "Sku",
                "Categories", "Brands", "Tags", "Images", "MainImage", "CreatedAt", "ProductType")
            VALUES (987600, 'Fixture system', '', '', 1000, 900, 'in_stock', '',
                ARRAY[]::text[], ARRAY[]::text[], ARRAY[]::text[], ARRAY[]::text[], '', now(), 'pc')
            """);
        await migrator.MigrateAsync();
        Assert.Contains("20261104090000_AlignCatalogAndCheckoutSchema", await db.Database.GetAppliedMigrationsAsync());

        var search = await ReadAsync(await test.Client.PostAsJsonAsync("/api/products/search",
            new { productType = "pc", search = "Fixture", pageSize = 1 }));
        Assert.Equal(1, search.GetProperty("total").GetInt32());
        Assert.Equal(productId, search.GetProperty("items")[0].GetProperty("id").GetInt32());
        Assert.Equal(JsonValueKind.Object, search.GetProperty("facets").ValueKind);

        var cart = await ReadAsync(await test.Client.PostAsJsonAsync("/api/cart/add", new { productId, qty = 2 }));
        Assert.Equal(1800, cart.GetProperty("subtotal").GetDecimal());

        var rejectedBatch = await test.Client.PostAsJsonAsync("/api/cart/add-items",
            new[] { new { productId, qty = 1 }, new { productId = int.MaxValue, qty = 1 } });
        Assert.Equal(HttpStatusCode.NotFound, rejectedBatch.StatusCode);
        var unchangedCart = await ReadAsync(await test.Client.GetAsync("/api/cart"));
        Assert.Equal(2, unchangedCart.GetProperty("items")[0].GetProperty("qty").GetInt32());

        var cartAdds = await Task.WhenAll(
            test.Client.PostAsJsonAsync("/api/cart/add-items", new[] { new { productId, qty = 1 } }),
            test.Client.PostAsJsonAsync("/api/cart/add-items", new[] { new { productId, qty = 1 } }));
        Assert.All(cartAdds, response => Assert.Equal(HttpStatusCode.OK, response.StatusCode));
        var updatedCart = await ReadAsync(await test.Client.GetAsync("/api/cart"));
        Assert.Equal(4, updatedCart.GetProperty("items")[0].GetProperty("qty").GetInt32());

        const string customer = "Synthetic Buyer";
        var checkout = new
        {
            customer = new { name = customer, phone = "0000000000", email = "buyer@example.test" },
            delivery = new { service = "Самовивіз", tracking = "untrusted" },
            items = new[] { new { productId, title = "untrusted", price = 1, qty = 2 } },
            promoCode = "COMPZONA7",
            status = "paid",
            total = 1674
        };
        test.Client.DefaultRequestHeaders.Add("X-Idempotency-Key", Guid.NewGuid().ToString());
        var result = await ReadAsync(await test.Client.PostAsJsonAsync("/api/orders", checkout));
        Assert.Equal(1674, result.GetProperty("total").GetDecimal());
        Assert.Equal(2, result.EnumerateObject().Count());

        var replay = await ReadAsync(await test.Client.PostAsJsonAsync("/api/orders", checkout));
        Assert.Equal(result.GetProperty("id").GetInt32(), replay.GetProperty("id").GetInt32());
        var different = new { checkout.items, checkout.delivery, customer = new { name = "Different Buyer", phone = "1111111111" } };
        Assert.Equal(HttpStatusCode.Conflict, (await test.Client.PostAsJsonAsync("/api/orders", different)).StatusCode);
        test.Client.DefaultRequestHeaders.Remove("X-Idempotency-Key");
        Assert.Equal(HttpStatusCode.Conflict, (await test.Client.PostAsJsonAsync("/api/orders",
            new { checkout.customer, checkout.items, checkout.delivery, total = 2 })).StatusCode);
        Assert.Equal(1, await db.Orders.CountAsync());

        var chat = await ReadAsync(await test.Client.PostAsJsonAsync("/api/chat/start", new { name = customer, phone = "0000000000" }));
        var sessionId = chat.GetProperty("sessionId").GetGuid();
        var message = await test.Client.PostAsJsonAsync("/api/chat/message", new { sessionId, text = "Synthetic chat" });
        Assert.Equal(HttpStatusCode.OK, message.StatusCode);
        var messages = await ReadAsync(await test.Client.GetAsync($"/api/chat/messages/{sessionId}"));
        Assert.Single(messages.GetProperty("items").EnumerateArray());

        test.UseToken((await test.LoginAsync()).GetProperty("token").GetString());
        var orderList = await ReadAsync(await test.Client.GetAsync("/api/orders?status=new"));
        var order = Assert.Single(orderList.EnumerateArray());
        Assert.Equal("Fixture system", order.GetProperty("items")[0].GetProperty("title").GetString());
        Assert.Equal(900, order.GetProperty("items")[0].GetProperty("price").GetDecimal());
        Assert.Equal("", order.GetProperty("delivery").GetProperty("tracking").GetString());

        var part = await ReadAsync(await test.Client.PostAsJsonAsync("/api/products",
            new { title = "Synthetic cooler", price = 200, productType = "part", partKind = "cooler", cooler = new { heatPipes = "4" } }));
        var partId = part.GetProperty("id").GetInt32();
        Assert.Equal("4", part.GetProperty("cooler").GetProperty("heatPipes").GetString());
        Assert.Equal(HttpStatusCode.OK, (await test.Client.DeleteAsync($"/api/products/{partId}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await test.Client.GetAsync($"/api/products/{partId}")).StatusCode);

        var detail = await ReadAsync(await test.Client.GetAsync($"/api/products/{productId}"));
        var version = detail.GetProperty("rowVersion").GetString();
        var updated = await ReadAsync(await test.Client.PutAsJsonAsync($"/api/products/{productId}",
            new { title = "Edited system", rowVersion = version }));
        Assert.NotEqual(version, updated.GetProperty("rowVersion").GetString());
        Assert.Equal("Edited system", updated.GetProperty("title").GetString());
        Assert.Equal(HttpStatusCode.Conflict, (await test.Client.PutAsJsonAsync($"/api/products/{productId}",
            new { title = "Stale write", rowVersion = version })).StatusCode);

        using var exported = await test.Client.PostAsJsonAsync("/api/products/export-excel", new { pc = true });
        Assert.Equal(HttpStatusCode.OK, exported.StatusCode);
        using var multipart = new MultipartFormDataContent();
        multipart.Add(new ByteArrayContent(await exported.Content.ReadAsByteArrayAsync()), "file", "products.xlsx");
        var imported = await ReadAsync(await test.Client.PostAsync("/api/products/import-excel", multipart));
        Assert.Equal(1, imported.GetProperty("updated").GetInt32());
        Assert.Equal(0, imported.GetProperty("created").GetInt32());
    }


    [PostgresFact]
    public async Task CheckoutReservesTheFinalUnitOnceAndReturnsOnlyAnImmutableReceipt()
    {
        await using var test = await StartMigratedAsync();
        var admin = (await test.LoginAsync()).GetProperty("token").GetString();
        test.UseToken(admin);
        var productId = await CreateProductAsync(test, new { title = "Last unit", price = 101, stock = "1", productType = "pc" });
        var zeroStock = await CreateProductAsync(test, new { title = "Unavailable", price = 20, stock = "0", productType = "pc" });
        test.UseToken(null);

        Assert.Equal(HttpStatusCode.Conflict, (await test.Client.PostAsJsonAsync("/api/cart/add",
            new { productId = zeroStock, qty = 1 })).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await test.Client.PostAsJsonAsync("/api/cart/add",
            new { productId, qty = -1 })).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await SubmitAsync(test, Checkout(zeroStock), Guid.NewGuid())).StatusCode);

        var quote = await ReadAsync(await test.Client.PostAsJsonAsync("/api/orders/quote",
            new { items = new[] { new { productId, qty = 1 } }, promoCode = "COMPZONA7" }));
        Assert.Equal(94m, quote.GetProperty("total").GetDecimal());

        var firstKey = Guid.NewGuid();
        var secondKey = Guid.NewGuid();
        var request = Checkout(productId, total: 94m);
        var attempts = await Task.WhenAll(SubmitAsync(test, request, firstKey), SubmitAsync(test, request, secondKey));
        Assert.Single(attempts, response => response.StatusCode == HttpStatusCode.Conflict);
        var winner = attempts[0].IsSuccessStatusCode ? 0 : 1;
        var key = winner == 0 ? firstKey : secondKey;
        var receipt = await ReadAsync(attempts[winner]);
        var orderId = receipt.GetProperty("id").GetInt32();
        Assert.Equal(94m, receipt.GetProperty("total").GetDecimal());
        Assert.Equal(2, receipt.EnumerateObject().Count());
        Assert.Equal("0", (await ReadAsync(await test.Client.GetAsync($"/api/products/{productId}"))).GetProperty("stock").GetString());

        test.UseToken(admin);
        var order = await ReadAsync(await test.Client.GetAsync($"/api/orders/{orderId}"));
        var version = order.GetProperty("version").GetGuid();
        Assert.Equal(HttpStatusCode.Conflict, (await test.Client.PutAsJsonAsync($"/api/orders/{orderId}",
            new { status = "shipped", version })).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await test.Client.PutAsJsonAsync($"/api/orders/{orderId}",
            new { status = "processing", version, total = 0 })).StatusCode);
        var updated = await ReadAsync(await test.Client.PutAsJsonAsync($"/api/orders/{orderId}",
            new { status = "processing", version, delivery = new { service = "Самовивіз", tracking = "SYNTHETIC-TRACKING" } }));
        Assert.NotEqual(version, updated.GetProperty("version").GetGuid());
        Assert.Equal(HttpStatusCode.Conflict, (await test.Client.PutAsJsonAsync($"/api/orders/{orderId}",
            new { status = "cancelled", version })).StatusCode);
        await ReadAsync(await test.Client.PutAsJsonAsync($"/api/orders/{orderId}",
            new { status = "cancelled", version = updated.GetProperty("version").GetGuid() }));
        Assert.Equal("1", (await ReadAsync(await test.Client.GetAsync($"/api/products/{productId}"))).GetProperty("stock").GetString());
        Assert.Equal(HttpStatusCode.OK, (await test.Client.DeleteAsync($"/api/orders/{orderId}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await test.Client.GetAsync($"/api/orders/{orderId}")).StatusCode);

        test.UseToken(null);
        Assert.Equal(receipt.GetRawText(), (await ReadAsync(await SubmitAsync(test, request, key))).GetRawText());
        Assert.Equal(HttpStatusCode.Conflict, (await SubmitAsync(test, Checkout(productId, total: 101m, promo: ""), key)).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await SubmitAsync(test, Checkout(productId, total: 93.93m), key)).StatusCode);

        var sameKey = Guid.NewGuid();
        var retries = await Task.WhenAll(SubmitAsync(test, request, sameKey), SubmitAsync(test, request, sameKey));
        var first = await ReadAsync(retries[0]);
        var second = await ReadAsync(retries[1]);
        Assert.Equal(first.GetProperty("id").GetInt32(), second.GetProperty("id").GetInt32());
    }

    [PostgresFact]
    public async Task ChatIdDoesNotAuthorizeReadsWritesOrProfileChanges()
    {
        await using var test = await StartMigratedAsync();
        using var otherBrowser = new HttpClient { BaseAddress = test.Client.BaseAddress };
        using var start = await test.Client.PostAsJsonAsync("/api/chat/start", new { name = "Fixture guest", phone = "0000000000" });
        var cookie = Assert.Single(start.Headers.GetValues("Set-Cookie"));
        Assert.Contains("httponly", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("samesite=strict", cookie, StringComparison.OrdinalIgnoreCase);
        var profile = await ReadAsync(start);
        var sessionId = profile.GetProperty("sessionId").GetGuid();

        Assert.Equal(HttpStatusCode.NotFound, (await otherBrowser.GetAsync($"/api/chat/messages/{sessionId}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await otherBrowser.PostAsJsonAsync("/api/chat/message",
            new { sessionId, text = "Injected message" })).StatusCode);
        var unrelated = await ReadAsync(await otherBrowser.PostAsJsonAsync("/api/chat/start",
            new { existingSessionId = sessionId, name = "Other fixture", phone = "1111111111" }));
        Assert.NotEqual(sessionId, unrelated.GetProperty("sessionId").GetGuid());
        Assert.Equal("Fixture guest", (await ReadAsync(await test.Client.GetAsync("/api/chat/session"))).GetProperty("name").GetString());

        var sent = await ReadAsync(await test.Client.PostAsJsonAsync("/api/chat/message", new { sessionId, text = "Fixture message" }));
        var messageId = sent.GetProperty("item").GetProperty("id").GetInt32();
        Assert.Single((await ReadAsync(await test.Client.GetAsync("/api/chat/messages"))).GetProperty("items").EnumerateArray());
        Assert.Empty((await ReadAsync(await test.Client.GetAsync($"/api/chat/messages?afterId={messageId}"))).GetProperty("items").EnumerateArray());

        await using var scope = test.App.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.ChatSessions.Where(session => session.Id == sessionId)
            .ExecuteUpdateAsync(setters => setters.SetProperty(session => session.CreatedAtUtc, DateTime.UtcNow.AddDays(-8)));
        Assert.Equal(HttpStatusCode.NotFound, (await test.Client.GetAsync("/api/chat/session")).StatusCode);
    }

    [PostgresFact]
    public async Task RevokingChatAccessKeepsItsTranscript()
    {
        await using var test = await StartMigratedAsync();
        using var start = await test.Client.PostAsJsonAsync("/api/chat/start", new { name = "Fixture", phone = "0000000000" });
        var credential = Assert.Single(start.Headers.GetValues("Set-Cookie")).Split(';')[0];
        var profile = await ReadAsync(start);
        var sessionId = profile.GetProperty("sessionId").GetGuid();
        await ReadAsync(await test.Client.PostAsJsonAsync("/api/chat/message", new { sessionId, text = "Synthetic transcript" }));
        Assert.Equal(HttpStatusCode.NoContent, (await test.Client.DeleteAsync("/api/chat/session")).StatusCode);

        using var replay = new HttpClient(new HttpClientHandler { UseCookies = false }) { BaseAddress = test.Client.BaseAddress };
        replay.DefaultRequestHeaders.Add("Cookie", credential);
        Assert.Equal(HttpStatusCode.NotFound, (await replay.GetAsync("/api/chat/session")).StatusCode);
        await using var scope = test.App.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        Assert.Single(await db.ChatMessages.Where(message => message.SessionId == sessionId).ToListAsync());
    }

    [PostgresFact]
    public async Task IncomingTelegramReplyIsVisibleOnlyToTheOriginalGuestCapability()
    {
        var connection = await CreateDatabaseAsync();
        await using var test = await TestHost.StartAsync(connection);
        await using var scope = test.App.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Database.MigrateAsync();
        using var other = new HttpClient { BaseAddress = test.Client.BaseAddress };
        var first = await ReadAsync(await test.Client.PostAsJsonAsync("/api/chat/start", new { name = "First", phone = "fixture" }));
        var second = await ReadAsync(await other.PostAsJsonAsync("/api/chat/start", new { name = "Second", phone = "fixture" }));
        var sessionId = first.GetProperty("sessionId").GetGuid();
        var otherId = second.GetProperty("sessionId").GetGuid();
        var sent = await ReadAsync(await test.Client.PostAsJsonAsync("/api/chat/message", new { sessionId, text = "Synthetic question" }));
        var id = sent.GetProperty("item").GetProperty("id").GetInt32();
        await db.ChatMessages.Where(message => message.Id == id)
            .ExecuteUpdateAsync(update => update.SetProperty(message => message.TelegramAdminMessageId, 11));

        var options = Microsoft.Extensions.Options.Options.Create(new CompZona.Api.Options.TelegramChatOptions
        { Enabled = true, BotToken = "123456:synthetic-test-only", SupportChatId = -100123456 });
        var store = new CompZona.Api.Features.Chat.TelegramPollingStore(connection, options);
        await using var owner = await store.TryAcquireAsync(CancellationToken.None);
        Assert.NotNull(owner);
        await owner.ProcessAsync(new Telegram.Bot.Types.Update
        {
            Id = 100,
            Message = new Telegram.Bot.Types.Message
            {
                Id = 500,
                Chat = new Telegram.Bot.Types.Chat { Id = options.Value.SupportChatId },
                Text = "Synthetic staff reply",
                From = new Telegram.Bot.Types.User { Id = 42, FirstName = "Staff" },
                ReplyToMessage = new Telegram.Bot.Types.Message { Id = 11 }
            }
        }, CancellationToken.None);
        var items = (await ReadAsync(await test.Client.GetAsync("/api/chat/messages"))).GetProperty("items").EnumerateArray().ToArray();
        Assert.Equal(2, items.Length);
        Assert.Equal("agent", items[1].GetProperty("role").GetString());
        Assert.Equal("Synthetic staff reply", items[1].GetProperty("text").GetString());
        Assert.Empty((await ReadAsync(await other.GetAsync("/api/chat/messages"))).GetProperty("items").EnumerateArray());
        Assert.Equal(HttpStatusCode.NotFound, (await other.GetAsync($"/api/chat/messages/{sessionId}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await test.Client.GetAsync($"/api/chat/messages/{otherId}")).StatusCode);
    }

    [PostgresFact]
    public async Task ConcurrentMigrationStartupUsesOneDatabaseLock()
    {
        await using var test = await TestHost.StartAsync(await CreateDatabaseAsync(), settings: ["--APPLY_MIGRATIONS=true"]);
        await Task.WhenAll(ApiApplication.InitializeDatabaseAsync(test.App, explicitMigration: true), ApiApplication.InitializeDatabaseAsync(test.App, explicitMigration: true));
        await using var scope = test.App.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        Assert.Empty(await db.Database.GetPendingMigrationsAsync());
    }

    [PostgresFact]
    public async Task SubtypeFacetsMatchPredicatesAndExplicitNullClearsSalePrice()
    {
        await using var test = await StartMigratedAsync();
        test.UseToken((await test.LoginAsync()).GetProperty("token").GetString());
        var id = await CreateProductAsync(test, new
        {
            title = "Fixture cooler",
            price = 101,
            salePrice = 90,
            productType = "part",
            purpose = "Home, Work",
            cooler = new { heatPipes = "4" }
        });
        var filter = new Dictionary<string, string[]> { ["heatpipes"] = ["4"], ["PURPOSE"] = ["work"] };
        var search = await ReadAsync(await test.Client.PostAsJsonAsync("/api/products/search",
            new { productType = "part", filters = filter }));
        Assert.Equal(1, search.GetProperty("total").GetInt32());
        var heatPipes = Assert.Single(search.GetProperty("facets").GetProperty("heatPipes").EnumerateArray());
        Assert.Equal("4", heatPipes.GetProperty("value").GetString());
        filter["PURPOSE"] = ["wor"];
        var partial = await ReadAsync(await test.Client.PostAsJsonAsync("/api/products/search",
            new { productType = "part", filters = filter }));
        Assert.Equal(0, partial.GetProperty("total").GetInt32());

        var unchanged = await ReadAsync(await test.Client.PutAsJsonAsync($"/api/products/{id}", new { title = "Edited cooler" }));
        Assert.Equal(90m, unchanged.GetProperty("salePrice").GetDecimal());
        var cleared = await ReadAsync(await test.Client.PutAsJsonAsync($"/api/products/{id}",
            new { salePrice = (decimal?)null, rowVersion = unchanged.GetProperty("rowVersion").GetString() }));
        Assert.Equal(JsonValueKind.Null, cleared.GetProperty("salePrice").ValueKind);
        Assert.Equal(HttpStatusCode.BadRequest, (await test.Client.PutAsJsonAsync($"/api/products/{id}", new { price = -1 })).StatusCode);
    }

    [PostgresFact]
    public async Task ExcelRejectsDuplicateSkuAndInvalidPriceWithoutPartiallyImporting()
    {
        await using var test = await StartMigratedAsync();
        test.UseToken((await test.LoginAsync()).GetProperty("token").GetString());
        Assert.Equal(HttpStatusCode.BadRequest, await UploadWorkbookAsync(test, ("fixture-a", "1"), ("fixture-a", "2")));
        Assert.Equal(HttpStatusCode.BadRequest, await UploadWorkbookAsync(test, ("fixture-a", "1"), ("fixture-b", "invalid")));
        var products = await ReadAsync(await test.Client.GetAsync("/api/products"));
        Assert.Empty(products.EnumerateArray());
    }

    [PostgresFact]
    public async Task ConfiguratorBatchRequiresCorrectSlotsAndMatchingHardware()
    {
        await using var test = await StartMigratedAsync();
        test.UseToken((await test.LoginAsync()).GetProperty("token").GetString());
        var cpu = await CreateProductAsync(test, new { title = "CPU", productType = "part", partKind = "cpu", cpu = new { socket = "AM5" } });
        var board = await CreateProductAsync(test, new
        {
            title = "Board",
            productType = "part",
            partKind = "motherboard",
            motherboard = new { socket = "AM4" }
        });
        var compatibleBoard = await CreateProductAsync(test, new
        {
            title = "Compatible board",
            productType = "part",
            partKind = "motherboard",
            motherboard = new { socket = "AM5", formFactor = "Micro-ATX" }
        });
        var ram = await CreateProductAsync(test, new { title = "RAM", productType = "part", partKind = "ram" });
        var psu = await CreateProductAsync(test, new { title = "PSU", productType = "part", partKind = "psu" });
        var chassis = await CreateProductAsync(test, new
        {
            title = "Chassis",
            productType = "part",
            partKind = "case",
            casePart = new { mbFormFactor = "ATX/MicroATX/Mini-ITX" }
        });
        var smallChassis = await CreateProductAsync(test, new
        {
            title = "Small chassis",
            productType = "part",
            partKind = "case",
            casePart = new { mbFormFactor = "Mini-ITX" }
        });
        test.UseToken(null);

        var catalog = await ReadAsync(await test.Client.PostAsJsonAsync("/api/products/search",
            new { productType = "part", category = "Материнські плати", includeFacets = false }));
        Assert.Contains(catalog.GetProperty("items").EnumerateArray(), row => row.GetProperty("id").GetInt32() == compatibleBoard);

        var wrong = new[] { cpu, board, ram, psu, chassis }.Select(id => new { productId = id, qty = 1 });
        Assert.Equal(HttpStatusCode.BadRequest, (await test.Client.PostAsJsonAsync("/api/cart/add-configuration", wrong)).StatusCode);
        var wrongCase = new[] { cpu, compatibleBoard, ram, psu, smallChassis }.Select(id => new { productId = id, qty = 1 });
        Assert.Equal(HttpStatusCode.BadRequest, (await test.Client.PostAsJsonAsync("/api/cart/add-configuration", wrongCase)).StatusCode);
        Assert.Empty((await ReadAsync(await test.Client.GetAsync("/api/cart"))).GetProperty("items").EnumerateArray());
        var correct = new[] { cpu, compatibleBoard, ram, psu, chassis }.Select(id => new { productId = id, qty = 1 });
        var result = await ReadAsync(await test.Client.PostAsJsonAsync("/api/cart/add-configuration", correct));
        Assert.Equal(5, result.GetProperty("items").GetArrayLength());
    }

    [PostgresFact]
    public async Task NotificationFailureLeavesOneRetryableJobForOneOrder()
    {
        var telegram = new FailingOnceTelegram();
        await using var test = await TestHost.StartAsync(await CreateDatabaseAsync(), telegram);
        test.UseToken((await test.LoginAsync()).GetProperty("token").GetString());
        var productId = await CreateProductAsync(test, new { title = "Notification fixture", price = 101, stock = "1", productType = "pc" });
        test.UseToken(null);
        var key = Guid.NewGuid();
        await ReadAsync(await SubmitAsync(test, Checkout(productId), key));
        await ReadAsync(await SubmitAsync(test, Checkout(productId), key));
        await using var scope = test.App.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var retry = await WaitForJobAsync(db, job => job.Attempts == 1 &&
            job.DeliveredAtUtc is null && job.NextAttemptUtc < DateTime.UtcNow.AddMinutes(3));
        Assert.Equal(1, telegram.Attempts);
        await db.Set<NotificationJob>().Where(job => job.Id == retry.Id)
            .ExecuteUpdateAsync(update => update.SetProperty(job => job.NextAttemptUtc, DateTime.UtcNow.AddSeconds(-1)));
        var delivered = await WaitForJobAsync(db, job => job.DeliveredAtUtc is not null);
        Assert.Equal(2, delivered.Attempts);
        Assert.Equal(2, telegram.Attempts);
    }

    private static async Task<NotificationJob> WaitForJobAsync(AppDbContext db, Func<NotificationJob, bool> predicate)
    {
        using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(15));
        while (true)
        {
            var job = await db.Set<NotificationJob>().AsNoTracking().SingleAsync(deadline.Token);
            if (predicate(job))
                return job;
            await Task.Delay(100, deadline.Token);
        }
    }

    private sealed class FailingOnceTelegram : ITelegramService
    {
        private int _attempts;
        public int Attempts => Volatile.Read(ref _attempts);

        public Task SendNewOrderAsync(Order order, CancellationToken cancellationToken = default) =>
            Interlocked.Increment(ref _attempts) == 1
                ? Task.FromException(new HttpRequestException("Synthetic notification failure"))
                : Task.CompletedTask;
    }


    [PostgresFact]
    public async Task CommerceMigrationKeepsLegacyRowsAndPreventsNewIdentityCollisions()
    {
        await using var test = await TestHost.StartAsync(await CreateDatabaseAsync());
        await using var scope = test.App.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var migrator = db.GetService<IMigrator>();
        await migrator.MigrateAsync("20261104092000_DurableNotifications");
        await db.Database.ExecuteSqlRawAsync("""
            INSERT INTO "Products" ("Id", "Title", "Price", "Stock", "Sku", "Categories", "Brands", "Tags", "Images",
                "MainImage", "CreatedAt", "ProductType") VALUES
                (9001, 'Old A', -3, '-1', 'OLD-DUP', ARRAY[]::text[], ARRAY[]::text[], ARRAY[]::text[], ARRAY[]::text[], '', now(), 'pc'),
                (9002, 'Old B', 10, 'In stock', 'OLD-DUP', ARRAY[]::text[], ARRAY[]::text[], ARRAY[]::text[], ARRAY[]::text[], '', now(), 'pc');
            INSERT INTO "Carts" ("Id", "CreatedAt", "UpdatedAt") VALUES
                ('973c6ceb-e64a-47c9-a373-5bfcfefdc985', now(), now());
            INSERT INTO "CartItems" ("CartId", "ProductId", "Title", "Price", "Qty") VALUES
                ('973c6ceb-e64a-47c9-a373-5bfcfefdc985', 9002, 'Old B', 10, 1),
                ('973c6ceb-e64a-47c9-a373-5bfcfefdc985', 9002, 'Old B', 10, 2);
            """);
        await migrator.MigrateAsync();
        Assert.Equal(2, await db.Products.CountAsync(product => product.Sku == "OLD-DUP"));
        Assert.Equal(-3, await db.Products.Where(product => product.Id == 9001).Select(product => product.Price).SingleAsync());
        Assert.Equal(3, await db.CartItems.SumAsync(item => item.Qty));

        var duplicate = await Assert.ThrowsAsync<PostgresException>(() => db.Database.ExecuteSqlRawAsync("""
            INSERT INTO "CartItems" ("CartId", "ProductId", "Title", "Price", "Qty") VALUES
                ('973c6ceb-e64a-47c9-a373-5bfcfefdc985', 9002, 'Old B', 10, 1);
            """));
        Assert.Equal("IX_CartItems_CartId_ProductId", duplicate.ConstraintName);
        var invalid = await Assert.ThrowsAsync<PostgresException>(() => db.Database.ExecuteSqlRawAsync("""
            INSERT INTO "CartItems" ("CartId", "ProductId", "Title", "Price", "Qty") VALUES
                ('973c6ceb-e64a-47c9-a373-5bfcfefdc985', 9001, 'Invalid', 10, 0);
            """));
        Assert.Equal("CK_CartItems_Values", invalid.ConstraintName);

        test.UseToken((await test.LoginAsync()).GetProperty("token").GetString());
        Assert.Equal(HttpStatusCode.Conflict, (await test.Client.PostAsJsonAsync("/api/products",
            new { title = "No new duplicates", price = 5, sku = " OLD-DUP " })).StatusCode);
        var concurrent = await Task.WhenAll(
            test.Client.PostAsJsonAsync("/api/products", new { title = "First", price = 5, sku = "NEW-SKU" }),
            test.Client.PostAsJsonAsync("/api/products", new { title = "Second", price = 5, sku = " NEW-SKU " }));
        Assert.Single(concurrent, result => result.IsSuccessStatusCode);
        Assert.Single(concurrent, result => result.StatusCode == HttpStatusCode.Conflict);
        var product = await ReadAsync(concurrent.Single(result => result.IsSuccessStatusCode));
        var productId = product.GetProperty("id").GetInt32();
        var cleared = await ReadAsync(await test.Client.PutAsJsonAsync($"/api/products/{productId}",
            new { sku = (string?)null }));
        Assert.Equal(JsonValueKind.Null, cleared.GetProperty("sku").ValueKind);

        var order = await ReadAsync(await SubmitAsync(test, Checkout(productId), Guid.NewGuid()));
        var id = order.GetProperty("id").GetInt32();
        var unbalanced = await Assert.ThrowsAsync<PostgresException>(() => db.Database.ExecuteSqlInterpolatedAsync(
            $"""UPDATE "Orders" SET "Total" = 9999 WHERE "Id" = {id}"""));
        Assert.Equal("CK_Orders_LineTotal", unbalanced.ConstraintName);
    }

    [PostgresFact]
    public async Task CatalogPagingAndFacetsAreBoundedAndEditsAreImmediatelyVisible()
    {
        await using var test = await StartMigratedAsync("--CatalogLimits:MaxFacetProducts=2", "--CatalogLimits:MaxWorkbookRows=2");
        test.UseToken((await test.LoginAsync()).GetProperty("token").GetString());
        var id = await CreateProductAsync(test, new { title = "Literal % fixture", productType = "pc" });
        await CreateProductAsync(test, new { title = "Another fixture", productType = "pc" });
        await CreateProductAsync(test, new { title = "Third fixture", productType = "pc" });
        var page = await ReadAsync(await test.Client.GetAsync("/api/products?paged=true&page=2&pageSize=1"));
        Assert.Equal(2, page.GetProperty("page").GetInt32());
        Assert.Equal(3, page.GetProperty("total").GetInt32());
        Assert.Single(page.GetProperty("items").EnumerateArray());
        Assert.Single((await ReadAsync(await test.Client.PostAsJsonAsync("/api/systems/search?pageSize=1", new { }))).EnumerateArray());

        var large = await ReadAsync(await test.Client.PostAsJsonAsync("/api/products/search", new { productType = "pc" }));
        Assert.True(large.GetProperty("facetsOmitted").GetBoolean());
        Assert.Empty(large.GetProperty("facets").EnumerateObject());
        var literal = new { search = "%" };
        var search = await ReadAsync(await test.Client.PostAsJsonAsync("/api/products/search", literal));
        Assert.False(search.GetProperty("facetsOmitted").GetBoolean());
        Assert.Single(search.GetProperty("items").EnumerateArray());
        await ReadAsync(await test.Client.PutAsJsonAsync($"/api/products/{id}", new { title = "Edited % fixture" }));
        search = await ReadAsync(await test.Client.PostAsJsonAsync("/api/products/search", literal));
        Assert.Equal("Edited % fixture", search.GetProperty("items")[0].GetProperty("title").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, (await test.Client.PostAsJsonAsync("/api/products/export-excel", new { })).StatusCode);
        test.UseToken(null);
        var publicDetail = await ReadAsync(await test.Client.GetAsync($"/api/products/{id}"));
        Assert.False(publicDetail.TryGetProperty("rowVersion", out _));
        Assert.Equal(HttpStatusCode.NotFound, (await test.Client.GetAsync("/api/products/missing")).StatusCode);
    }


    [PostgresFact]
    public async Task TypedCheckoutReconcilesOnlyPurchasedLinesAndRollsBackOnAStaleQuote()
    {
        await using var test = await StartMigratedAsync();
        test.UseToken((await test.LoginAsync()).GetProperty("token").GetString());
        var ordered = await CreateProductAsync(test, new { title = "Ordered", price = 10, stock = "4" });
        var later = await CreateProductAsync(test, new { title = "Added separately", price = 20, stock = "4" });
        test.UseToken(null);
        var empty = await ReadAsync(await test.Client.GetAsync("/api/cart"));
        Assert.Empty(empty.GetProperty("items").EnumerateArray());
        foreach (var id in new[] { ordered, later })
            await ReadAsync(await test.Client.PostAsJsonAsync("/api/cart/add", new { productId = id, qty = 2 }));
        using var other = new HttpClient { BaseAddress = test.Client.BaseAddress };
        Assert.Empty((await ReadAsync(await other.GetAsync("/api/cart"))).GetProperty("items").EnumerateArray());

        object CheckoutRequest(decimal total, string deliveryMode = "pickup") => new
        {
            customer = new { name = "Fixture Buyer", phone = "0000000000" },
            delivery = new { },
            fulfillment = new { deliveryMode, paymentMethod = "cod" },
            items = new[] { new { productId = ordered, qty = 1 } },
            total
        };

        var key = Guid.NewGuid();
        Assert.Equal(HttpStatusCode.BadRequest, (await test.Client.PostAsJsonAsync("/api/orders", CheckoutRequest(10))).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await SubmitAsync(test, CheckoutRequest(10, "nova_courier"), key)).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await SubmitAsync(test, CheckoutRequest(1), key)).StatusCode);
        var unchanged = await ReadAsync(await test.Client.GetAsync("/api/cart"));
        Assert.All(unchanged.GetProperty("items").EnumerateArray(), item => Assert.Equal(2, item.GetProperty("qty").GetInt32()));

        var receipt = await ReadAsync(await SubmitAsync(test, CheckoutRequest(10), key));
        var replay = await ReadAsync(await SubmitAsync(test, CheckoutRequest(10), key));
        Assert.Equal(receipt.GetProperty("id").GetInt32(), replay.GetProperty("id").GetInt32());
        var cart = await ReadAsync(await test.Client.GetAsync("/api/cart"));
        var lines = cart.GetProperty("items").EnumerateArray()
            .ToDictionary(item => item.GetProperty("productId").GetInt32(), item => item.GetProperty("qty").GetInt32());
        Assert.Equal(1, lines[ordered]);
        Assert.Equal(2, lines[later]);
    }

    [PostgresFact]
    public async Task DevelopmentSeedIsPricedAndDiscoverable()
    {
        await using var test = await StartMigratedAsync();
        await using var scope = test.App.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await Seed.EnsureSeedAsync(db);
        var search = await ReadAsync(await test.Client.PostAsJsonAsync("/api/products/search", new { productType = "pc" }));
        var items = search.GetProperty("items").EnumerateArray();
        Assert.Equal(2, items.Count());
        Assert.All(items, item =>
        {
            Assert.True(item.GetProperty("price").GetDecimal() > 0);
            Assert.Equal(JsonValueKind.Null, item.GetProperty("salePrice").ValueKind);
            Assert.Equal("/icons/hardora-placeholder.svg", item.GetProperty("mainImage").GetString());
            Assert.StartsWith("HARDORA Demo ", item.GetProperty("title").GetString());
        });
        var existing = await db.Products.OrderBy(product => product.Id).FirstAsync();
        existing.Title = "Existing private catalog item";
        existing.MainImage = "/uploads/existing-private-image.png";
        await db.SaveChangesAsync();
        await Seed.EnsureSeedAsync(db);
        var preserved = await db.Products.AsNoTracking().SingleAsync(product => product.Id == existing.Id);
        Assert.Equal("Existing private catalog item", preserved.Title);
        Assert.Equal("/uploads/existing-private-image.png", preserved.MainImage);
        Assert.Equal(2, await db.Products.CountAsync());
    }

    [PostgresFact]
    public async Task ProductPricingKeepsNullableSaleSemanticsAcrossCommerceAndRejectsInvalidMoney()
    {
        await using var test = await StartMigratedAsync();
        var admin = (await test.LoginAsync()).GetProperty("token").GetString();
        var scenarios = new (bool IncludeSale, decimal? Sale, decimal Expected)[]
        {
            (false, null, 100m), (true, null, 100m), (true, 70m, 70m), (true, 0m, 0m), (true, 120m, 120m)
        };
        var lastId = 0;
        foreach (var scenario in scenarios)
        {
            test.UseToken(admin);
            var payload = new Dictionary<string, object?>
            {
                ["title"] = $"Pricing fixture {scenario.IncludeSale} {scenario.Sale}",
                ["price"] = 100m,
                ["stock"] = "10",
                ["productType"] = "pc"
            };
            if (scenario.IncludeSale)
                payload["salePrice"] = scenario.Sale;
            var id = await CreateProductAsync(test, payload);
            lastId = id;
            test.UseToken(null);

            var detail = await ReadAsync(await test.Client.GetAsync($"/api/products/{id}"));
            Assert.Equal(100m, detail.GetProperty("price").GetDecimal());
            Assert.Equal(scenario.Expected, detail.GetProperty("currentPrice").GetDecimal());
            var search = await ReadAsync(await test.Client.PostAsJsonAsync("/api/products/search",
                new { productType = "pc", includeFacets = false }));
            var card = search.GetProperty("items").EnumerateArray().Single(item => item.GetProperty("id").GetInt32() == id);
            Assert.Equal(100m, card.GetProperty("price").GetDecimal());
            if (scenario.Sale is { } sale)
                Assert.Equal(sale, card.GetProperty("salePrice").GetDecimal());
            else
                Assert.Equal(JsonValueKind.Null, card.GetProperty("salePrice").ValueKind);

            await test.Client.DeleteAsync("/api/cart");
            var cart = await ReadAsync(await test.Client.PostAsJsonAsync("/api/cart/add", new { productId = id, qty = 2 }));
            Assert.Equal(scenario.Expected, cart.GetProperty("items")[0].GetProperty("price").GetDecimal());
            var items = new[] { new { productId = id, qty = 2 } };
            var quote = await ReadAsync(await test.Client.PostAsJsonAsync("/api/orders/quote", new { items }));
            Assert.Equal(2 * scenario.Expected, quote.GetProperty("total").GetDecimal());
            var receipt = await ReadAsync(await SubmitAsync(test, new
            {
                customer = new { name = "Pricing Buyer", phone = "0000000000" },
                delivery = new { },
                fulfillment = new { deliveryMode = "pickup", paymentMethod = "cod" },
                items,
                total = 2 * scenario.Expected
            }, Guid.NewGuid()));
            Assert.Equal(2 * scenario.Expected, receipt.GetProperty("total").GetDecimal());
            Assert.Equal(2, receipt.EnumerateObject().Count());
            test.UseToken(admin);
            var order = await ReadAsync(await test.Client.GetAsync($"/api/orders/{receipt.GetProperty("id").GetInt32()}"));
            Assert.Equal(scenario.Expected, order.GetProperty("items")[0].GetProperty("price").GetDecimal());
        }

        var cleared = await ReadAsync(await test.Client.PutAsJsonAsync($"/api/products/{lastId}", new { salePrice = (decimal?)null }));
        Assert.Equal(JsonValueKind.Null, cleared.GetProperty("salePrice").ValueKind);
        Assert.Equal(100m, cleared.GetProperty("currentPrice").GetDecimal());
        foreach (var field in new[] { "price", "salePrice" })
        {
            foreach (var invalid in new[] { "-1", "100000001", "1e100", "\"NaN\"", "\"bad\"", "true" })
            {
                using var update = new StringContent($"{{\"{field}\":{invalid}}}", Encoding.UTF8, "application/json");
                Assert.Equal(HttpStatusCode.BadRequest,
                    (await test.Client.PutAsync($"/api/products/{lastId}", update)).StatusCode);
                using var create = new StringContent($"{{\"title\":\"Invalid price\",\"{field}\":{invalid}}}", Encoding.UTF8, "application/json");
                Assert.Equal(HttpStatusCode.BadRequest, (await test.Client.PostAsync("/api/products", create)).StatusCode);
            }
        }
        var unchanged = await ReadAsync(await test.Client.GetAsync($"/api/products/{lastId}"));
        Assert.Equal(100m, unchanged.GetProperty("currentPrice").GetDecimal());
        Assert.Equal(JsonValueKind.Null, unchanged.GetProperty("salePrice").ValueKind);
        var remaining = await ReadAsync(await test.Client.GetAsync("/api/products?paged=true"));
        Assert.Equal(scenarios.Length, remaining.GetProperty("total").GetInt32());
    }

    private static async Task<HttpStatusCode> UploadWorkbookAsync(TestHost test, params (string Sku, string Price)[] rows)
    {
        using var workbook = new ClosedXML.Excel.XLWorkbook();
        var sheet = workbook.Worksheets.Add("Products");
        sheet.Cell(1, 1).Value = "Id";
        for (var i = 0; i < rows.Length; i++)
        {
            sheet.Cell(i + 2, 2).Value = rows[i].Sku;
            sheet.Cell(i + 2, 3).Value = "Fixture product";
            sheet.Cell(i + 2, 4).Value = rows[i].Price;
        }
        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        using var multipart = new MultipartFormDataContent();
        multipart.Add(new ByteArrayContent(stream.ToArray()), "file", "products.xlsx");
        using var result = await test.Client.PostAsync("/api/products/import-excel", multipart);
        return result.StatusCode;
    }

    private static object Checkout(int productId, decimal? total = null, string promo = "COMPZONA7") => new
    {
        customer = new { name = "Fixture Buyer", phone = "0000000000" },
        delivery = new { service = "Самовивіз" },
        items = new[] { new { productId, qty = 1 } },
        total,
        promoCode = promo
    };

    private static async Task<HttpResponseMessage> SubmitAsync(TestHost test, object body, Guid key)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, "/api/orders") { Content = JsonContent.Create(body) };
        request.Headers.Add("X-Idempotency-Key", key.ToString());
        return await test.Client.SendAsync(request);
    }

    private static async Task<int> CreateProductAsync(TestHost test, object data) =>
        (await ReadAsync(await test.Client.PostAsJsonAsync("/api/products", data))).GetProperty("id").GetInt32();

    private static async Task<TestHost> StartMigratedAsync(params string[] settings)
    {
        var test = await TestHost.StartAsync(await CreateDatabaseAsync(), settings: settings);
        try
        {
            await using var scope = test.App.Services.CreateAsyncScope();
            await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.MigrateAsync();
            return test;
        }
        catch
        {
            await test.DisposeAsync();
            throw;
        }
    }

    private static async Task<string> CreateDatabaseAsync()
    {
        AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
        var setup = new NpgsqlConnectionStringBuilder(Environment.GetEnvironmentVariable(PostgresFactAttribute.Setting));
        if (!IPAddress.TryParse(setup.Host, out var address) || !IPAddress.IsLoopback(address) || setup.Database != "compzona_test")
            throw new InvalidOperationException("Use a disposable loopback PostgreSQL cluster with database compzona_test.");

        var database = $"compzona_it_{Guid.NewGuid():N}";
        await using var connection = new NpgsqlConnection(setup.ConnectionString);
        await connection.OpenAsync();
        await using var create = new NpgsqlCommand($"CREATE DATABASE {database}", connection);
        await create.ExecuteNonQueryAsync();
        setup.Database = database;
        return setup.ConnectionString;
    }

    private static async Task<JsonElement> ReadAsync(HttpResponseMessage response)
    {
        using (response)
        {
            var content = await response.Content.ReadAsStringAsync();
            Assert.True(response.IsSuccessStatusCode, $"{response.RequestMessage?.RequestUri}: {(int)response.StatusCode} {content}");
            using var json = JsonDocument.Parse(content);
            return json.RootElement.Clone();
        }
    }

    private sealed class TestHost(WebApplication app, HttpClient client, string root, string key, string password) : IAsyncDisposable
    {
        public WebApplication App { get; } = app;
        public HttpClient Client { get; } = client;
        private string? lastToken;
        public string FixturePassword => password;

        public static async Task<TestHost> StartAsync(string? connection = null, FailingOnceTelegram? telegram = null,
            Action<IServiceCollection>? configure = null, params string[] settings)
        {
            var initialize = connection is null;
            connection ??= await CreateDatabaseAsync();
            var key = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
            var password = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
            var hash = new PasswordHasher<string>(Microsoft.Extensions.Options.Options.Create(new PasswordHasherOptions { IterationCount = 210_000 }))
                .HashPassword("fixture-admin", password);
            var root = Path.Combine(Path.GetTempPath(), $"compzona-api-tests-{Guid.NewGuid():N}");
            Directory.CreateDirectory(Path.Combine(root, "wwwroot"));

            var app = ApiApplication.Build([
                "--applicationName=CompZona.Api", "--environment=Production", $"--contentRoot={root}", "--urls=http://127.0.0.1:0",
                $"--ConnectionStrings:DefaultConnection={connection ?? "Host=127.0.0.1;Port=1;Database=unused"}",
                $"--Jwt:Key={key}", "--Jwt:Issuer=Test.Api", "--Jwt:Audience=Test.Admin",
                "--AdminAuth:Username=fixture-admin", $"--AdminAuth:PasswordHash={hash}", "--TelegramChat:Enabled=false",
                $"--Telegram:BotToken={(telegram is null ? "" : "synthetic-fixture")}",
                $"--Telegram:ChatId={(telegram is null ? "" : "synthetic-fixture")}", "--Logging:LogLevel:Default=Warning",
                "--Logging:LogLevel:Microsoft.EntityFrameworkCore.Database.Command=Critical",
                "--Logging:LogLevel:Microsoft.EntityFrameworkCore.Update=Critical",
                ..settings
            ], services =>
            {
                if (telegram is not null) services.AddSingleton<ITelegramService>(telegram);
                configure?.Invoke(services);
            });
            if (telegram is not null || initialize)
            {
                await using var scope = app.Services.CreateAsyncScope();
                await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.MigrateAsync();
            }
            if (initialize)
            {
                await using var scope = app.Services.CreateAsyncScope();
                await scope.ServiceProvider.GetRequiredService<AdminProvisioning>().ExecuteAsync("bootstrap", "fixture-admin", password);
            }
            await app.StartAsync();
            return new TestHost(app, new HttpClient { BaseAddress = new Uri(app.Urls.Single()) }, root, key, password);
        }

        public async Task<JsonElement> LoginAsync()
        {
            await using var scope = App.Services.CreateAsyncScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            if (!await db.Users.AnyAsync())
                await scope.ServiceProvider.GetRequiredService<AdminProvisioning>().ExecuteAsync("bootstrap", "fixture-admin", password);
            var login = await ReadAsync(await Client.PostAsJsonAsync("/api/admin/auth/login", new { username = "fixture-admin", password }));
            lastToken = login.GetProperty("token").GetString();
            return login;
        }

        public void UseToken(string? token) => Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        public string CreateToken(string role = "Admin", string issuer = "Test.Api", string audience = "Test.Admin",
            string algorithm = SecurityAlgorithms.HmacSha256, bool expired = false)
        {
            var now = DateTime.UtcNow;
            var credentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)), algorithm);
            return new JwtSecurityTokenHandler().WriteToken(new JwtSecurityToken(issuer, audience,
                new JwtSecurityTokenHandler().ReadJwtToken(lastToken!).Claims.Where(c => c.Type is "sub" or "sid" or "stamp")
                    .Append(new Claim(ClaimTypes.Role, role)), now.AddHours(-1), expired ? now.AddMinutes(-2) : now.AddHours(1), credentials));
        }

        public string CreateTokenWithoutSession()
        {
            var signing = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)), SecurityAlgorithms.HmacSha256);
            return new JwtSecurityTokenHandler().WriteToken(new JwtSecurityToken("Test.Api", "Test.Admin",
                [new Claim(ClaimTypes.Role, "Admin")], DateTime.UtcNow.AddMinutes(-1), DateTime.UtcNow.AddMinutes(10), signing));
        }

        public async ValueTask DisposeAsync()
        {
            var connectionString = App.Configuration["ConnectionStrings:DefaultConnection"];
            Client.Dispose();
            await App.StopAsync();
            await App.DisposeAsync();
            using var pool = new NpgsqlConnection(connectionString);
            NpgsqlConnection.ClearPool(pool);
            Directory.Delete(root, recursive: true);
        }
    }
}

public sealed class PostgresFactAttribute : FactAttribute
{
    public const string Setting = "COMPZONA_TEST_POSTGRES";

    public PostgresFactAttribute()
    {
        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(Setting)))
            Skip = $"Set {Setting} to run against a disposable local PostgreSQL cluster.";
    }
}
