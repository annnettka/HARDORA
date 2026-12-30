using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using CompZona.Api.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace CompZona.Api.Tests;

public sealed partial class ApiContractTests
{
    [PostgresFact]
    public async Task CatalogModernMergePreservesOmittedFieldsClearsExplicitValuesAndRequiresCurrentVersions()
    {
        await using var test = await StartMigratedAsync();
        test.UseToken((await test.LoginAsync()).GetProperty("token").GetString());
        var created = await ReadAsync(await test.Client.PostAsJsonAsync("/api/products", new
        {
            title = "Merge contract",
            price = 100,
            salePrice = 0,
            sku = "merge",
            productType = "part",
            partKind = "cpu",
            ram = "32GB",
            stock = "РІ РЅР°СЏРІРЅРѕСЃС‚С–",
            tags = new[] { "keep" },
            images = new[] { "/images/keep.png" },
            cpu = new { brand = "AMD", family = "Ryzen", socket = "AM5" }
        }));
        var id = created.GetProperty("id").GetInt32();
        var originalVersion = created.GetProperty("rowVersion").GetString();
        Assert.Equal(HttpStatusCode.PreconditionRequired, (await CatalogPatchAsync(test, id, new { title = "missing version" })).StatusCode);
        var changed = await ReadAsync(await CatalogPatchAsync(test, id, new
        { rowVersion = originalVersion, cpu = new { family = "Changed" }, salePrice = (decimal?)null, sku = (string?)null, ram = (string?)null, images = (string[]?)null }));
        Assert.Equal("AMD", changed.GetProperty("cpu").GetProperty("brand").GetString());
        Assert.Equal("AM5", changed.GetProperty("cpu").GetProperty("socket").GetString());
        Assert.Equal("Changed", changed.GetProperty("cpu").GetProperty("family").GetString());
        Assert.Equal("", changed.GetProperty("ram").GetString());
        Assert.Equal("РІ РЅР°СЏРІРЅРѕСЃС‚С–", changed.GetProperty("stock").GetString());
        Assert.Equal("keep", Assert.Single(changed.GetProperty("tags").EnumerateArray()).GetString());
        Assert.Empty(changed.GetProperty("images").EnumerateArray());
        Assert.Equal(JsonValueKind.Null, changed.GetProperty("salePrice").ValueKind);
        Assert.Equal(JsonValueKind.Null, changed.GetProperty("sku").ValueKind);
        Assert.Equal(HttpStatusCode.Conflict, (await CatalogPatchAsync(test, id, new { rowVersion = originalVersion })).StatusCode); // Stale no-op is rejected too.
        var version = changed.GetProperty("rowVersion").GetString();
        Assert.Equal(HttpStatusCode.BadRequest, (await CatalogPatchAsync(test, id, new { rowVersion = version, price = (decimal?)null })).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await CatalogPatchAsync(test, id, new { rowVersion = version, price = -1 })).StatusCode);
        var cleared = await ReadAsync(await CatalogPatchAsync(test, id, new { rowVersion = version, cpu = (object?)null }));
        Assert.Equal("", cleared.GetProperty("cpu").GetProperty("socket").GetString());
        Assert.Equal("", cleared.GetProperty("cpu").GetProperty("brand").GetString());
        var duplicate = new HttpRequestMessage(HttpMethod.Patch, $"/api/products/{id}")
        { Content = new StringContent("{\"cpu\":{\"socket\":\"A\"},\"Cpu\":{\"family\":\"B\"}}", System.Text.Encoding.UTF8, "application/json") };
        Assert.Equal(HttpStatusCode.BadRequest, (await test.Client.SendAsync(duplicate)).StatusCode);
        test.UseToken(null);
        Assert.Equal(HttpStatusCode.Unauthorized, (await CatalogPatchAsync(test, id, new { rowVersion = version })).StatusCode);
    }

    [PostgresFact]
    public async Task CatalogEveryMajorSubtypeRoundTripsThroughSerializedHttpAndItsActualDatabaseColumns()
    {
        await using var test = await StartMigratedAsync();
        test.UseToken((await test.LoginAsync()).GetProperty("token").GetString());
        await using var scope = test.App.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        foreach (var spec in CatalogSpecCases)
        {
            var fields = spec.Columns.ToDictionary(pair => pair.Key, pair => $"{spec.Key}-{pair.Key}");
            var body = new Dictionary<string, object?>
            {
                ["title"] = $"Subtype {spec.Key}",
                ["price"] = 100,
                ["productType"] = spec.Type,
                [spec.Type == "part" ? "partKind" : "peripheralKind"] = spec.Kind,
                [spec.Key] = fields,
                ["tags"] = new[] { "keep" },
                ["stock"] = "РІ РЅР°СЏРІРЅРѕСЃС‚С–"
            };
            var created = await ReadAsync(await test.Client.PostAsJsonAsync("/api/products", body));
            var id = created.GetProperty("id").GetInt32();
            foreach (var (name, column) in spec.Columns)
            {
                Assert.Equal(fields[name], created.GetProperty(spec.Key).GetProperty(name).GetString());
                var persisted = await db.Products.Where(product => product.Id == id)
                    .Select(product => EF.Property<string>(product, column)).SingleAsync();
                Assert.Equal(fields[name], persisted);
            }
            var first = spec.Columns.Keys.First(); var last = spec.Columns.Keys.Last();
            var edit = new Dictionary<string, object?>
            {
                ["rowVersion"] = created.GetProperty("rowVersion").GetString(),
                [spec.Key] = new Dictionary<string, object?> { [first] = null, [last] = "edited" }
            };
            var updated = await ReadAsync(await CatalogPatchAsync(test, id, edit));
            foreach (var name in spec.Columns.Keys)
                Assert.Equal(name == first ? "" : name == last ? "edited" : fields[name], updated.GetProperty(spec.Key).GetProperty(name).GetString());
            Assert.Equal("keep", Assert.Single(updated.GetProperty("tags").EnumerateArray()).GetString());
            Assert.Equal("РІ РЅР°СЏРІРЅРѕСЃС‚С–", updated.GetProperty("stock").GetString());
        }
    }

    [PostgresFact]
    public async Task CatalogServerValidationAndLegacyFilterBudgetsAreConsistent()
    {
        await using var test = await StartMigratedAsync();
        test.UseToken((await test.LoginAsync()).GetProperty("token").GetString());
        foreach (var body in new object[] {
            new { title = "Invalid", price = -1 }, new { title = "Invalid", salePrice = 100000001 },
            new { title = "Invalid", stock = "-1" }, new { title = "Invalid", stock = "2147483648" },
            new { title = "Invalid", productType = "unknown" }, new { title = new string('x', 401) }
        }) Assert.Equal(HttpStatusCode.BadRequest, (await test.Client.PostAsJsonAsync("/api/products", body)).StatusCode);
        var inferred = await ReadAsync(await test.Client.PostAsJsonAsync("/api/products", new { title = "Inferred", partKind = "cpu", price = 100, salePrice = 120 }));
        Assert.Equal("part", inferred.GetProperty("productType").GetString());
        Assert.Equal(120m, inferred.GetProperty("currentPrice").GetDecimal());
        var first = await ReadAsync(await test.Client.PostAsJsonAsync("/api/products", new { title = "SKU", sku = " case-sensitive ", price = 1 }));
        Assert.Equal(HttpStatusCode.Conflict, (await test.Client.PostAsJsonAsync("/api/products", new { title = "Duplicate", sku = "case-sensitive", price = 1 })).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await test.Client.PostAsJsonAsync("/api/products", new { title = "Different case", sku = "CASE-SENSITIVE", price = 1 })).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await test.Client.PostAsJsonAsync("/api/systems/search", new { purpose = Enumerable.Repeat("x", 17).ToArray() })).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await test.Client.PostAsJsonAsync("/api/peripherals/search", new { filters = new { brand = Enumerable.Repeat("x", 17).ToArray() } })).StatusCode);
    }

    private static Task<HttpResponseMessage> CatalogPatchAsync(TestHost test, int id, object body) => test.Client.SendAsync(
        new HttpRequestMessage(HttpMethod.Patch, $"/api/products/{id}") { Content = JsonContent.Create(body) });

    [PostgresFact]
    public async Task CatalogDeletionCanEnforceAModernClientVersionWithoutRemovingTheLegacyRoute()
    {
        await using var test = await StartMigratedAsync();
        test.UseToken((await test.LoginAsync()).GetProperty("token").GetString());
        var original = await ReadAsync(await test.Client.PostAsJsonAsync("/api/products", new { title = "Versioned delete", price = 100 }));
        var id = original.GetProperty("id").GetInt32();
        var edited = await ReadAsync(await CatalogPatchAsync(test, id, new { rowVersion = original.GetProperty("rowVersion").GetString(), title = "Changed" }));
        async Task<HttpResponseMessage> Delete(string version)
        {
            using var request = new HttpRequestMessage(HttpMethod.Delete, $"/api/products/{id}");
            request.Headers.TryAddWithoutValidation("If-Match", $"\"{version}\"");
            return await test.Client.SendAsync(request);
        }
        Assert.Equal(HttpStatusCode.Conflict, (await Delete(original.GetProperty("rowVersion").GetString()!)).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await Delete("not-base64!")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await test.Client.GetAsync($"/api/products/{id}")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await Delete(edited.GetProperty("rowVersion").GetString()!)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await test.Client.GetAsync($"/api/products/{id}")).StatusCode);
    }
    private sealed record CatalogSpecCase(string Key, string Type, string Kind, Dictionary<string, string> Columns);
    private static readonly CatalogSpecCase[] CatalogSpecCases =
    [
        new("cpu", "part", "cpu", new Dictionary<string, string> { ["brand"] = "CpuBrand", ["family"] = "CpuFamily", ["socket"] = "CpuSocket", ["cores"] = "CpuCores", ["threads"] = "CpuThreads", ["baseClock"] = "CpuBaseClock", ["integratedGraphics"] = "CpuIntegratedGraphics" }),
        new("motherboard", "part", "motherboard", new Dictionary<string, string> { ["brand"] = "MotherboardBrand", ["platform"] = "MotherboardPlatform", ["socket"] = "MotherboardSocket", ["formFactor"] = "MotherboardFormFactor", ["chipset"] = "MotherboardChipset", ["ramSlots"] = "MotherboardRamSlots", ["maxRam"] = "MotherboardMaxRam", ["vga"] = "MotherboardVga", ["dvi"] = "MotherboardDvi", ["hdmi"] = "MotherboardHdmi", ["displayPort"] = "MotherboardDisplayPort", ["lan"] = "MotherboardLan", ["wifi"] = "MotherboardWifi", ["bluetooth"] = "MotherboardBluetooth", ["sata"] = "MotherboardSata", ["m2"] = "MotherboardM2", ["raid"] = "MotherboardRaid" }),
        new("gpu", "part", "gpu", new Dictionary<string, string> { ["brand"] = "PartGpuBrand", ["vram"] = "PartGpuVram", ["memoryType"] = "PartGpuMemoryType", ["busWidth"] = "PartGpuBusWidth", ["vga"] = "PartGpuVga", ["dvi"] = "PartGpuDvi", ["displayPort"] = "PartGpuDisplayPort" }),
        new("cooler", "part", "cooler", new Dictionary<string, string> { ["brand"] = "CoolerBrand", ["coolingType"] = "CoolerType", ["heatPipes"] = "CoolerHeatPipes", ["fanDiameter"] = "CoolerFanDiameter", ["maxTdp"] = "CoolerMaxTdp", ["lighting"] = "CoolerLighting", ["height"] = "CoolerHeight" }),
        new("ramPart", "part", "ram", new Dictionary<string, string> { ["brand"] = "PartRamBrand", ["capacity"] = "PartRamCapacity", ["type"] = "PartRamType", ["frequency"] = "PartRamFrequency", ["color"] = "PartRamColor", ["lighting"] = "PartRamLighting" }),
        new("ssdPart", "part", "ssd", new Dictionary<string, string> { ["brand"] = "PartSsdBrand", ["writeSpeed"] = "PartSsdWriteSpeed", ["readSpeed"] = "PartSsdReadSpeed", ["capacity"] = "PartSsdCapacity", ["flashType"] = "PartSsdFlashType", ["formFactor"] = "PartSsdFormFactor" }),
        new("hddPart", "part", "hdd", new Dictionary<string, string> { ["brand"] = "PartHddBrand", ["capacity"] = "PartHddCapacity", ["formFactor"] = "PartHddFormFactor", ["rpm"] = "PartHddRpm", ["cache"] = "PartHddCache" }),
        new("psuPart", "part", "psu", new Dictionary<string, string> { ["brand"] = "PartPsuBrand", ["power"] = "PartPsuPower", ["fanDiameter"] = "PartPsuFanDiameter", ["formFactor"] = "PartPsuFormFactor", ["certificate"] = "PartPsuCertificate", ["modularCables"] = "PartPsuModularCables" }),
        new("casePart", "part", "case", new Dictionary<string, string> { ["brand"] = "CaseBrand", ["mbFormFactor"] = "CaseMbFormFactor", ["sidePanelMaterial"] = "CaseSidePanelMaterial", ["color"] = "CaseColor", ["psuPosition"] = "CasePsuPosition" }),
        new("fanPart", "part", "fan", new Dictionary<string, string> { ["brand"] = "PartFanBrand", ["lighting"] = "PartFanLighting", ["fanDiameter"] = "PartFanDiameter", ["maxRpm"] = "PartFanMaxRpm", ["powerConnector"] = "PartFanPowerConnector", ["bearingType"] = "PartFanBearingType" }),
        new("monitor", "peripheral", "РњРѕРЅС–С‚РѕСЂРё", new Dictionary<string, string> { ["brand"] = "PeripheralMonitorBrand", ["diagonal"] = "PeripheralMonitorDiagonal", ["resolution"] = "PeripheralMonitorResolution", ["panelType"] = "PeripheralMonitorPanelType", ["refreshRate"] = "PeripheralMonitorRefreshRate", ["curved"] = "PeripheralMonitorCurved", ["speakers"] = "PeripheralMonitorSpeakers", ["pivot"] = "PeripheralMonitorPivot", ["heightAdjust"] = "PeripheralMonitorHeightAdjust", ["vesaMount"] = "PeripheralMonitorVesaMount", ["color"] = "PeripheralMonitorColor", ["responseTime"] = "PeripheralMonitorResponseTime" }),
        new("mouse", "peripheral", "РњРёС€С–", new Dictionary<string, string> { ["brand"] = "PeripheralMouseBrand", ["connectionType"] = "PeripheralMouseConnectionType", ["color"] = "PeripheralMouseColor", ["sensorType"] = "PeripheralMouseSensorType" }),
        new("keyboard", "peripheral", "РљР»Р°РІС–Р°С‚СѓСЂРё", new Dictionary<string, string> { ["brand"] = "PeripheralKeyboardBrand", ["connectionType"] = "PeripheralKeyboardConnectionType", ["keyType"] = "PeripheralKeyboardKeyType", ["formFactor"] = "PeripheralKeyboardFormFactor", ["backlight"] = "PeripheralKeyboardBacklight", ["color"] = "PeripheralKeyboardColor" }),
        new("headset", "peripheral", "Р“Р°СЂРЅС–С‚СѓСЂРё", new Dictionary<string, string> { ["brand"] = "PeripheralHeadsetBrand", ["connectionType"] = "PeripheralHeadsetConnectionType", ["purpose"] = "PeripheralHeadsetPurpose", ["microphone"] = "PeripheralHeadsetMicrophone", ["color"] = "PeripheralHeadsetColor", ["wirelessType"] = "PeripheralHeadsetWirelessType", ["lighting"] = "PeripheralHeadsetLighting" }),
        new("speakers", "peripheral", "РђРєСѓСЃС‚РёРєР°", new Dictionary<string, string> { ["brand"] = "PeripheralSpeakersBrand", ["format"] = "PeripheralSpeakersFormat", ["power"] = "PeripheralSpeakersPower", ["remote"] = "PeripheralSpeakersRemote", ["color"] = "PeripheralSpeakersColor" }),
        new("webcam", "peripheral", "Р’РµР±-РєР°РјРµСЂРё", new Dictionary<string, string> { ["brand"] = "PeripheralWebcamBrand", ["mp"] = "PeripheralWebcamMp", ["resolution"] = "PeripheralWebcamResolution", ["microphone"] = "PeripheralWebcamMicrophone", ["fps"] = "PeripheralWebcamFps", ["color"] = "PeripheralWebcamColor" }),
        new("network", "peripheral", "РњРµСЂРµР¶РµРІРµ РѕР±Р»Р°РґРЅР°РЅРЅСЏ", new Dictionary<string, string> { ["brand"] = "PeripheralNetworkBrand", ["iface"] = "PeripheralNetworkIface", ["antennas"] = "PeripheralNetworkAntennas", ["wifi"] = "PeripheralNetworkWifi", ["bluetooth"] = "PeripheralNetworkBluetooth" }),
        new("cables", "peripheral", "РџРµСЂРµС…С–РґРЅРёРєРё С‚Р° РєР°Р±РµР»С–", new Dictionary<string, string> { ["brand"] = "PeripheralCablesBrand", ["port1"] = "PeripheralCablesPort1", ["port2"] = "PeripheralCablesPort2", ["version"] = "PeripheralCablesVersion", ["length"] = "PeripheralCablesLength", ["color"] = "PeripheralCablesColor" }),
        new("powerFilters", "peripheral", "Р¤С–Р»СЊС‚СЂРё Р¶РёРІР»РµРЅРЅСЏ", new Dictionary<string, string> { ["brand"] = "PeripheralPowerFiltersBrand", ["sockets"] = "PeripheralPowerFiltersSockets", ["cableLength"] = "PeripheralPowerFiltersCableLength", ["color"] = "PeripheralPowerFiltersColor" }),
        new("misc", "peripheral", "Р С–Р·РЅРµ", new Dictionary<string, string> { ["brand"] = "PeripheralMiscBrand", ["category"] = "PeripheralMiscCategory" }),
    ];
}
