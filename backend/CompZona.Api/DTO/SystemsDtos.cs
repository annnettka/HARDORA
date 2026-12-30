namespace CompZona.Api.DTO;

// запит від фронта
public sealed class SystemsSearchRequest
{
    public string Category { get; set; } = "allpc"; // ми зберігаємо категорії як List<string>
    public int? PriceFrom { get; set; }
    public int? PriceTo { get; set; }
    public string Sort { get; set; } = "recommended"; // price_asc | price_desc | new_desc
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 12;

    // Для сумісності — можна передавати brand через Filters["brand"] = ["MSI","ASUS"]
    public Dictionary<string, string[]> Filters { get; set; } = new();
}

// картка товару для гріда
public sealed class ProductCardDto
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Slug { get; set; } = "";              // якщо не маєш — віддаш порожній
    public string ImageUrl { get; set; } = "";
    public decimal Price { get; set; }                   // фактична ціна: SalePrice ?? Price
    public decimal? OldPrice { get; set; }               // якщо є знижка — це буде стара ціна
    public string[] Categories { get; set; } = Array.Empty<string>();
    public string[] Brands { get; set; } = Array.Empty<string>();

    // опціональні поля, які фронт може показувати як “спеки”
    public string Short { get; set; } = "";
}

public sealed class SystemsSearchResponse
{
    public List<ProductCardDto> Items { get; set; } = new();
    public int Total { get; set; }
    public int Page { get; set; }
    public int Pages { get; set; }
}


public class SystemsFilter
{
    public decimal? PriceFrom { get; set; }
    public decimal? PriceTo { get; set; }

    public string[]? Purpose { get; set; }
    public string[]? Promo { get; set; }
    public string[]? Installments { get; set; }
    public string[]? Ready { get; set; }
    public string[]? Resolution { get; set; }
    public string[]? CpuBrand { get; set; }
    public string[]? CpuModel { get; set; }
    public string[]? CoresThreads { get; set; }
    public string[]? GpuBrand { get; set; }
    public string[]? GpuModel { get; set; }
    public string[]? RamType { get; set; }
    public string[]? Ram { get; set; }
    public string[]? Color { get; set; }
    public string[]? Ssd { get; set; }
    public string[]? Hdd { get; set; }
}

public sealed record LegacySystemProductResponse(int Id, string Title, decimal Price, decimal? SalePrice, string Stock, string MainImage, List<string> Images);
