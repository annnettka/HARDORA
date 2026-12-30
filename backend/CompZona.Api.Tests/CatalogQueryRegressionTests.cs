using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace CompZona.Api.Tests;

public sealed partial class ApiContractTests
{
    [PostgresFact]
    public async Task CatalogPreviouslyUnboundSpecificationFiltersAndCsvFacetCountsMatchStoredFields()
    {
        await using var test = await StartMigratedAsync();
        test.UseToken((await test.LoginAsync()).GetProperty("token").GetString());
        await CreateProductAsync(test, new { title = "Monitor", price = 10, productType = "peripheral", peripheralKind = "Монітори", monitor = new { resolution = "3840x2160" } });
        await CreateProductAsync(test, new { title = "Webcam", price = 10, productType = "peripheral", peripheralKind = "Веб-камери", webcam = new { resolution = "1920x1080" } });
        await CreateProductAsync(test, new { title = "Keyboard", price = 10, productType = "peripheral", peripheralKind = "Клавіатури", keyboard = new { formFactor = "Full" } });
        await CreateProductAsync(test, new { title = "Headset", price = 10, productType = "peripheral", peripheralKind = "Гарнітури", headset = new { purpose = "Gaming, Music" } });
        await CreateProductAsync(test, new { title = "HDD fast", price = 10, productType = "part", partKind = "hdd", hddPart = new { rpm = "7200", cache = "64MB" } });
        await CreateProductAsync(test, new { title = "HDD slow", price = 10, productType = "part", partKind = "hdd", hddPart = new { rpm = "5400", cache = "128MB" } });
        foreach (var (type, key, value, title) in new[]
        {
            ("peripheral", "resolution", "3840x2160", "Monitor"), ("peripheral", "resolution", "1920x1080", "Webcam"),
            ("peripheral", "formFactor", "Full", "Keyboard"), ("part", "rpm", "7200", "HDD fast"), ("part", "cache", "128MB", "HDD slow")
        })
        {
            var result = await ReadAsync(await test.Client.PostAsJsonAsync("/api/products/search", new
            { productType = type, filters = new Dictionary<string, string[]> { [key] = [value] } }));
            Assert.Equal(title, Assert.Single(result.GetProperty("items").EnumerateArray()).GetProperty("title").GetString());
            var facet = Assert.Single(result.GetProperty("facets").GetProperty(key).EnumerateArray());
            Assert.Equal(value, facet.GetProperty("value").GetString());
            Assert.Equal(1, facet.GetProperty("count").GetInt32());
        }
        var csv = await ReadAsync(await test.Client.PostAsJsonAsync("/api/products/search", new
        { productType = "peripheral", filters = new { purpose = new[] { "gaming", "Music" } } }));
        Assert.Equal("Headset", Assert.Single(csv.GetProperty("items").EnumerateArray()).GetProperty("title").GetString());
        Assert.Equal(new[] { "Gaming", "Music" }, csv.GetProperty("facets").GetProperty("purpose").EnumerateArray().Select(item => item.GetProperty("value").GetString()));
    }

    [PostgresFact]
    public async Task CatalogGpuPartSearchKeepsRealSpecificationsAndOfficialPcCategoriesAreRecognized()
    {
        await using var test = await StartMigratedAsync();
        test.UseToken((await test.LoginAsync()).GetProperty("token").GetString());
        var id = await CreateProductAsync(test, new
        {
            title = "GPU part",
            price = 100,
            productType = "part",
            partKind = "gpu",
            gpuModel = "RTX fixture",
            gpuMemory = "16GB",
            gpu = new { brand = "Gigabyte", vram = "16GB", memoryType = "GDDR6X", busWidth = "256" }
        });
        var parts = await ReadAsync(await test.Client.PostAsJsonAsync("/api/products/search", new { productType = "part", partKind = "gpu" }));
        var card = Assert.Single(parts.GetProperty("items").EnumerateArray());
        Assert.Equal(id, card.GetProperty("id").GetInt32());
        Assert.Equal("Gigabyte", card.GetProperty("gpu").GetProperty("brand").GetString());
        Assert.Equal("16GB", card.GetProperty("gpu").GetProperty("vram").GetString());
        Assert.Equal("GDDR6X", card.GetProperty("gpu").GetProperty("memoryType").GetString());
        Assert.Equal("RTX fixture", card.GetProperty("gpu").GetProperty("model").GetString());
        await CreateProductAsync(test, new { title = "Nettop", price = 100, productType = "pc", categories = new[] { "Неттопи" } });
        await CreateProductAsync(test, new { title = "Office", price = 100, productType = "pc", categories = new[] { "Офісні ПК" } });
        var filtered = await ReadAsync(await test.Client.PostAsJsonAsync("/api/products/search", new { productType = "pc", category = "Неттопи" }));
        Assert.Equal("Nettop", Assert.Single(filtered.GetProperty("items").EnumerateArray()).GetProperty("title").GetString());
    }

