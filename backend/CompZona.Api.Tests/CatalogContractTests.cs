using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;
using CompZona.Api.Data;
using CompZona.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace CompZona.Api.Tests;

public sealed partial class ApiContractTests
{
    [PostgresFact]
    public async Task CatalogSerializedContractsMatchThePreRefactoringSnapshot()
    {
        await using var test = await CatalogFixtureAsync();
        var responses = new JsonObject();
        async Task Capture(string name, HttpResponseMessage response)
        {
            var json = await ReadAsync(response);
            responses[name] = JsonNode.Parse(json.GetRawText());
        }
        await Capture("list-default", await test.Client.GetAsync("/api/products"));
        await Capture("list-paged", await test.Client.GetAsync("/api/products?paged=true&pageSize=2&page=999"));
        await Capture("search-default", await test.Client.PostAsJsonAsync("/api/products/search", new { }));
        await Capture("search-empty", await test.Client.PostAsJsonAsync("/api/products/search", new { productType = "missing" }));
        await Capture("detail-public", await test.Client.GetAsync("/api/products/1"));
        Assert.False(responses["detail-public"]!.AsObject().ContainsKey("rowVersion"));
        await Capture("similar", await test.Client.GetAsync("/api/products/similar/1"));
        await Capture("systems-default", await test.Client.PostAsJsonAsync("/api/systems/search", new { }));
        await Capture("peripherals-default", await test.Client.PostAsJsonAsync("/api/peripherals/search", new { category = "all" }));
        await Capture("peripherals-empty", await test.Client.PostAsJsonAsync("/api/peripherals/search", new { category = "missing", page = 999 }));
        await Capture("meta", await test.Client.GetAsync("/api/meta"));
        test.UseToken((await test.LoginAsync()).GetProperty("token").GetString());
        await Capture("detail-admin", await test.Client.GetAsync("/api/products/3"));
        Assert.False(string.IsNullOrEmpty(responses["detail-admin"]!["rowVersion"]!.GetValue<string>()));
        responses["detail-admin"]!["rowVersion"] = "<opaque version>";
        VerifyCatalogSnapshot("public-and-legacy.json", responses);
    }

