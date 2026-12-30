using CompZona.Api.Data;
using CompZona.Api.DTO;
using Microsoft.EntityFrameworkCore;

namespace CompZona.Api.Features.Catalog;

// These routes intentionally retain their old matching, paging and wire shapes.
public sealed class LegacyCatalogQueries(AppDbContext db)
{
    private static Dictionary<string, string[]?> Selections(SystemsFilter filter) => new()
    {
        ["purpose"] = filter.Purpose,
        ["promo"] = filter.Promo,
        ["installments"] = filter.Installments,
        ["ready"] = filter.Ready,
        ["resolution"] = filter.Resolution,
        ["cpuBrand"] = filter.CpuBrand,
        ["cpuModel"] = filter.CpuModel,
        ["coresThreads"] = filter.CoresThreads,
        ["gpuBrand"] = filter.GpuBrand,
        ["gpuModel"] = filter.GpuModel,
        ["ramType"] = filter.RamType,
        ["ram"] = filter.Ram,
        ["color"] = filter.Color,
        ["ssd"] = filter.Ssd,
        ["hdd"] = filter.Hdd
    };

    public bool Valid(SystemsFilter filter) => CatalogFilters.ValidPriceRange(filter.PriceFrom, filter.PriceTo) && Selections(filter).Values.All(WithinBudget);
    public bool Valid(SystemsSearchRequest request) => CatalogFilters.ValidPriceRange(request.PriceFrom, request.PriceTo) && request.Category?.Length is not > 120 &&
        request.Sort?.Length is not > 32 && (request.Filters is null || request.Filters.Count <= 32 &&
            request.Filters.All(pair => pair.Key.Length <= 48 && WithinBudget(pair.Value)));
    private static bool WithinBudget(string[]? values) => values is null ||
        values.Length <= 16 && values.All(value => value is not null && value.Length <= 150);

    public async Task<IReadOnlyList<LegacySystemProductResponse>> SystemsAsync(SystemsFilter filter, int page, int pageSize, CancellationToken ct)
    {
        var query = CatalogFilters.ApplyProductType(db.Products.AsNoTracking(), "pc", exact: true);
        query = CatalogFilters.ApplyPrice(query, new PriceDto { from = filter.PriceFrom, to = filter.PriceTo });
        query = CatalogFacetFields.ApplyLegacySystems(query, Selections(filter));
        return await CatalogFilters.Sort(query, null, CatalogReadContract.Systems)
            .Skip((page - 1) * pageSize).Take(pageSize).Select(product => new LegacySystemProductResponse(
                product.Id, product.Title, product.SalePrice ?? product.Price, product.SalePrice, product.Stock,
                string.IsNullOrWhiteSpace(product.MainImage) ? product.Images.Count > 0 ? product.Images[0] : "" : product.MainImage,
                product.Images)).ToListAsync(ct);
    }

    public async Task<SystemsSearchResponse> PeripheralsAsync(SystemsSearchRequest request, CancellationToken ct)
    {
        var query = CatalogFilters.ApplyProductType(db.Products.AsNoTracking(), "peripheral", exact: true);
        var category = request.Category?.Trim();
        if (!string.IsNullOrEmpty(category) && category != "all") query = CatalogFilters.ApplyPeripheralKind(query, category);
        query = CatalogFilters.ApplyPrice(query, new PriceDto { from = request.PriceFrom, to = request.PriceTo });
        if (request.Filters is not null && request.Filters.TryGetValue("brand", out var brands) && brands is { Length: > 0 })
            query = query.Where(product => product.Brands.Any(brand => brands.Contains(brand)));
        var total = await query.CountAsync(ct);
        var page = Math.Clamp(request.Page, 1, 10000);
        var size = Math.Clamp(request.PageSize, 1, 60);
        var items = await CatalogFilters.Sort(query, request.Sort, CatalogReadContract.Peripherals)
            .Skip((page - 1) * size).Take(size).Select(product => new ProductCardDto
            {
                Id = product.Id,
                Title = product.Title,
                Slug = "",
                ImageUrl = product.MainImage ?? "",
                Price = product.SalePrice ?? product.Price,
                OldPrice = product.SalePrice != null ? product.Price : null,
                Categories = product.Categories.ToArray(),
                Brands = product.Brands.ToArray(),
                Short = product.Short ?? ""
            }).ToListAsync(ct);
        return new SystemsSearchResponse { Items = items, Total = total, Page = page, Pages = (int)Math.Ceiling(total / (double)size) };
    }
}
