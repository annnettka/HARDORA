using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CompZona.Api.DTO
{
    public class AdminSaveDto
    {
        public string? Title { get; set; }
        public decimal? Price { get; set; }
        private decimal? _salePrice;
        public decimal? SalePrice
        {
            get => _salePrice;
            set
            {
                _salePrice = value;
                HasSalePrice = true;
            }
        }

        [System.Text.Json.Serialization.JsonIgnore]
        public bool HasSalePrice { get; private set; }
        [StringLength(100)] public string? Stock { get; set; }

        private string? _sku;
        [StringLength(120)]
        public string? Sku
        {
            get => _sku;
            set
            {
                _sku = value;
                HasSku = true;
            }
        }

        [System.Text.Json.Serialization.JsonIgnore]
        public bool HasSku { get; private set; }

        public string? MainImage { get; set; }
        public List<string>? Images { get; set; }

        public string? Short { get; set; }
        public string? Description { get; set; }

        public string? Purpose { get; set; }
        public string? Promo { get; set; }
        public string? Installments { get; set; }
        public string? Ready { get; set; }
        public string? Resolution { get; set; }

        public string? CpuBrand { get; set; }
        public string? CpuModel { get; set; }
        public string? CoresThreads { get; set; }

        public string? GpuBrand { get; set; }
        public string? GpuModel { get; set; }

        public string? RamType { get; set; }
        public string? Ram { get; set; }

        public string? Color { get; set; }
        public string? Ssd { get; set; }
        public string? Hdd { get; set; }

        public List<string>? Categories { get; set; }
        public List<string>? Brands { get; set; }
        public List<string>? Tags { get; set; }

        public string? CpuCoresCount { get; set; }
        public string? FanCount { get; set; }
        public string? GpuMemory { get; set; }
        public string? CoreClock { get; set; }
        public string? Warranty { get; set; }
        public string? PsuWattage { get; set; }
        public string? OperatingSystem { get; set; }
        public string? CoolingType { get; set; }
        public string? Chipset { get; set; }

        public int? Fps1080p { get; set; }
        public int? Fps1440p { get; set; }
        public int? Fps4K { get; set; }
        public int? FpsOther { get; set; }

        public int? SalesCount { get; set; }
        public bool? IsBestseller { get; set; }
        public bool? IsNew { get; set; }

        // тип товару: pc | peripheral | part
        public string? ProductType { get; set; }

        // периферія
        public string? PeripheralKind { get; set; }

        // комплектуючі
        public string? PartKind { get; set; }

        public CpuDto? Cpu { get; set; }
        public MotherboardDto? Motherboard { get; set; }
        public GpuDto? Gpu { get; set; }
        public CoolerDto? Cooler { get; set; }
        public RamPartDto? RamPart { get; set; }
        public SsdPartDto? SsdPart { get; set; }
        public HddPartDto? HddPart { get; set; }
        public PsuPartDto? PsuPart { get; set; }
        public CasePartDto? CasePart { get; set; }
        public FanPartDto? FanPart { get; set; }

        // ===== PERIPHERALS =====
        public MonitorDto? Monitor { get; set; }
        public MouseDto? Mouse { get; set; }
        public KeyboardDto? Keyboard { get; set; }
        public HeadsetDto? Headset { get; set; }
        public SpeakersDto? Speakers { get; set; }
        public WebcamDto? Webcam { get; set; }
        public NetworkDto? Network { get; set; }
        public CablesDto? Cables { get; set; }
        public PowerFiltersDto? PowerFilters { get; set; }
        public MiscDto? Misc { get; set; }

        public byte[]? RowVersion { get; set; }
    }

    // Same field vocabulary as the legacy transport, with an explicit supplied-document contract for merge updates.
    [JsonConverter(typeof(ProductMergeRequestConverter))]
    public sealed record ProductMergeRequest(AdminSaveDto Fields, JsonElement Document);

    public sealed class ProductMergeRequestConverter : JsonConverter<ProductMergeRequest>
    {
        public override ProductMergeRequest Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            using var document = JsonDocument.ParseValue(ref reader);
            if (document.RootElement.ValueKind != JsonValueKind.Object) throw new JsonException("Expected a product object.");
            return new(document.RootElement.Deserialize<AdminSaveDto>(options)!, document.RootElement.Clone());
        }

        public override void Write(Utf8JsonWriter writer, ProductMergeRequest value, JsonSerializerOptions options) => value.Document.WriteTo(writer);
    }
}
