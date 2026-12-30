using System.Text.Json.Serialization;

namespace CompZona.Api.DTO;

// These response records are wire-shape supersets; the persistence entity is never serialized.
public record ProductListResponse
{
    public int Id { get; init; }
    public string Title { get; init; } = "";
    public decimal Price { get; init; }
    public decimal? SalePrice { get; init; }
    public string Stock { get; init; } = "";
    public string? Sku { get; init; }
    public string MainImage { get; init; } = "";
    public List<string> Images { get; init; } = [];
    public List<string> Categories { get; init; } = [];
    public List<string> Brands { get; init; } = [];
    public List<string> Tags { get; init; } = [];
    public string? ShortText { get; init; }
    public DateTime CreatedAt { get; init; }
    public string? ProductType { get; init; }
    public string? PeripheralKind { get; init; }
    public string? PartKind { get; init; }
    public string? CpuBrand { get; init; }
    public string? CpuModel { get; init; }
    public string? CpuCoresCount { get; init; }
    public string? CoresThreads { get; init; }
    public string? GpuBrand { get; init; }
    public string? GpuModel { get; init; }
    public string? GpuMemory { get; init; }
    public string? RamType { get; init; }
    public string? Ram { get; init; }
    public string? Ssd { get; init; }
    public string? Hdd { get; init; }
    public string? FanCount { get; init; }
    public string? Chipset { get; init; }
    public string? PsuWattage { get; init; }
    public string? CoolingType { get; init; }
    public string? OperatingSystem { get; init; }
    public string? Warranty { get; init; }
    public string? CoreClock { get; init; }
}

public record ProductSearchResponse : ProductListResponse
{
    public ProductSearchResponse(ProductListResponse row) : base(row) { }
    public int? Fps1080p { get; init; }
    public int? Fps1440p { get; init; }
    public int? Fps4K { get; init; }
    public int? FpsOther { get; init; }
    public object Cpu { get; init; } = null!;
    public object Gpu { get; init; } = null!;
    public object Motherboard { get; init; } = null!;
    public object Cooler { get; init; } = null!;
    public object RamPart { get; init; } = null!;
    public object SsdPart { get; init; } = null!;
    public object HddPart { get; init; } = null!;
    public object PsuPart { get; init; } = null!;
    public object CasePart { get; init; } = null!;
    public object FanPart { get; init; } = null!;
    public object Monitor { get; init; } = null!;
    public object Mouse { get; init; } = null!;
    public object Keyboard { get; init; } = null!;
    public object Headset { get; init; } = null!;
    public object Speakers { get; init; } = null!;
    public object Webcam { get; init; } = null!;
    public object Network { get; init; } = null!;
    public object Cables { get; init; } = null!;
    public object PowerFilters { get; init; } = null!;
    public object Misc { get; init; } = null!;
}

public sealed record ProductDetailResponse : ProductSearchResponse
{
    public ProductDetailResponse(ProductSearchResponse row) : base(row) { }
    public string? Description { get; init; }
    public bool Available { get; init; }
    public decimal CurrentPrice { get; init; }
    public string? Purpose { get; init; }
    public string? Promo { get; init; }
    public string? Installments { get; init; }
    public string? Ready { get; init; }
    public string? Resolution { get; init; }
    public string? Color { get; init; }
    public int SalesCount { get; init; }
    public bool IsBestseller { get; init; }
    public bool IsNew { get; init; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public byte[]? RowVersion { get; init; }
}
