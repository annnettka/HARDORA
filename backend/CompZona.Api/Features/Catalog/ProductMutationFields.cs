using CompZona.Api.DTO;
using CompZona.Api.Models;

namespace CompZona.Api.Features.Catalog;

// Explicit assignments live once. Presence/default rules vary by the documented input contract.
internal static class ProductMutationFields
{
    public static Product Create(CatalogMutation input)
    {
        var product = new Product { CreatedAt = DateTime.UtcNow };
        Apply(product, input);
        return product;
    }

    public static void Apply(Product product, CatalogMutation input)
    {
        var dto = input.Values;
        void Text(string key, string? value, Action<string> set, string fallback = "", bool trimUpdate = false, bool trimCreate = true)
        {
            if (value?.Contains('\0') == true) throw new CatalogValidationException("Invalid catalog text.");
            if (input.Creating) set(trimCreate ? string.IsNullOrWhiteSpace(value) ? fallback : value.Trim() : value ?? fallback);
            else if (input.Merging || input.Mode == CatalogMutationMode.Workbook)
            {
                if (input.Has(key)) set(trimUpdate ? (value ?? "").Trim() : value ?? "");
            }
            else if (value is not null) set(trimUpdate ? value.Trim() : value);
        }
        void List(string key, List<string>? value, Action<List<string>> set)
        {
            if (value?.Any(item => item?.Contains('\0') == true) == true) throw new CatalogValidationException("Invalid catalog text.");
            if (input.Creating) set(value?.Where(item => !string.IsNullOrWhiteSpace(item)).Select(item => item.Trim()).ToList() ?? []);
            else if (input.Merging || input.Mode == CatalogMutationMode.Workbook)
            {
                if (input.Has(key)) set(value ?? []);
            }
            else if (value is not null) set(value);
        }
        void Value<T>(string key, T? value, Action<T> set, T fallback = default!) where T : struct
        {
            if (input.Creating) set(value ?? fallback);
            else if ((!input.Merging || input.Has(key)) && value is { } present) set(present);
        }
        void Nullable<T>(string key, T? value, Action<T?> set) where T : struct
        {
            if (input.Creating || (input.Merging ? input.Has(key) : value.HasValue)) set(value);
        }

        Text("title", dto.Title, value => product.Title = value, "Без назви");
        Value("price", dto.Price, value => product.Price = value);
        if (input.Creating || (input.Merging || input.Mode == CatalogMutationMode.Workbook ? input.Has("salePrice") : dto.HasSalePrice)) product.SalePrice = dto.SalePrice;
        if (input.Creating || (input.Merging || input.Mode == CatalogMutationMode.Workbook ? input.Has("sku") : dto.HasSku)) product.Sku = NormalizeSku(dto.Sku);
        Text("stock", dto.Stock, value => product.Stock = value, "In stock", trimUpdate: true);
        Text("mainImage", dto.MainImage, value => product.MainImage = value);
        List("images", dto.Images, value => product.Images = value);
        List("categories", dto.Categories, value => product.Categories = value);
        List("brands", dto.Brands, value => product.Brands = value);
        List("tags", dto.Tags, value => product.Tags = value);
        Text("short", dto.Short, value => product.Short = value, trimCreate: false);
        Text("description", dto.Description, value => product.Description = value, trimCreate: false);
        Text("purpose", dto.Purpose, value => product.Purpose = value);
        Text("promo", dto.Promo, value => product.Promo = value);
        Text("installments", dto.Installments, value => product.Installments = value);
        Text("ready", dto.Ready, value => product.Ready = value);
        Text("resolution", dto.Resolution, value => product.Resolution = value);
        Text("cpuBrand", dto.CpuBrand, value => product.CpuBrand = value);
        Text("cpuModel", dto.CpuModel, value => product.CpuModel = value);
        Text("coresThreads", dto.CoresThreads, value => product.CoresThreads = value);
        Text("gpuBrand", dto.GpuBrand, value => product.GpuBrand = value);
        Text("gpuModel", dto.GpuModel, value => product.GpuModel = value);
        Text("ramType", dto.RamType, value => product.RamType = value);
        Text("ram", dto.Ram, value => product.Ram = value);
        Text("color", dto.Color, value => product.Color = value);
        Text("ssd", dto.Ssd, value => product.Ssd = value);
        Text("hdd", dto.Hdd, value => product.Hdd = value);
        Text("cpuCoresCount", dto.CpuCoresCount, value => product.CpuCoresCount = value);
        Text("fanCount", dto.FanCount, value => product.FanCount = value);
        Text("gpuMemory", dto.GpuMemory, value => product.GpuMemory = value);
        Text("coreClock", dto.CoreClock, value => product.CoreClock = value);
        Text("warranty", dto.Warranty, value => product.Warranty = value);
        Text("psuWattage", dto.PsuWattage, value => product.PsuWattage = value);
        Text("operatingSystem", dto.OperatingSystem, value => product.OperatingSystem = value);
        Text("coolingType", dto.CoolingType, value => product.CoolingType = value);
        Text("chipset", dto.Chipset, value => product.Chipset = value);
        Nullable("fps1080p", dto.Fps1080p, value => product.Fps1080p = value);
        Nullable("fps1440p", dto.Fps1440p, value => product.Fps1440p = value);
        Nullable("fps4K", dto.Fps4K, value => product.Fps4K = value);
        Nullable("fpsOther", dto.FpsOther, value => product.FpsOther = value);
        Value("salesCount", dto.SalesCount, value => product.SalesCount = value);
        Value("isBestseller", dto.IsBestseller, value => product.IsBestseller = value);
        Value("isNew", dto.IsNew, value => product.IsNew = value);
        Text("productType", dto.ProductType, value => product.ProductType = value);
        Text("partKind", dto.PartKind, value => product.PartKind = value);
        Text("peripheralKind", dto.PeripheralKind, value => product.PeripheralKind = value);
        if (input.Creating && string.IsNullOrWhiteSpace(product.ProductType))
            product.ProductType = CatalogTaxonomy.InferType(product.PartKind, product.PeripheralKind, product.Categories);
        var category = product.Categories.FirstOrDefault();
        if (category is not null)
        {
            if (string.Equals(product.ProductType, "part", StringComparison.OrdinalIgnoreCase) && string.IsNullOrWhiteSpace(product.PartKind) && (!input.Merging || !input.Has("partKind"))) product.PartKind = category;
            if (string.Equals(product.ProductType, "peripheral", StringComparison.OrdinalIgnoreCase) && string.IsNullOrWhiteSpace(product.PeripheralKind) && (!input.Merging || !input.Has("peripheralKind"))) product.PeripheralKind = category;
        }
        ProductSpecifications.Apply(product, input);
    }

    public static string? NormalizeSku(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    // PostgreSQL's existing identity/index uses btrim(text), i.e. ASCII space, not all Unicode whitespace.
    public static string? StoredSkuIdentity(string? value) => value?.Trim(' ') is { Length: > 0 } trimmed ? trimmed : null;
}