    [PostgresFact]
    public async Task CatalogQueryContractsPreserveAliasesPagingSortTiesAndLegacyMatching()
    {
        await using var test = await CatalogFixtureAsync();
        foreach (var alias in new[] { "mobo", "motherboard", "Материнські плати" })
        {
            var result = await ReadAsync(await test.Client.PostAsJsonAsync("/api/products/search", new { productType = "part", category = alias }));
            Assert.Equal(4, Assert.Single(result.GetProperty("items").EnumerateArray()).GetProperty("id").GetInt32());
        }
        var primary = await ReadAsync(await test.Client.PostAsJsonAsync("/api/products/search", new
        { productType = "pc", filters = new { purpose = new[] { "Game" } } }));
        Assert.Equal(1, primary.GetProperty("total").GetInt32());
        var legacy = await ReadAsync(await test.Client.PostAsJsonAsync("/api/systems/search", new { purpose = new[] { "Game" } }));
        Assert.Empty(legacy.EnumerateArray());
        legacy = await ReadAsync(await test.Client.PostAsJsonAsync("/api/systems/search", new { purpose = new[] { "Game, Work" } }));
        Assert.Equal(1, Assert.Single(legacy.EnumerateArray()).GetProperty("id").GetInt32());
        var literal = await ReadAsync(await test.Client.GetAsync("/api/products?q=_%25"));
        Assert.Equal(1, Assert.Single(literal.EnumerateArray()).GetProperty("id").GetInt32());
        var systems = await ReadAsync(await test.Client.PostAsJsonAsync("/api/systems/search", new { }));
        Assert.Equal(new[] { 2, 1 }, systems.EnumerateArray().Select(item => item.GetProperty("id").GetInt32()));
        var priceSorted = await ReadAsync(await test.Client.PostAsJsonAsync("/api/products/search", new { productType = "peripheral", sort = "price_asc" }));
        Assert.Equal(new[] { 5, 6 }, priceSorted.GetProperty("items").EnumerateArray().Select(item => item.GetProperty("id").GetInt32()));
        var beyond = await ReadAsync(await test.Client.GetAsync("/api/products?page=999&pageSize=1"));
        Assert.Empty(beyond.EnumerateArray());
        var peripheral = await ReadAsync(await test.Client.PostAsJsonAsync("/api/peripherals/search", new { category = "all", page = 0, pageSize = 999 }));
        Assert.Equal(1, peripheral.GetProperty("page").GetInt32());
        Assert.Equal(2, peripheral.GetProperty("items").GetArrayLength());
        foreach (var path in new[] { "/api/products?page=0", "/api/products?pageSize=251", "/api/products/999", "/api/products/similar/999" })
            Assert.Equal(path.Contains("999") ? HttpStatusCode.NotFound : HttpStatusCode.BadRequest, (await test.Client.GetAsync(path)).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await test.Client.PostAsJsonAsync("/api/products/search", new { pageSize = 61 })).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await test.Client.GetAsync("/api/products/similar/1?limit=25")).StatusCode);
    }

    [PostgresFact]
    public async Task CatalogLegacyUpdateSemanticsRemainExplicitAndConcurrencyAndAuthorizationHold()
    {
        await using var test = await StartMigratedAsync();
        Assert.Equal(HttpStatusCode.Unauthorized, (await test.Client.PostAsJsonAsync("/api/products", new { title = "unauthorized" })).StatusCode);
        test.UseToken((await test.LoginAsync()).GetProperty("token").GetString());
        var created = await ReadAsync(await test.Client.PostAsJsonAsync("/api/products", new
        {
            title = "  Legacy contract  ",
            price = 100,
            salePrice = 0,
            sku = " unique ",
            stock = "в наявності",
            shortText = "ignored legacy alias",
            description = "  preserve description whitespace  ",
            productType = "part",
            partKind = "cpu",
            tags = new[] { "keep" },
            images = new[] { "/images/existing.png" },
            cpu = new { brand = "AMD", family = "Ryzen", socket = "AM5" }
        }));
        var id = created.GetProperty("id").GetInt32();
        Assert.Equal("Legacy contract", created.GetProperty("title").GetString());
        Assert.Equal("  preserve description whitespace  ", created.GetProperty("description").GetString());
        var oldVersion = created.GetProperty("rowVersion").GetString();
        var edited = await ReadAsync(await test.Client.PutAsJsonAsync($"/api/products/{id}", new
        { title = (string?)null, salePrice = (decimal?)null, sku = (string?)null, cpu = new { family = "Changed" }, rowVersion = oldVersion }));
        Assert.Equal("Legacy contract", edited.GetProperty("title").GetString());
        Assert.Equal(JsonValueKind.Null, edited.GetProperty("salePrice").ValueKind);
        Assert.Equal(JsonValueKind.Null, edited.GetProperty("sku").ValueKind);
        Assert.Equal("AMD", edited.GetProperty("cpu").GetProperty("brand").GetString());
        Assert.Equal("", edited.GetProperty("cpu").GetProperty("socket").GetString()); // Legacy supplied object replaces members.
        Assert.Equal("keep", Assert.Single(edited.GetProperty("tags").EnumerateArray()).GetString());
        Assert.Equal("/images/existing.png", Assert.Single(edited.GetProperty("images").EnumerateArray()).GetString());
        Assert.Equal(HttpStatusCode.Conflict, (await test.Client.PutAsJsonAsync($"/api/products/{id}", new { title = "stale", rowVersion = oldVersion })).StatusCode);
        var cleared = await ReadAsync(await test.Client.PutAsJsonAsync($"/api/products/{id}", new { tags = Array.Empty<string>() }));
        Assert.Empty(cleared.GetProperty("tags").EnumerateArray());
        test.UseToken(null);
        Assert.Equal(HttpStatusCode.Unauthorized, (await test.Client.PutAsJsonAsync($"/api/products/{id}", new { price = 1 })).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await test.Client.DeleteAsync($"/api/products/{id}")).StatusCode);
        test.UseToken((await test.LoginAsync()).GetProperty("token").GetString());
        Assert.Equal(HttpStatusCode.OK, (await test.Client.DeleteAsync($"/api/products/{id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await test.Client.GetAsync($"/api/products/{id}")).StatusCode);
    }

    private static async Task<TestHost> CatalogFixtureAsync()
    {
        var test = await StartMigratedAsync();
        await using var scope = test.App.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var date = new DateTime(2026, 1, 2, 12, 0, 0, DateTimeKind.Utc);
        db.Products.AddRange(
            new Product
            {
                Id = 1,
                Title = "Zero_%",
                Price = 100,
                SalePrice = 0,
                ProductType = "pc",
                Stock = "3",
                CreatedAt = date,
                Categories = ["Ігрові ПК"],
                Brands = ["AMD"],
                Tags = ["keep"],
                Purpose = "Game, Work",
                MainImage = "",
                Images = ["/images/one.png"],
                Sku = "ZERO"
            },
            new Product { Id = 2, Title = "Above", Price = 100, SalePrice = 120, ProductType = "pc", Stock = "In stock", CreatedAt = date, Categories = ["Офісні ПК"] },
            new Product
            {
                Id = 3,
                Title = "CPU",
                Price = 100,
                ProductType = "part",
                PartKind = "cpu",
                Stock = "2",
                CreatedAt = date,
                CpuBrand = "AMD",
                CpuFamily = "Ryzen",
                CpuSocket = "AM5",
                Categories = ["Процесори"]
            },
            new Product
            {
                Id = 4,
                Title = "Board",
                Price = 100,
                ProductType = "part",
                PartKind = "motherboard",
                CreatedAt = date,
                MotherboardBrand = "ASUS",
                MotherboardSocket = "AM5",
                Categories = ["Материнські плати"]
            },
            new Product
            {
                Id = 5,
                Title = "Monitor",
                Price = 100,
                ProductType = "peripheral",
                PeripheralKind = "Монітори",
                CreatedAt = date,
                Categories = ["Монітори"],
                Brands = ["ASUS"],
                PeripheralMonitorResolution = "1920x1080",
                Images = ["/images/monitor.png"],
                Short = null
            },
            new Product
            {
                Id = 6,
                Title = "Mouse",
                Price = 100,
                ProductType = "peripheral",
                PeripheralKind = "Миші",
                CreatedAt = date,
                Categories = ["Миші"],
                Brands = ["Logitech"],
                PeripheralMouseColor = "Black"
            });
        foreach (var entry in db.ChangeTracker.Entries<Product>())
        {
            var product = entry.Entity;
            // Historical migrations retain required PC text columns even on part/peripheral rows.
            product.Short ??= ""; product.Description ??= "";
            product.Purpose ??= ""; product.Promo ??= ""; product.Installments ??= "";
            product.Ready ??= ""; product.Resolution ??= ""; product.Color ??= "";
            product.CpuBrand ??= ""; product.CpuModel ??= ""; product.CoresThreads ??= "";
            product.GpuBrand ??= ""; product.GpuModel ??= "";
            product.RamType ??= ""; product.Ram ??= ""; product.Ssd ??= ""; product.Hdd ??= "";
        }
        await db.SaveChangesAsync();
        return test;
    }

    private static void VerifyCatalogSnapshot(string filename, JsonObject actual)
    {
        var recordingRoot = Environment.GetEnvironmentVariable("COMPZONA_CATALOG_SNAPSHOT_ROOT");
        var root = recordingRoot ?? Path.Combine(AppContext.BaseDirectory, "CatalogSnapshots");
        var path = Path.Combine(root, filename);
        if (!File.Exists(path) && recordingRoot is not null && Environment.GetEnvironmentVariable("COMPZONA_RECORD_CATALOG_CONTRACTS") == "1")
        {
            Directory.CreateDirectory(root);
            using var output = new FileStream(path, FileMode.CreateNew);
            JsonSerializer.Serialize(output, actual, new JsonSerializerOptions { WriteIndented = true });
        }
        Assert.True(File.Exists(path), $"Missing catalog characterization snapshot: {filename}");
        var expected = JsonNode.Parse(File.ReadAllText(path));
        var corrections = Path.Combine(root, "intentional-corrections.json");
        if (File.Exists(corrections) && JsonNode.Parse(File.ReadAllText(corrections))?[filename] is JsonObject changes)
        {
            // Frozen original fixture stays unchanged. These reviewed additive/bug-fix leaves are independently regression-tested.
            foreach (var (fieldPath, replacement) in changes)
            {
                var parts = fieldPath.Split('.');
                var target = expected!;
                foreach (var part in parts[..^1]) target = target[part]!;
                target[parts[^1]] = replacement?.DeepClone();
            }
        }
        Assert.True(JsonNode.DeepEquals(expected, actual), $"Serialized catalog contract changed: {filename}");
    }
}
