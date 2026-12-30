using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CompZona.Api.Models
{
    public class Product
    {
        public int Id { get; set; }

        public string? ProductType { get; set; }    // pc / peripheral / part
        public string? PeripheralKind { get; set; } // Монітори / Миші / ...
        public string? PartKind { get; set; }       // Процесори / Відеокарти / ...

        public string Title { get; set; } = "";
        public decimal Price { get; set; }
        public decimal? SalePrice { get; set; }
        public string Stock { get; set; } = "In stock";
        public string? Sku { get; set; }

        public string MainImage { get; set; } = "";
        public List<string> Images { get; set; } = new();

        public string? Short { get; set; }
        public string? Description { get; set; }

        public List<string> Categories { get; set; } = new();
        public List<string> Brands { get; set; } = new();
        public List<string> Tags { get; set; } = new();

        // ===== PC / common =====
        public string? Purpose { get; set; }
        public string? Promo { get; set; }
        public string? Installments { get; set; }
        public string? Ready { get; set; }
        public string? Resolution { get; set; }

        public string? CpuBrand { get; set; }
        public string? CpuModel { get; set; }
        public string? CoresThreads { get; set; }
        public string? CpuCoresCount { get; set; }

        public string? GpuBrand { get; set; }
        public string? GpuModel { get; set; }
        public string? GpuMemory { get; set; }

        public string? RamType { get; set; }
        public string? Ram { get; set; }

        public string? Ssd { get; set; }
        public string? Hdd { get; set; }

        public string? Color { get; set; }
        public string? FanCount { get; set; }
        public string? CoreClock { get; set; }
        public string? Warranty { get; set; }
        public string? PsuWattage { get; set; }
        public string? OperatingSystem { get; set; }
        public string? CoolingType { get; set; }
        public string? Chipset { get; set; }

        // ===== Parts =====
        public string? CpuFamily { get; set; }
        public string? CpuSocket { get; set; }
        public string? CpuCores { get; set; }
        public string? CpuThreads { get; set; }
        public string? CpuBaseClock { get; set; }
        public string? CpuIntegratedGraphics { get; set; }

        public string? MotherboardBrand { get; set; }
        public string? MotherboardPlatform { get; set; }
        public string? MotherboardSocket { get; set; }
        public string? MotherboardFormFactor { get; set; }
        public string? MotherboardChipset { get; set; }
        public string? MotherboardRamSlots { get; set; }
        public string? MotherboardMaxRam { get; set; }
        public string? MotherboardVga { get; set; }
        public string? MotherboardDvi { get; set; }
        public string? MotherboardHdmi { get; set; }
        public string? MotherboardDisplayPort { get; set; }
        public string? MotherboardLan { get; set; }
        public string? MotherboardWifi { get; set; }
        public string? MotherboardBluetooth { get; set; }
        public string? MotherboardSata { get; set; }
        public string? MotherboardM2 { get; set; }
        public string? MotherboardRaid { get; set; }

        public string? PartGpuBrand { get; set; }
        public string? PartGpuVram { get; set; }
        public string? PartGpuMemoryType { get; set; }
        public string? PartGpuBusWidth { get; set; }
        public string? PartGpuVga { get; set; }
        public string? PartGpuDvi { get; set; }
        public string? PartGpuDisplayPort { get; set; }

        public string? CoolerBrand { get; set; }
        public string? CoolerType { get; set; }
        public string? CoolerHeatPipes { get; set; }
        public string? CoolerFanDiameter { get; set; }
        public string? CoolerMaxTdp { get; set; }
        public string? CoolerLighting { get; set; }
        public string? CoolerHeight { get; set; }

        public string? PartRamBrand { get; set; }
        public string? PartRamCapacity { get; set; }
        public string? PartRamType { get; set; }
        public string? PartRamFrequency { get; set; }
        public string? PartRamColor { get; set; }
        public string? PartRamLighting { get; set; }

        public string? PartSsdBrand { get; set; }
        public string? PartSsdWriteSpeed { get; set; }
        public string? PartSsdReadSpeed { get; set; }
        public string? PartSsdCapacity { get; set; }
        public string? PartSsdFlashType { get; set; }
        public string? PartSsdFormFactor { get; set; }

        public string? PartHddBrand { get; set; }
        public string? PartHddCapacity { get; set; }
        public string? PartHddFormFactor { get; set; }
        public string? PartHddRpm { get; set; }
        public string? PartHddCache { get; set; }

        public string? PartPsuBrand { get; set; }
        public string? PartPsuPower { get; set; }
        public string? PartPsuFanDiameter { get; set; }
        public string? PartPsuFormFactor { get; set; }
        public string? PartPsuCertificate { get; set; }
        public string? PartPsuModularCables { get; set; }

        public string? CaseBrand { get; set; }
        public string? CaseMbFormFactor { get; set; }
        public string? CaseSidePanelMaterial { get; set; }
        public string? CaseColor { get; set; }
        public string? CasePsuPosition { get; set; }

        public string? PartFanBrand { get; set; }
        public string? PartFanLighting { get; set; }
        public string? PartFanDiameter { get; set; }
        public string? PartFanMaxRpm { get; set; }
        public string? PartFanPowerConnector { get; set; }
        public string? PartFanBearingType { get; set; }

        // ===== Peripherals =====

        // Monitor
        public string? PeripheralMonitorBrand { get; set; }
        public string? PeripheralMonitorDiagonal { get; set; }
        public string? PeripheralMonitorResolution { get; set; }
        public string? PeripheralMonitorPanelType { get; set; }
        public string? PeripheralMonitorRefreshRate { get; set; }
        public string? PeripheralMonitorCurved { get; set; }
        public string? PeripheralMonitorSpeakers { get; set; }
        public string? PeripheralMonitorPivot { get; set; }
        public string? PeripheralMonitorHeightAdjust { get; set; }
        public string? PeripheralMonitorVesaMount { get; set; }
        public string? PeripheralMonitorColor { get; set; }
        public string? PeripheralMonitorResponseTime { get; set; }

        // Mouse
        public string? PeripheralMouseBrand { get; set; }
        public string? PeripheralMouseConnectionType { get; set; }
        public string? PeripheralMouseColor { get; set; }
        public string? PeripheralMouseSensorType { get; set; }

        // Keyboard
        public string? PeripheralKeyboardBrand { get; set; }
        public string? PeripheralKeyboardConnectionType { get; set; }
        public string? PeripheralKeyboardKeyType { get; set; }
        public string? PeripheralKeyboardFormFactor { get; set; }
        public string? PeripheralKeyboardBacklight { get; set; }
        public string? PeripheralKeyboardColor { get; set; }

        // Headset
        public string? PeripheralHeadsetBrand { get; set; }
        public string? PeripheralHeadsetConnectionType { get; set; }
        public string? PeripheralHeadsetPurpose { get; set; }
        public string? PeripheralHeadsetMicrophone { get; set; }
        public string? PeripheralHeadsetColor { get; set; }
        public string? PeripheralHeadsetWirelessType { get; set; }
        public string? PeripheralHeadsetLighting { get; set; }

        // Speakers
        public string? PeripheralSpeakersBrand { get; set; }
        public string? PeripheralSpeakersFormat { get; set; }
        public string? PeripheralSpeakersPower { get; set; }
        public string? PeripheralSpeakersRemote { get; set; }
        public string? PeripheralSpeakersColor { get; set; }

        // Webcam
        public string? PeripheralWebcamBrand { get; set; }
        public string? PeripheralWebcamMp { get; set; }
        public string? PeripheralWebcamResolution { get; set; }
        public string? PeripheralWebcamMicrophone { get; set; }
        public string? PeripheralWebcamFps { get; set; }
        public string? PeripheralWebcamColor { get; set; }

        // Network
        public string? PeripheralNetworkBrand { get; set; }
        public string? PeripheralNetworkIface { get; set; }
        public string? PeripheralNetworkAntennas { get; set; }
        public string? PeripheralNetworkWifi { get; set; }
        public string? PeripheralNetworkBluetooth { get; set; }

        // Cables
        public string? PeripheralCablesBrand { get; set; }
        public string? PeripheralCablesPort1 { get; set; }
        public string? PeripheralCablesPort2 { get; set; }
        public string? PeripheralCablesVersion { get; set; }
        public string? PeripheralCablesLength { get; set; }
        public string? PeripheralCablesColor { get; set; }

        // Power filters
        public string? PeripheralPowerFiltersBrand { get; set; }
        public string? PeripheralPowerFiltersSockets { get; set; }
        public string? PeripheralPowerFiltersCableLength { get; set; }
        public string? PeripheralPowerFiltersColor { get; set; }

        // Misc
        public string? PeripheralMiscBrand { get; set; }
        public string? PeripheralMiscCategory { get; set; }

        public int? Fps1080p { get; set; }
        public int? Fps1440p { get; set; }
        public int? Fps4K { get; set; }
        public int? FpsOther { get; set; }

        public int SalesCount { get; set; } = 0;
        public bool IsBestseller { get; set; } = false;
        public bool IsNew { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Timestamp]
        public byte[] RowVersion { get; set; } = Array.Empty<byte>();
    }
}