using System.Collections.Generic;

namespace CompZona.Api.DTO
{
    public class CpuDto
    {
        public List<string>? promo { get; set; }
        public string? brand { get; set; }
        public string? family { get; set; }
        public string? socket { get; set; }
        public string? cores { get; set; }
        public string? threads { get; set; }
        public string? baseClock { get; set; }
        public string? integratedGraphics { get; set; }
    }

    public class MotherboardDto
    {
        public List<string>? promo { get; set; }
        public string? brand { get; set; }
        public string? platform { get; set; }
        public string? socket { get; set; }
        public string? formFactor { get; set; }
        public string? chipset { get; set; }
        public string? ramSlots { get; set; }
        public string? maxRam { get; set; }
        public string? vga { get; set; }
        public string? dvi { get; set; }
        public string? hdmi { get; set; }
        public string? displayPort { get; set; }
        public string? lan { get; set; }
        public string? wifi { get; set; }
        public string? bluetooth { get; set; }
        public string? sata { get; set; }
        public string? m2 { get; set; }
        public string? raid { get; set; }
    }

    public class GpuDto
    {
        public List<string>? promo { get; set; }
        public string? brand { get; set; }
        public string? vram { get; set; }
        public string? memoryType { get; set; }
        public string? busWidth { get; set; }
        public string? vga { get; set; }
        public string? dvi { get; set; }
        public string? displayPort { get; set; }
    }

    public class CoolerDto
    {
        public List<string>? promo { get; set; }
        public string? brand { get; set; }
        public string? coolingType { get; set; }
        public string? heatPipes { get; set; }
        public string? fanDiameter { get; set; }
        public string? maxTdp { get; set; }
        public string? lighting { get; set; }
        public string? height { get; set; }
    }

    public class RamPartDto
    {
        public List<string>? promo { get; set; }
        public string? brand { get; set; }
        public string? capacity { get; set; }
        public string? type { get; set; }
        public string? frequency { get; set; }
        public string? color { get; set; }
        public string? lighting { get; set; }
    }

    public class SsdPartDto
    {
        public List<string>? promo { get; set; }
        public string? brand { get; set; }
        public string? writeSpeed { get; set; }
        public string? readSpeed { get; set; }
        public string? capacity { get; set; }
        public string? flashType { get; set; }
        public string? formFactor { get; set; }
    }

    public class HddPartDto
    {
        public string? brand { get; set; }
        public string? capacity { get; set; }
        public string? formFactor { get; set; }
        public string? rpm { get; set; }
        public string? cache { get; set; }
    }

    public class PsuPartDto
    {
        public string? brand { get; set; }
        public string? power { get; set; }
        public string? fanDiameter { get; set; }
        public string? formFactor { get; set; }
        public string? certificate { get; set; }
        public string? modularCables { get; set; }
    }

    public class CasePartDto
    {
        public string? brand { get; set; }
        public string? mbFormFactor { get; set; }
        public string? sidePanelMaterial { get; set; }
        public string? color { get; set; }
        public string? psuPosition { get; set; }
    }

    public class FanPartDto
    {
        public string? brand { get; set; }
        public string? lighting { get; set; }
        public string? fanDiameter { get; set; }
        public string? maxRpm { get; set; }
        public string? powerConnector { get; set; }
        public string? bearingType { get; set; }
    }

    // ===== PERIPHERALS DTOs =====

    public class MonitorDto
    {
        public List<string>? promo { get; set; }
        public List<string>? installments { get; set; }
        public string? brand { get; set; }
        public string? diagonal { get; set; }
        public string? resolution { get; set; }
        public string? panelType { get; set; }
        public string? refreshRate { get; set; }
        public string? curved { get; set; }
        public string? speakers { get; set; }
        public string? pivot { get; set; }
        public string? heightAdjust { get; set; }
        public string? vesaMount { get; set; }
        public string? color { get; set; }
        public string? responseTime { get; set; }
    }

    public class MouseDto
    {
        public List<string>? promo { get; set; }
        public List<string>? installments { get; set; }
        public string? brand { get; set; }
        public string? connectionType { get; set; }
        public string? color { get; set; }
        public string? sensorType { get; set; }
    }

    public class KeyboardDto
    {
        public List<string>? promo { get; set; }
        public List<string>? installments { get; set; }
        public string? brand { get; set; }
        public string? connectionType { get; set; }
        public string? keyType { get; set; }
        public string? formFactor { get; set; }
        public string? backlight { get; set; }
        public string? color { get; set; }
    }

    public class HeadsetDto
    {
        public List<string>? promo { get; set; }
        public List<string>? installments { get; set; }
        public string? brand { get; set; }
        public string? connectionType { get; set; }
        public string? purpose { get; set; }
        public string? microphone { get; set; }
        public string? color { get; set; }
        public string? wirelessType { get; set; }
        public string? lighting { get; set; }
    }

    public class SpeakersDto
    {
        public List<string>? promo { get; set; }
        public List<string>? installments { get; set; }
        public string? brand { get; set; }
        public string? format { get; set; }
        public string? power { get; set; }
        public string? remote { get; set; }
        public string? color { get; set; }
    }

    public class WebcamDto
    {
        public List<string>? promo { get; set; }
        public List<string>? installments { get; set; }
        public string? brand { get; set; }
        public string? mp { get; set; }
        public string? resolution { get; set; }
        public string? microphone { get; set; }
        public string? fps { get; set; }
        public string? color { get; set; }
    }

    public class NetworkDto
    {
        public List<string>? promo { get; set; }
        public List<string>? installments { get; set; }
        public string? brand { get; set; }
        public string? iface { get; set; }
        public string? antennas { get; set; }
        public string? wifi { get; set; }
        public string? bluetooth { get; set; }
    }

    public class CablesDto
    {
        public List<string>? promo { get; set; }
        public string? brand { get; set; }
        public string? port1 { get; set; }
        public string? port2 { get; set; }
        public string? version { get; set; }
        public string? length { get; set; }
        public string? color { get; set; }
    }

    public class PowerFiltersDto
    {
        public List<string>? promo { get; set; }
        public string? brand { get; set; }
        public string? sockets { get; set; }
        public string? cableLength { get; set; }
        public string? color { get; set; }
    }

    public class MiscDto
    {
        public List<string>? promo { get; set; }
        public string? brand { get; set; }
        public string? category { get; set; }
    }
}
