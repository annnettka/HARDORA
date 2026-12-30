using CompZona.Api.DTO;
using CompZona.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CompZona.Api.Features.Catalog;

internal static class CatalogFilters
{
    public static IQueryable<Product> ApplyProductType(IQueryable<Product> q, string? productType, bool exact = false)
    {
        if (string.IsNullOrWhiteSpace(productType)) return q;

        var pt = productType.Trim().ToLowerInvariant();
        return exact ? q.Where(p => p.ProductType == pt) : q.Where(p => (p.ProductType ?? "").ToLower() == pt);
    }

    public static IQueryable<Product> ApplyPeripheralKind(IQueryable<Product> q, string? peripheralKind)
    {
        if (string.IsNullOrWhiteSpace(peripheralKind)) return q;

        var k = peripheralKind.Trim();
        return q.Where(p =>
            (p.PeripheralKind != null && p.PeripheralKind == k) ||
            p.Categories.Contains(k)
        );
    }

    private static IQueryable<Product> ApplyPartKind(IQueryable<Product> q, string? partKind)
    {
        if (string.IsNullOrWhiteSpace(partKind)) return q;

        var kinds = CatalogTaxonomy.PartKinds(partKind.Trim());
        return q.Where(p =>
            (p.PartKind != null && kinds.Contains(p.PartKind)) ||
            p.Categories.Any(category => kinds.Contains(category))
        );
    }

    private static IQueryable<Product> ApplyCategory(IQueryable<Product> q, string? productType, string? category)
    {
        if (string.IsNullOrWhiteSpace(category)) return q;
        var cat = category.Trim();

        var pt = (productType ?? "").Trim().ToLowerInvariant();

        if (pt == "part")
            return ApplyPartKind(q, cat);

        if (pt == "pc")
        {
            var label = CatalogTaxonomy.SystemCategory(cat);
            return label is null ? q : q.Where(product => product.Categories.Contains(label));
        }

        if (string.Equals(cat, "Вся периферія", StringComparison.OrdinalIgnoreCase))
            return q;

        return q.Where(p => p.Categories.Contains(cat));
    }

    public static IQueryable<Product> ApplyPrice(IQueryable<Product> q, PriceDto? price)
    {
        if (price is null) return q;

        if (price.from.HasValue)
            q = q.Where(p => (p.SalePrice ?? p.Price) >= price.from.Value);

        if (price.to.HasValue)
            q = q.Where(p => (p.SalePrice ?? p.Price) <= price.to.Value);

        return q;
    }

    private static IQueryable<Product> ApplySearchText(IQueryable<Product> q, string? search)
    {
        if (string.IsNullOrWhiteSpace(search)) return q;

        var pat = SearchPattern(search.Trim());

        return q.Where(p =>
            EF.Functions.ILike(p.Title, pat, "\\") ||
            EF.Functions.ILike(p.CpuModel ?? "", pat, "\\") ||
            EF.Functions.ILike(p.GpuModel ?? "", pat, "\\") ||
            EF.Functions.ILike(p.Ram ?? "", pat, "\\") ||
            EF.Functions.ILike(p.Ssd ?? "", pat, "\\") ||
            EF.Functions.ILike(p.Hdd ?? "", pat, "\\") ||
            EF.Functions.ILike(p.PartKind ?? "", pat, "\\") ||
            EF.Functions.ILike(p.PeripheralKind ?? "", pat, "\\")
        );
    }

    public static string SearchPattern(string value) =>
        "%" + value.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_") + "%";

    public static bool ValidPriceRange(decimal? from, decimal? to) =>
        (from is null || ProductPrice.IsValid(from.Value)) && (to is null || ProductPrice.IsValid(to.Value)) &&
        (from is null || to is null || from <= to);

    public static IQueryable<Product> ApplyTitle(IQueryable<Product> query, string? text) =>
        string.IsNullOrWhiteSpace(text) ? query : query.Where(product => EF.Functions.ILike(product.Title, SearchPattern(text), "\\"));

    public static IOrderedQueryable<Product> Sort(IQueryable<Product> q, string? sort, CatalogReadContract contract = CatalogReadContract.Search)
    {
        if (contract == CatalogReadContract.Systems)
            return q.OrderByDescending(p => p.CreatedAt).ThenByDescending(p => p.Id);
        var key = contract == CatalogReadContract.FlatList ? sort?.ToLowerInvariant() : sort;
        var ordered = key switch
        {
            "price_asc" when contract == CatalogReadContract.FlatList => q.OrderBy(p => p.SalePrice ?? p.Price).ThenByDescending(p => p.CreatedAt),
            "price_desc" when contract == CatalogReadContract.FlatList => q.OrderByDescending(p => p.SalePrice ?? p.Price).ThenByDescending(p => p.CreatedAt),
            "price_asc" => q.OrderBy(p => p.SalePrice ?? p.Price),
            "price_desc" => q.OrderByDescending(p => p.SalePrice ?? p.Price),
            "new_desc" => q.OrderByDescending(p => p.CreatedAt),
            _ when contract == CatalogReadContract.FlatList => q.OrderByDescending(p => p.CreatedAt),
            _ when contract == CatalogReadContract.Peripherals => q.OrderByDescending(p => p.SalesCount).ThenByDescending(p => p.CreatedAt),
            _ => q.OrderByDescending(p => p.IsBestseller)
                  .ThenByDescending(p => p.SalesCount)
                  .ThenByDescending(p => p.CreatedAt),
        };
        return contract == CatalogReadContract.FlatList ? ordered.ThenByDescending(p => p.Id) : ordered.ThenBy(p => p.Id);
    }

    public static IQueryable<Product> Filter(IQueryable<Product> baseQuery, SearchRequest body)
    {
        var q = baseQuery;

        q = ApplyProductType(q, body.productType);
        q = ApplyPeripheralKind(q, body.peripheralKind);
        q = ApplyPartKind(q, body.partKind);
        q = ApplyCategory(q, body.productType, body.category);
        q = ApplyPrice(q, body.price);
        q = CatalogFacetFields.Apply(q, body.filters);
        q = ApplySearchText(q, body.search);

        return q;
    }
}

internal enum CatalogReadContract { Search, FlatList, Systems, Peripherals }
