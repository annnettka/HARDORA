using CompZona.Api.DTO;
using CompZona.Api.Models;

namespace CompZona.Api.Features.Catalog;

// Explicit typed bindings are the single source for specification reads, writes and facet column aliases.
// No reflection/property-name mapper executes on product data.
internal static class ProductSpecifications
{
    private sealed record Binding<T>(string Key, string Column, Func<T, string?> Input,
        Func<Product, string?> Read, Action<Product, string?> Write, string[] Facets);
    private sealed record Specification(string Key, Func<Product, bool, object> Read,
        Action<Product, CatalogMutation> Apply, (string Key, string Column)[] Facets, string[] Columns);

    private static Binding<T> Field<T>(string key, string column, Func<T, string?> input, Func<Product, string?> read,
        Action<Product, string?> write, string[] facets) => new(key, column, input, read, write, facets);

    private static Specification Group<T>(string key, Func<AdminSaveDto, T?> select, Func<T, List<string>?>? promo, Func<T, List<string>?>? installments, Binding<T>[] fields) where T : class
    {
        object Read(Product product, bool detail)
        {
            var values = fields.ToDictionary(field => field.Key, field => (object?)field.Read(product));
            if (key == "cpu" && !detail) values["model"] = product.CpuModel;
            if (key == "gpu" && !detail)
            {
                if (CatalogTaxonomy.SpecificationKey(product.ProductType, product.PartKind, product.PeripheralKind) != "gpu")
                    return new { brand = product.GpuBrand, model = product.GpuModel, memory = product.GpuMemory };
                // Parts need their real GPU specification; retain the old summary keys as a compatible superset.
                values["model"] = product.GpuModel;
                values["memory"] = product.GpuMemory;
            }
            if (detail && promo is not null) values["promo"] = Labels(product.Promo);
            if (detail && installments is not null) values["installments"] = Labels(product.Installments);
            return values;
        }
        void Apply(Product product, CatalogMutation input)
        {
            var dto = select(input.Values);
            if (input.Merging ? !input.Has(key) : dto is null) return;
            foreach (var field in fields)
            {
                if (input.Merging && !input.Has(key, field.Key)) continue;
                var value = dto is null ? null : field.Input(dto);
                if (value?.Contains('\0') == true) throw new CatalogValidationException("Invalid catalog text.");
                var fallback = !input.Merging && key == "cpu" && field.Key == "brand" ? field.Read(product) ?? "" : "";
                field.Write(product, string.IsNullOrWhiteSpace(value) ? fallback : value.Trim());
            }
            ApplyLabels(product, input, key, promo is not null, installments is not null,
                dto is null ? null : promo?.Invoke(dto), dto is null ? null : installments?.Invoke(dto));
        }
        return new(key, Read, Apply, fields.SelectMany(field => field.Facets.Select(alias => (alias, field.Column))).ToArray(),
            fields.Select(field => field.Column).ToArray());
    }