    [PostgresFact]
    public async Task CatalogInvalidRangesAndUnstorableTextFailPredictablyWithoutCreatingRows()
    {
        await using var test = await StartMigratedAsync();
        test.UseToken((await test.LoginAsync()).GetProperty("token").GetString());
        foreach (var body in new object[] { new { title = "bad\0title", price = 1 }, new { title = "bad SKU", price = 1, sku = "bad\0sku" },
            new { title = "bad spec", price = 1, cpu = new { socket = "bad\0socket" } } })
            Assert.Equal(HttpStatusCode.BadRequest, (await test.Client.PostAsJsonAsync("/api/products", body)).StatusCode);
        foreach (var (from, to) in new[] { (-1, 100), (100, 10), (0, 100000001) })
        {
            Assert.Equal(HttpStatusCode.BadRequest, (await test.Client.PostAsJsonAsync("/api/products/search", new { price = new { from, to } })).StatusCode);
            Assert.Equal(HttpStatusCode.BadRequest, (await test.Client.PostAsJsonAsync("/api/systems/search", new { priceFrom = from, priceTo = to })).StatusCode);
            Assert.Equal(HttpStatusCode.BadRequest, (await test.Client.PostAsJsonAsync("/api/peripherals/search", new { priceFrom = from, priceTo = to })).StatusCode);
        }
        Assert.Empty((await ReadAsync(await test.Client.GetAsync("/api/products"))).EnumerateArray());
    }

    [PostgresFact]
    public async Task CatalogModernNestedMerchandisingUsesTheActiveSubtypeAndExplicitClearing()
    {
        await using var test = await StartMigratedAsync();
        test.UseToken((await test.LoginAsync()).GetProperty("token").GetString());
        var original = await ReadAsync(await test.Client.PostAsJsonAsync("/api/products", new
        {
            title = "Monitor flags",
            price = 100,
            productType = "peripheral",
            peripheralKind = "Монітори",
            monitor = new { promo = new[] { "Original" }, installments = new[] { "Payments" } }
        }));
        var id = original.GetProperty("id").GetInt32();
        var changed = await ReadAsync(await CatalogPatchAsync(test, id, new
        {
            rowVersion = original.GetProperty("rowVersion").GetString(),
            monitor = new { promo = new[] { "Active" } },
            mouse = new { promo = new[] { "Inactive" } }
        }));
        Assert.Equal("Active", changed.GetProperty("promo").GetString());
        Assert.Equal("Payments", changed.GetProperty("installments").GetString());
        var cleared = await ReadAsync(await CatalogPatchAsync(test, id, new
        {
            rowVersion = changed.GetProperty("rowVersion").GetString(),
            monitor = new { promo = Array.Empty<string>(), installments = (string[]?)null }
        }));
        Assert.Equal("", cleared.GetProperty("promo").GetString());
        Assert.Equal("", cleared.GetProperty("installments").GetString());
        var explicitTop = await ReadAsync(await CatalogPatchAsync(test, id, new
        {
            rowVersion = cleared.GetProperty("rowVersion").GetString(),
            promo = "Top",
            monitor = new { promo = new[] { "Nested" } }
        }));
        Assert.Equal("Top", explicitTop.GetProperty("promo").GetString());
    }
}
