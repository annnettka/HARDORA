using System.Net;
using System.Net.Http.Json;
using CompZona.Api.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace CompZona.Api.Tests;

public sealed partial class ApiContractTests
{
    [PostgresFact]
    public async Task CatalogGrandfatheredDuplicateSkuCanBeEditedWithoutClaimingANewIdentity()
    {
        await using var test = await TestHost.StartAsync(await CreateDatabaseAsync());
        await using var scope = test.App.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var migrator = db.GetService<IMigrator>();
        await migrator.MigrateAsync("20261104092000_DurableNotifications");
        await db.Database.ExecuteSqlRawAsync("""
            INSERT INTO "Products" ("Id", "Title", "Price", "Stock", "Sku", "Categories", "Brands", "Tags", "Images", "MainImage", "CreatedAt", "ProductType")
            VALUES (9001, 'Old A', 10, 'In stock', ' DUP ', ARRAY[]::text[], ARRAY[]::text[], ARRAY['keep'], ARRAY[]::text[], '', now(), 'pc'),
                   (9002, 'Old B', 10, 'In stock', 'DUP', ARRAY[]::text[], ARRAY[]::text[], ARRAY[]::text[], ARRAY[]::text[], '', now(), 'pc'),
                   (9003, 'Unicode SKU', 10, 'In stock', E'\u00a0VIP\u00a0', ARRAY[]::text[], ARRAY[]::text[], ARRAY[]::text[], ARRAY[]::text[], '', now(), 'pc'),
                   (9004, 'ASCII SKU', 10, 'In stock', 'VIP', ARRAY[]::text[], ARRAY[]::text[], ARRAY[]::text[], ARRAY[]::text[], '', now(), 'pc');
            """);
        await migrator.MigrateAsync();
        test.UseToken((await test.LoginAsync()).GetProperty("token").GetString());
        var edited = await ReadAsync(await test.Client.PutAsJsonAsync("/api/products/9001", new { title = "Edited", sku = " DUP " }));
        Assert.Equal(" DUP ", edited.GetProperty("sku").GetString());
        Assert.Equal("keep", Assert.Single(edited.GetProperty("tags").EnumerateArray()).GetString());
        await ReadAsync(await test.Client.PutAsJsonAsync("/api/products/9002", new { title = "Edited too" }));
        Assert.Equal(HttpStatusCode.Conflict, (await test.Client.PostAsJsonAsync("/api/products", new { title = "New duplicate", price = 10, sku = "DUP" })).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await test.Client.PutAsJsonAsync("/api/products/9003", new { sku = "\u00a0VIP\u00a0" })).StatusCode);
        Assert.Equal("\u00a0VIP\u00a0", await db.Products.Where(product => product.Id == 9003).Select(product => product.Sku).SingleAsync());
        await db.Products.Where(product => product.Id == 9002).ExecuteUpdateAsync(update => update.SetProperty(product => product.Sku, "   "));
        var cleared = await ReadAsync(await test.Client.PutAsJsonAsync("/api/products/9002", new { sku = (string?)null }));
        Assert.Equal(System.Text.Json.JsonValueKind.Null, cleared.GetProperty("sku").ValueKind);
        Assert.Equal(4, await db.Products.CountAsync());
    }
}
