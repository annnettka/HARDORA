using CompZona.Api.Data;
using CompZona.Api.DTO;
using CompZona.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace CompZona.Api.Features.Catalog;

public sealed class CatalogReader(AppDbContext _db, IOptions<CatalogLimits> limits)
{
    public async Task<SearchResponse> SearchAsync(SearchRequest body, CancellationToken ct)
    {
        var page = Math.Max(1, body.page);
        var pageSize = Math.Clamp(body.pageSize, 1, 60);

        var baseQuery = _db.Products.AsNoTracking().AsQueryable();
        var filtered = CatalogFilters.Filter(baseQuery, body);
        var query = CatalogFilters.Sort(filtered, body.sort);

        var total = await query.CountAsync(ct);
        var pages = Math.Max(1, (int)Math.Ceiling(total / (double)pageSize));
        if (page > pages) page = pages;

        var skip = (page - 1) * pageSize;

        var products = await query.Skip(skip).Take(pageSize).Select(ProductDetails.SearchProjection).ToListAsync(ct);
        var items = products.Select(ProductDetails.Search).ToArray();

        var facetsOmitted = !body.includeFacets || total > limits.Value.MaxFacetProducts;
        return new SearchResponse
        {
            items = items,
            total = total,
            page = page,
            pages = pages,
            facets = facetsOmitted ? [] : await CatalogFacetFields.CountAsync(
                filtered.OrderBy(product => product.Id).Take(limits.Value.MaxFacetProducts), ct),
            facetsOmitted = facetsOmitted
        };
    }

    public async Task<CatalogPage> ListAsync(
        string? q,
        string? category,
        string? brand,
        string? tag,
        string? sort,
        string? productType,
        int page,
        int pageSize,
        bool includeTotal,
        CancellationToken ct)
    {
        var query = _db.Products.AsNoTracking().AsQueryable();

        query = CatalogFilters.ApplyProductType(query, productType);
        query = CatalogFilters.ApplyTitle(query, q);
        if (!string.IsNullOrWhiteSpace(category)) query = query.Where(p => p.Categories.Contains(category));
        if (!string.IsNullOrWhiteSpace(brand)) query = query.Where(p => p.Brands.Contains(brand));
        if (!string.IsNullOrWhiteSpace(tag)) query = query.Where(p => p.Tags.Contains(tag));
        var ordered = CatalogFilters.Sort(query, sort, CatalogReadContract.FlatList);

        int? total = includeTotal ? await query.CountAsync(ct) : null;
        if (total is { } count)
            page = Math.Min(page, Math.Max(1, (int)Math.Ceiling(count / (double)pageSize)));
        var items = await ordered.Skip((page - 1) * pageSize).Take(pageSize).Select(ProductDetails.ListProjection).ToListAsync(ct);

        return new(items, total, page, pageSize);
    }

    public async Task<ProductDetailResponse?> FindAsync(int id, bool includeVersion, CancellationToken ct)
    {
        var product = await _db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id, ct);
        return product is null ? null : ProductDetails.From(product, includeVersion);
    }

    public async Task<IReadOnlyList<ProductSearchResponse>?> SimilarAsync(int id, int limit, decimal priceDelta, CancellationToken ct)
    {
        var reference = await _db.Products.AsNoTracking().Where(product => product.Id == id)
            .Select(product => new { product.ProductType, Price = product.SalePrice ?? product.Price }).SingleOrDefaultAsync(ct);
        if (reference is null)
            return null;

        var lower = reference.Price - priceDelta;
        var upper = reference.Price + priceDelta;
        var products = await _db.Products.AsNoTracking()
            .Where(product => product.Id != id && product.ProductType == reference.ProductType &&
                (product.SalePrice ?? product.Price) >= lower && (product.SalePrice ?? product.Price) <= upper)
            .OrderBy(product => Math.Abs((product.SalePrice ?? product.Price) - reference.Price))
            .ThenBy(product => product.Id).Take(limit).Select(ProductDetails.SearchProjection).ToListAsync(ct);
        return products.Select(ProductDetails.Search).ToArray();
    }
}

public sealed record CatalogPage(IReadOnlyList<ProductListResponse> Items, int? Total, int Page, int PageSize);