    private static readonly Specification[] Specifications =
    [
        Group<CpuDto>("cpu", dto => dto.Cpu, promo: dto => dto.promo, installments: null, [
            Field<CpuDto>("brand", nameof(Product.CpuBrand), dto => dto.brand, product => product.CpuBrand, (product, value) => product.CpuBrand = value, ["cpuBrand", "brand"]),
            Field<CpuDto>("family", nameof(Product.CpuFamily), dto => dto.family, product => product.CpuFamily, (product, value) => product.CpuFamily = value, ["family"]),
            Field<CpuDto>("socket", nameof(Product.CpuSocket), dto => dto.socket, product => product.CpuSocket, (product, value) => product.CpuSocket = value, ["socket"]),
            Field<CpuDto>("cores", nameof(Product.CpuCores), dto => dto.cores, product => product.CpuCores, (product, value) => product.CpuCores = value, ["cores"]),
            Field<CpuDto>("threads", nameof(Product.CpuThreads), dto => dto.threads, product => product.CpuThreads, (product, value) => product.CpuThreads = value, ["threads"]),
            Field<CpuDto>("baseClock", nameof(Product.CpuBaseClock), dto => dto.baseClock, product => product.CpuBaseClock, (product, value) => product.CpuBaseClock = value, ["baseClock"]),
            Field<CpuDto>("integratedGraphics", nameof(Product.CpuIntegratedGraphics), dto => dto.integratedGraphics, product => product.CpuIntegratedGraphics, (product, value) => product.CpuIntegratedGraphics = value, ["integratedGraphics"]),
        ]),
        Group<MotherboardDto>("motherboard", dto => dto.Motherboard, promo: dto => dto.promo, installments: null, [
            Field<MotherboardDto>("brand", nameof(Product.MotherboardBrand), dto => dto.brand, product => product.MotherboardBrand, (product, value) => product.MotherboardBrand = value, ["brand"]),
            Field<MotherboardDto>("platform", nameof(Product.MotherboardPlatform), dto => dto.platform, product => product.MotherboardPlatform, (product, value) => product.MotherboardPlatform = value, ["platform"]),
            Field<MotherboardDto>("socket", nameof(Product.MotherboardSocket), dto => dto.socket, product => product.MotherboardSocket, (product, value) => product.MotherboardSocket = value, ["socket"]),
            Field<MotherboardDto>("formFactor", nameof(Product.MotherboardFormFactor), dto => dto.formFactor, product => product.MotherboardFormFactor, (product, value) => product.MotherboardFormFactor = value, ["formFactor"]),
            Field<MotherboardDto>("chipset", nameof(Product.MotherboardChipset), dto => dto.chipset, product => product.MotherboardChipset, (product, value) => product.MotherboardChipset = value, ["chipset"]),
            Field<MotherboardDto>("ramSlots", nameof(Product.MotherboardRamSlots), dto => dto.ramSlots, product => product.MotherboardRamSlots, (product, value) => product.MotherboardRamSlots = value, ["ramSlots"]),
            Field<MotherboardDto>("maxRam", nameof(Product.MotherboardMaxRam), dto => dto.maxRam, product => product.MotherboardMaxRam, (product, value) => product.MotherboardMaxRam = value, ["maxRam"]),
            Field<MotherboardDto>("vga", nameof(Product.MotherboardVga), dto => dto.vga, product => product.MotherboardVga, (product, value) => product.MotherboardVga = value, ["vga"]),
            Field<MotherboardDto>("dvi", nameof(Product.MotherboardDvi), dto => dto.dvi, product => product.MotherboardDvi, (product, value) => product.MotherboardDvi = value, ["dvi"]),
            Field<MotherboardDto>("hdmi", nameof(Product.MotherboardHdmi), dto => dto.hdmi, product => product.MotherboardHdmi, (product, value) => product.MotherboardHdmi = value, ["hdmi"]),
            Field<MotherboardDto>("displayPort", nameof(Product.MotherboardDisplayPort), dto => dto.displayPort, product => product.MotherboardDisplayPort, (product, value) => product.MotherboardDisplayPort = value, ["displayPort"]),
            Field<MotherboardDto>("lan", nameof(Product.MotherboardLan), dto => dto.lan, product => product.MotherboardLan, (product, value) => product.MotherboardLan = value, ["lan"]),
            Field<MotherboardDto>("wifi", nameof(Product.MotherboardWifi), dto => dto.wifi, product => product.MotherboardWifi, (product, value) => product.MotherboardWifi = value, ["wifi"]),
            Field<MotherboardDto>("bluetooth", nameof(Product.MotherboardBluetooth), dto => dto.bluetooth, product => product.MotherboardBluetooth, (product, value) => product.MotherboardBluetooth = value, ["bluetooth"]),
            Field<MotherboardDto>("sata", nameof(Product.MotherboardSata), dto => dto.sata, product => product.MotherboardSata, (product, value) => product.MotherboardSata = value, ["sata"]),
            Field<MotherboardDto>("m2", nameof(Product.MotherboardM2), dto => dto.m2, product => product.MotherboardM2, (product, value) => product.MotherboardM2 = value, ["m2"]),
            Field<MotherboardDto>("raid", nameof(Product.MotherboardRaid), dto => dto.raid, product => product.MotherboardRaid, (product, value) => product.MotherboardRaid = value, ["raid"]),
        ]),
        Group<GpuDto>("gpu", dto => dto.Gpu, promo: dto => dto.promo, installments: null, [
            Field<GpuDto>("brand", nameof(Product.PartGpuBrand), dto => dto.brand, product => product.PartGpuBrand, (product, value) => product.PartGpuBrand = value, ["brand"]),
            Field<GpuDto>("vram", nameof(Product.PartGpuVram), dto => dto.vram, product => product.PartGpuVram, (product, value) => product.PartGpuVram = value, ["vram"]),
            Field<GpuDto>("memoryType", nameof(Product.PartGpuMemoryType), dto => dto.memoryType, product => product.PartGpuMemoryType, (product, value) => product.PartGpuMemoryType = value, ["memoryType"]),
            Field<GpuDto>("busWidth", nameof(Product.PartGpuBusWidth), dto => dto.busWidth, product => product.PartGpuBusWidth, (product, value) => product.PartGpuBusWidth = value, ["busWidth"]),
            Field<GpuDto>("vga", nameof(Product.PartGpuVga), dto => dto.vga, product => product.PartGpuVga, (product, value) => product.PartGpuVga = value, ["vga"]),
            Field<GpuDto>("dvi", nameof(Product.PartGpuDvi), dto => dto.dvi, product => product.PartGpuDvi, (product, value) => product.PartGpuDvi = value, ["dvi"]),
            Field<GpuDto>("displayPort", nameof(Product.PartGpuDisplayPort), dto => dto.displayPort, product => product.PartGpuDisplayPort, (product, value) => product.PartGpuDisplayPort = value, ["displayPort"]),
        ]),
        Group<CoolerDto>("cooler", dto => dto.Cooler, promo: dto => dto.promo, installments: null, [
            Field<CoolerDto>("brand", nameof(Product.CoolerBrand), dto => dto.brand, product => product.CoolerBrand, (product, value) => product.CoolerBrand = value, ["brand"]),
            Field<CoolerDto>("coolingType", nameof(Product.CoolerType), dto => dto.coolingType, product => product.CoolerType, (product, value) => product.CoolerType = value, ["coolingType"]),
            Field<CoolerDto>("heatPipes", nameof(Product.CoolerHeatPipes), dto => dto.heatPipes, product => product.CoolerHeatPipes, (product, value) => product.CoolerHeatPipes = value, ["heatPipes"]),
            Field<CoolerDto>("fanDiameter", nameof(Product.CoolerFanDiameter), dto => dto.fanDiameter, product => product.CoolerFanDiameter, (product, value) => product.CoolerFanDiameter = value, ["fanDiameter"]),
            Field<CoolerDto>("maxTdp", nameof(Product.CoolerMaxTdp), dto => dto.maxTdp, product => product.CoolerMaxTdp, (product, value) => product.CoolerMaxTdp = value, ["maxTdp"]),
            Field<CoolerDto>("lighting", nameof(Product.CoolerLighting), dto => dto.lighting, product => product.CoolerLighting, (product, value) => product.CoolerLighting = value, ["lighting"]),
            Field<CoolerDto>("height", nameof(Product.CoolerHeight), dto => dto.height, product => product.CoolerHeight, (product, value) => product.CoolerHeight = value, ["height"]),
        ]),
        Group<RamPartDto>("ramPart", dto => dto.RamPart, promo: dto => dto.promo, installments: null, [
            Field<RamPartDto>("brand", nameof(Product.PartRamBrand), dto => dto.brand, product => product.PartRamBrand, (product, value) => product.PartRamBrand = value, ["brand"]),
            Field<RamPartDto>("capacity", nameof(Product.PartRamCapacity), dto => dto.capacity, product => product.PartRamCapacity, (product, value) => product.PartRamCapacity = value, ["size"]),
            Field<RamPartDto>("type", nameof(Product.PartRamType), dto => dto.type, product => product.PartRamType, (product, value) => product.PartRamType = value, ["memType"]),
            Field<RamPartDto>("frequency", nameof(Product.PartRamFrequency), dto => dto.frequency, product => product.PartRamFrequency, (product, value) => product.PartRamFrequency = value, ["freq"]),
            Field<RamPartDto>("color", nameof(Product.PartRamColor), dto => dto.color, product => product.PartRamColor, (product, value) => product.PartRamColor = value, ["color"]),
            Field<RamPartDto>("lighting", nameof(Product.PartRamLighting), dto => dto.lighting, product => product.PartRamLighting, (product, value) => product.PartRamLighting = value, ["lighting", "rgb"]),
        ]),
        Group<SsdPartDto>("ssdPart", dto => dto.SsdPart, promo: dto => dto.promo, installments: null, [
            Field<SsdPartDto>("brand", nameof(Product.PartSsdBrand), dto => dto.brand, product => product.PartSsdBrand, (product, value) => product.PartSsdBrand = value, ["brand"]),
            Field<SsdPartDto>("writeSpeed", nameof(Product.PartSsdWriteSpeed), dto => dto.writeSpeed, product => product.PartSsdWriteSpeed, (product, value) => product.PartSsdWriteSpeed = value, ["writeSpeed"]),
            Field<SsdPartDto>("readSpeed", nameof(Product.PartSsdReadSpeed), dto => dto.readSpeed, product => product.PartSsdReadSpeed, (product, value) => product.PartSsdReadSpeed = value, ["readSpeed"]),
            Field<SsdPartDto>("capacity", nameof(Product.PartSsdCapacity), dto => dto.capacity, product => product.PartSsdCapacity, (product, value) => product.PartSsdCapacity = value, ["capacity"]),
            Field<SsdPartDto>("flashType", nameof(Product.PartSsdFlashType), dto => dto.flashType, product => product.PartSsdFlashType, (product, value) => product.PartSsdFlashType = value, ["flashType"]),
            Field<SsdPartDto>("formFactor", nameof(Product.PartSsdFormFactor), dto => dto.formFactor, product => product.PartSsdFormFactor, (product, value) => product.PartSsdFormFactor = value, ["formFactor"]),
        ]),
        Group<HddPartDto>("hddPart", dto => dto.HddPart, promo: null, installments: null, [
            Field<HddPartDto>("brand", nameof(Product.PartHddBrand), dto => dto.brand, product => product.PartHddBrand, (product, value) => product.PartHddBrand = value, ["brand"]),
            Field<HddPartDto>("capacity", nameof(Product.PartHddCapacity), dto => dto.capacity, product => product.PartHddCapacity, (product, value) => product.PartHddCapacity = value, ["capacity"]),
            Field<HddPartDto>("formFactor", nameof(Product.PartHddFormFactor), dto => dto.formFactor, product => product.PartHddFormFactor, (product, value) => product.PartHddFormFactor = value, ["formFactor"]),
            Field<HddPartDto>("rpm", nameof(Product.PartHddRpm), dto => dto.rpm, product => product.PartHddRpm, (product, value) => product.PartHddRpm = value, ["rpm"]),
            Field<HddPartDto>("cache", nameof(Product.PartHddCache), dto => dto.cache, product => product.PartHddCache, (product, value) => product.PartHddCache = value, ["cache"]),
        ]),
        Group<PsuPartDto>("psuPart", dto => dto.PsuPart, promo: null, installments: null, [
            Field<PsuPartDto>("brand", nameof(Product.PartPsuBrand), dto => dto.brand, product => product.PartPsuBrand, (product, value) => product.PartPsuBrand = value, ["brand"]),
            Field<PsuPartDto>("power", nameof(Product.PartPsuPower), dto => dto.power, product => product.PartPsuPower, (product, value) => product.PartPsuPower = value, ["power"]),
            Field<PsuPartDto>("fanDiameter", nameof(Product.PartPsuFanDiameter), dto => dto.fanDiameter, product => product.PartPsuFanDiameter, (product, value) => product.PartPsuFanDiameter = value, ["fanDiameter"]),
            Field<PsuPartDto>("formFactor", nameof(Product.PartPsuFormFactor), dto => dto.formFactor, product => product.PartPsuFormFactor, (product, value) => product.PartPsuFormFactor = value, ["formFactor"]),
            Field<PsuPartDto>("certificate", nameof(Product.PartPsuCertificate), dto => dto.certificate, product => product.PartPsuCertificate, (product, value) => product.PartPsuCertificate = value, ["certificate"]),
            Field<PsuPartDto>("modularCables", nameof(Product.PartPsuModularCables), dto => dto.modularCables, product => product.PartPsuModularCables, (product, value) => product.PartPsuModularCables = value, ["modularCables"]),
        ]),
        Group<CasePartDto>("casePart", dto => dto.CasePart, promo: null, installments: null, [
            Field<CasePartDto>("brand", nameof(Product.CaseBrand), dto => dto.brand, product => product.CaseBrand, (product, value) => product.CaseBrand = value, ["brand"]),
            Field<CasePartDto>("mbFormFactor", nameof(Product.CaseMbFormFactor), dto => dto.mbFormFactor, product => product.CaseMbFormFactor, (product, value) => product.CaseMbFormFactor = value, ["mbFormFactor"]),
            Field<CasePartDto>("sidePanelMaterial", nameof(Product.CaseSidePanelMaterial), dto => dto.sidePanelMaterial, product => product.CaseSidePanelMaterial, (product, value) => product.CaseSidePanelMaterial = value, ["sidePanelMaterial"]),
            Field<CasePartDto>("color", nameof(Product.CaseColor), dto => dto.color, product => product.CaseColor, (product, value) => product.CaseColor = value, ["color"]),
            Field<CasePartDto>("psuPosition", nameof(Product.CasePsuPosition), dto => dto.psuPosition, product => product.CasePsuPosition, (product, value) => product.CasePsuPosition = value, ["psuPosition"]),
        ]),
        Group<FanPartDto>("fanPart", dto => dto.FanPart, promo: null, installments: null, [
            Field<FanPartDto>("brand", nameof(Product.PartFanBrand), dto => dto.brand, product => product.PartFanBrand, (product, value) => product.PartFanBrand = value, ["brand"]),
            Field<FanPartDto>("lighting", nameof(Product.PartFanLighting), dto => dto.lighting, product => product.PartFanLighting, (product, value) => product.PartFanLighting = value, ["lighting"]),
            Field<FanPartDto>("fanDiameter", nameof(Product.PartFanDiameter), dto => dto.fanDiameter, product => product.PartFanDiameter, (product, value) => product.PartFanDiameter = value, ["fanDiameter"]),
            Field<FanPartDto>("maxRpm", nameof(Product.PartFanMaxRpm), dto => dto.maxRpm, product => product.PartFanMaxRpm, (product, value) => product.PartFanMaxRpm = value, ["maxRpm"]),
            Field<FanPartDto>("powerConnector", nameof(Product.PartFanPowerConnector), dto => dto.powerConnector, product => product.PartFanPowerConnector, (product, value) => product.PartFanPowerConnector = value, ["powerConnector"]),
            Field<FanPartDto>("bearingType", nameof(Product.PartFanBearingType), dto => dto.bearingType, product => product.PartFanBearingType, (product, value) => product.PartFanBearingType = value, ["bearingType"]),
        ]),
        Group<MonitorDto>("monitor", dto => dto.Monitor, promo: dto => dto.promo, installments: dto => dto.installments, [
            Field<MonitorDto>("brand", nameof(Product.PeripheralMonitorBrand), dto => dto.brand, product => product.PeripheralMonitorBrand, (product, value) => product.PeripheralMonitorBrand = value, ["brand"]),
            Field<MonitorDto>("diagonal", nameof(Product.PeripheralMonitorDiagonal), dto => dto.diagonal, product => product.PeripheralMonitorDiagonal, (product, value) => product.PeripheralMonitorDiagonal = value, ["diagonal"]),
            Field<MonitorDto>("resolution", nameof(Product.PeripheralMonitorResolution), dto => dto.resolution, product => product.PeripheralMonitorResolution, (product, value) => product.PeripheralMonitorResolution = value, ["resolution"]),
            Field<MonitorDto>("panelType", nameof(Product.PeripheralMonitorPanelType), dto => dto.panelType, product => product.PeripheralMonitorPanelType, (product, value) => product.PeripheralMonitorPanelType = value, ["panelType"]),
            Field<MonitorDto>("refreshRate", nameof(Product.PeripheralMonitorRefreshRate), dto => dto.refreshRate, product => product.PeripheralMonitorRefreshRate, (product, value) => product.PeripheralMonitorRefreshRate = value, ["refreshRate"]),
            Field<MonitorDto>("curved", nameof(Product.PeripheralMonitorCurved), dto => dto.curved, product => product.PeripheralMonitorCurved, (product, value) => product.PeripheralMonitorCurved = value, ["curved"]),
            Field<MonitorDto>("speakers", nameof(Product.PeripheralMonitorSpeakers), dto => dto.speakers, product => product.PeripheralMonitorSpeakers, (product, value) => product.PeripheralMonitorSpeakers = value, ["speakers"]),
            Field<MonitorDto>("pivot", nameof(Product.PeripheralMonitorPivot), dto => dto.pivot, product => product.PeripheralMonitorPivot, (product, value) => product.PeripheralMonitorPivot = value, ["pivot"]),
            Field<MonitorDto>("heightAdjust", nameof(Product.PeripheralMonitorHeightAdjust), dto => dto.heightAdjust, product => product.PeripheralMonitorHeightAdjust, (product, value) => product.PeripheralMonitorHeightAdjust = value, ["heightAdjust"]),
            Field<MonitorDto>("vesaMount", nameof(Product.PeripheralMonitorVesaMount), dto => dto.vesaMount, product => product.PeripheralMonitorVesaMount, (product, value) => product.PeripheralMonitorVesaMount = value, ["vesaMount"]),
            Field<MonitorDto>("color", nameof(Product.PeripheralMonitorColor), dto => dto.color, product => product.PeripheralMonitorColor, (product, value) => product.PeripheralMonitorColor = value, ["color"]),
            Field<MonitorDto>("responseTime", nameof(Product.PeripheralMonitorResponseTime), dto => dto.responseTime, product => product.PeripheralMonitorResponseTime, (product, value) => product.PeripheralMonitorResponseTime = value, ["responseTime"]),
        ]),
        Group<MouseDto>("mouse", dto => dto.Mouse, promo: dto => dto.promo, installments: dto => dto.installments, [
            Field<MouseDto>("brand", nameof(Product.PeripheralMouseBrand), dto => dto.brand, product => product.PeripheralMouseBrand, (product, value) => product.PeripheralMouseBrand = value, ["brand"]),
            Field<MouseDto>("connectionType", nameof(Product.PeripheralMouseConnectionType), dto => dto.connectionType, product => product.PeripheralMouseConnectionType, (product, value) => product.PeripheralMouseConnectionType = value, ["connectionType"]),
            Field<MouseDto>("color", nameof(Product.PeripheralMouseColor), dto => dto.color, product => product.PeripheralMouseColor, (product, value) => product.PeripheralMouseColor = value, ["color"]),
            Field<MouseDto>("sensorType", nameof(Product.PeripheralMouseSensorType), dto => dto.sensorType, product => product.PeripheralMouseSensorType, (product, value) => product.PeripheralMouseSensorType = value, ["sensorType"]),
        ]),
        Group<KeyboardDto>("keyboard", dto => dto.Keyboard, promo: dto => dto.promo, installments: dto => dto.installments, [
            Field<KeyboardDto>("brand", nameof(Product.PeripheralKeyboardBrand), dto => dto.brand, product => product.PeripheralKeyboardBrand, (product, value) => product.PeripheralKeyboardBrand = value, ["brand"]),
            Field<KeyboardDto>("connectionType", nameof(Product.PeripheralKeyboardConnectionType), dto => dto.connectionType, product => product.PeripheralKeyboardConnectionType, (product, value) => product.PeripheralKeyboardConnectionType = value, ["connectionType"]),
            Field<KeyboardDto>("keyType", nameof(Product.PeripheralKeyboardKeyType), dto => dto.keyType, product => product.PeripheralKeyboardKeyType, (product, value) => product.PeripheralKeyboardKeyType = value, ["keyType"]),
            Field<KeyboardDto>("formFactor", nameof(Product.PeripheralKeyboardFormFactor), dto => dto.formFactor, product => product.PeripheralKeyboardFormFactor, (product, value) => product.PeripheralKeyboardFormFactor = value, ["formFactor"]),
            Field<KeyboardDto>("backlight", nameof(Product.PeripheralKeyboardBacklight), dto => dto.backlight, product => product.PeripheralKeyboardBacklight, (product, value) => product.PeripheralKeyboardBacklight = value, ["backlight"]),
            Field<KeyboardDto>("color", nameof(Product.PeripheralKeyboardColor), dto => dto.color, product => product.PeripheralKeyboardColor, (product, value) => product.PeripheralKeyboardColor = value, ["color"]),
        ]),
        Group<HeadsetDto>("headset", dto => dto.Headset, promo: dto => dto.promo, installments: dto => dto.installments, [
            Field<HeadsetDto>("brand", nameof(Product.PeripheralHeadsetBrand), dto => dto.brand, product => product.PeripheralHeadsetBrand, (product, value) => product.PeripheralHeadsetBrand = value, ["brand"]),
            Field<HeadsetDto>("connectionType", nameof(Product.PeripheralHeadsetConnectionType), dto => dto.connectionType, product => product.PeripheralHeadsetConnectionType, (product, value) => product.PeripheralHeadsetConnectionType = value, ["connectionType"]),
            Field<HeadsetDto>("purpose", nameof(Product.PeripheralHeadsetPurpose), dto => dto.purpose, product => product.PeripheralHeadsetPurpose, (product, value) => product.PeripheralHeadsetPurpose = value, ["purpose"]),
            Field<HeadsetDto>("microphone", nameof(Product.PeripheralHeadsetMicrophone), dto => dto.microphone, product => product.PeripheralHeadsetMicrophone, (product, value) => product.PeripheralHeadsetMicrophone = value, ["microphone"]),
            Field<HeadsetDto>("color", nameof(Product.PeripheralHeadsetColor), dto => dto.color, product => product.PeripheralHeadsetColor, (product, value) => product.PeripheralHeadsetColor = value, ["color"]),
            Field<HeadsetDto>("wirelessType", nameof(Product.PeripheralHeadsetWirelessType), dto => dto.wirelessType, product => product.PeripheralHeadsetWirelessType, (product, value) => product.PeripheralHeadsetWirelessType = value, ["wirelessType"]),
            Field<HeadsetDto>("lighting", nameof(Product.PeripheralHeadsetLighting), dto => dto.lighting, product => product.PeripheralHeadsetLighting, (product, value) => product.PeripheralHeadsetLighting = value, ["lighting"]),
        ]),
        Group<SpeakersDto>("speakers", dto => dto.Speakers, promo: dto => dto.promo, installments: dto => dto.installments, [
            Field<SpeakersDto>("brand", nameof(Product.PeripheralSpeakersBrand), dto => dto.brand, product => product.PeripheralSpeakersBrand, (product, value) => product.PeripheralSpeakersBrand = value, ["brand"]),
            Field<SpeakersDto>("format", nameof(Product.PeripheralSpeakersFormat), dto => dto.format, product => product.PeripheralSpeakersFormat, (product, value) => product.PeripheralSpeakersFormat = value, ["format"]),
            Field<SpeakersDto>("power", nameof(Product.PeripheralSpeakersPower), dto => dto.power, product => product.PeripheralSpeakersPower, (product, value) => product.PeripheralSpeakersPower = value, ["power"]),
            Field<SpeakersDto>("remote", nameof(Product.PeripheralSpeakersRemote), dto => dto.remote, product => product.PeripheralSpeakersRemote, (product, value) => product.PeripheralSpeakersRemote = value, ["remote"]),
            Field<SpeakersDto>("color", nameof(Product.PeripheralSpeakersColor), dto => dto.color, product => product.PeripheralSpeakersColor, (product, value) => product.PeripheralSpeakersColor = value, ["color"]),
        ]),
        Group<WebcamDto>("webcam", dto => dto.Webcam, promo: dto => dto.promo, installments: dto => dto.installments, [
            Field<WebcamDto>("brand", nameof(Product.PeripheralWebcamBrand), dto => dto.brand, product => product.PeripheralWebcamBrand, (product, value) => product.PeripheralWebcamBrand = value, ["brand"]),
            Field<WebcamDto>("mp", nameof(Product.PeripheralWebcamMp), dto => dto.mp, product => product.PeripheralWebcamMp, (product, value) => product.PeripheralWebcamMp = value, ["mp"]),
            Field<WebcamDto>("resolution", nameof(Product.PeripheralWebcamResolution), dto => dto.resolution, product => product.PeripheralWebcamResolution, (product, value) => product.PeripheralWebcamResolution = value, ["resolution"]),
            Field<WebcamDto>("microphone", nameof(Product.PeripheralWebcamMicrophone), dto => dto.microphone, product => product.PeripheralWebcamMicrophone, (product, value) => product.PeripheralWebcamMicrophone = value, ["microphone"]),
            Field<WebcamDto>("fps", nameof(Product.PeripheralWebcamFps), dto => dto.fps, product => product.PeripheralWebcamFps, (product, value) => product.PeripheralWebcamFps = value, ["fps"]),
            Field<WebcamDto>("color", nameof(Product.PeripheralWebcamColor), dto => dto.color, product => product.PeripheralWebcamColor, (product, value) => product.PeripheralWebcamColor = value, ["color"]),
        ]),
        Group<NetworkDto>("network", dto => dto.Network, promo: dto => dto.promo, installments: dto => dto.installments, [
            Field<NetworkDto>("brand", nameof(Product.PeripheralNetworkBrand), dto => dto.brand, product => product.PeripheralNetworkBrand, (product, value) => product.PeripheralNetworkBrand = value, ["brand"]),
            Field<NetworkDto>("iface", nameof(Product.PeripheralNetworkIface), dto => dto.iface, product => product.PeripheralNetworkIface, (product, value) => product.PeripheralNetworkIface = value, ["iface"]),
            Field<NetworkDto>("antennas", nameof(Product.PeripheralNetworkAntennas), dto => dto.antennas, product => product.PeripheralNetworkAntennas, (product, value) => product.PeripheralNetworkAntennas = value, ["antennas"]),
            Field<NetworkDto>("wifi", nameof(Product.PeripheralNetworkWifi), dto => dto.wifi, product => product.PeripheralNetworkWifi, (product, value) => product.PeripheralNetworkWifi = value, ["wifi"]),
            Field<NetworkDto>("bluetooth", nameof(Product.PeripheralNetworkBluetooth), dto => dto.bluetooth, product => product.PeripheralNetworkBluetooth, (product, value) => product.PeripheralNetworkBluetooth = value, ["bluetooth"]),
        ]),
        Group<CablesDto>("cables", dto => dto.Cables, promo: dto => dto.promo, installments: null, [
            Field<CablesDto>("brand", nameof(Product.PeripheralCablesBrand), dto => dto.brand, product => product.PeripheralCablesBrand, (product, value) => product.PeripheralCablesBrand = value, ["brand"]),
            Field<CablesDto>("port1", nameof(Product.PeripheralCablesPort1), dto => dto.port1, product => product.PeripheralCablesPort1, (product, value) => product.PeripheralCablesPort1 = value, ["port1"]),
            Field<CablesDto>("port2", nameof(Product.PeripheralCablesPort2), dto => dto.port2, product => product.PeripheralCablesPort2, (product, value) => product.PeripheralCablesPort2 = value, ["port2"]),
            Field<CablesDto>("version", nameof(Product.PeripheralCablesVersion), dto => dto.version, product => product.PeripheralCablesVersion, (product, value) => product.PeripheralCablesVersion = value, ["version"]),
            Field<CablesDto>("length", nameof(Product.PeripheralCablesLength), dto => dto.length, product => product.PeripheralCablesLength, (product, value) => product.PeripheralCablesLength = value, ["length"]),
            Field<CablesDto>("color", nameof(Product.PeripheralCablesColor), dto => dto.color, product => product.PeripheralCablesColor, (product, value) => product.PeripheralCablesColor = value, ["color"]),
        ]),
        Group<PowerFiltersDto>("powerFilters", dto => dto.PowerFilters, promo: dto => dto.promo, installments: null, [
            Field<PowerFiltersDto>("brand", nameof(Product.PeripheralPowerFiltersBrand), dto => dto.brand, product => product.PeripheralPowerFiltersBrand, (product, value) => product.PeripheralPowerFiltersBrand = value, ["brand"]),
            Field<PowerFiltersDto>("sockets", nameof(Product.PeripheralPowerFiltersSockets), dto => dto.sockets, product => product.PeripheralPowerFiltersSockets, (product, value) => product.PeripheralPowerFiltersSockets = value, ["sockets"]),
            Field<PowerFiltersDto>("cableLength", nameof(Product.PeripheralPowerFiltersCableLength), dto => dto.cableLength, product => product.PeripheralPowerFiltersCableLength, (product, value) => product.PeripheralPowerFiltersCableLength = value, ["cableLength"]),
            Field<PowerFiltersDto>("color", nameof(Product.PeripheralPowerFiltersColor), dto => dto.color, product => product.PeripheralPowerFiltersColor, (product, value) => product.PeripheralPowerFiltersColor = value, ["color"]),
        ]),
        Group<MiscDto>("misc", dto => dto.Misc, promo: dto => dto.promo, installments: null, [
            Field<MiscDto>("brand", nameof(Product.PeripheralMiscBrand), dto => dto.brand, product => product.PeripheralMiscBrand, (product, value) => product.PeripheralMiscBrand = value, ["brand"]),
            Field<MiscDto>("category", nameof(Product.PeripheralMiscCategory), dto => dto.category, product => product.PeripheralMiscCategory, (product, value) => product.PeripheralMiscCategory = value, ["category"]),
        ]),
    ];
    private static readonly Dictionary<string, Specification> ByKey = Specifications.ToDictionary(specification => specification.Key);
    public static IEnumerable<(string Key, string Column)> FacetColumns => Specifications.SelectMany(specification => specification.Facets);
    public static IEnumerable<string> Columns => Specifications.SelectMany(specification => specification.Columns).Distinct();
    public static object Project(Product product, string key, bool detail) => ByKey[key].Read(product, detail);
    public static void Apply(Product product, CatalogMutation input)
    {
        foreach (var specification in Specifications) specification.Apply(product, input);
    }

    private static void ApplyLabels(Product product, CatalogMutation input, string key, bool promo, bool installments,
        List<string>? promos, List<string>? payment)
    {
        if (input.Merging)
        {
            if (key != CatalogTaxonomy.SpecificationKey(product.ProductType, product.PartKind, product.PeripheralKind)) return;
            if (promo && !input.Has("promo") && input.Has(key, "promo")) product.Promo = Join(promos);
            if (installments && !input.Has("installments") && input.Has(key, "installments")) product.Installments = Join(payment);
        }
        else
        {
            var peripheral = key is "monitor" or "mouse" or "keyboard" or "headset" or "speakers" or "webcam" or "network" or "cables" or "powerFilters" or "misc";
            if ((peripheral || key == "cpu" && input.Creating) && promos is { Count: > 0 }) product.Promo = Join(promos);
            if (peripheral && payment is { Count: > 0 }) product.Installments = Join(payment);
        }
    }

    private static string Join(List<string>? values) => string.Join(", ", values?.Where(value => !string.IsNullOrWhiteSpace(value)).Select(value => value.Trim()) ?? []);
    private static string[] Labels(string? value) => value?.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries) ?? [];
}
