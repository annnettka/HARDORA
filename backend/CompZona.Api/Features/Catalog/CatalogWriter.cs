using CompZona.Api.Data;
using CompZona.Api.DTO;
using CompZona.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CompZona.Api.Features.Catalog;

public sealed class CatalogWriter(AppDbContext db)
{
    public async Task<ProductDetailResponse> CreateAsync(AdminSaveDto dto, CancellationToken ct)
    {
        var input = new CatalogMutation(dto, CatalogMutationMode.Create);
        var product = await StageAsync(input, null, ct);
        await db.SaveChangesAsync(ct);
        return ProductDetails.From(product);
    }

    public async Task<ProductDetailResponse?> UpdateAsync(int id, AdminSaveDto dto, CancellationToken ct)
    {
        try { return await UpdateAsync(id, new CatalogMutation(dto, CatalogMutationMode.LegacyUpdate), ct); }
        catch (DbUpdateConcurrencyException)
        { throw new CatalogValidationException("Product was modified by another user.", "legacy_stale_version"); }
    }

    public Task<ProductDetailResponse?> MergeAsync(int id, ProductMergeRequest body, CancellationToken ct) =>
        UpdateAsync(id, CatalogMutation.Merge(body), ct);

    private async Task<ProductDetailResponse?> UpdateAsync(int id, CatalogMutation input, CancellationToken ct)
    {
        CatalogMutationValidation.Input(input);
        var product = await db.Products.SingleOrDefaultAsync(item => item.Id == id, ct);
        if (product is null) return null;
        if (input.Merging && !product.RowVersion.SequenceEqual(input.Values.RowVersion!))
            throw new CatalogValidationException("Дані вже змінено. Оновіть сторінку.", "stale_version");
        if (input.Values.RowVersion is { } version)
            db.Entry(product).Property(item => item.RowVersion).OriginalValue = version;
        await StageAsync(input, product, ct);
        await db.SaveChangesAsync(ct);
        return ProductDetails.From(product);
    }

    internal async Task<Product> StageAsync(CatalogMutation input, Product? existing, CancellationToken ct)
    {
        CatalogMutationValidation.Input(input);
        var previousSku = existing?.Sku;
        var product = existing ?? ProductMutationFields.Create(new CatalogMutation(input.Values, CatalogMutationMode.Create));
        if (existing is not null) ProductMutationFields.Apply(product, input);
        if (input.Mode == CatalogMutationMode.Workbook)
        {
            // Positional interchange historically clears these nullable kind columns with blank cells.
            product.PartKind = input.Values.PartKind;
            product.PeripheralKind = input.Values.PeripheralKind;
        }
        CatalogMutationValidation.Product(product, input);
        var sameIdentity = existing is not null && string.Equals(ProductMutationFields.StoredSkuIdentity(previousSku),
            ProductMutationFields.StoredSkuIdentity(product.Sku), StringComparison.Ordinal);
        // Preserve raw historical SKU text when its identity is unchanged. The existing trigger grandfathers exact old values.
        if (sameIdentity)
        {
            // Explicit null still clears a historical blank SKU.
            if (product.Sku is not null) product.Sku = previousSku;
        }
        else
            await EnsureSkuAvailableAsync(product, ct);
        if (existing is null) db.Products.Add(product);
        return product;
    }

    private async Task EnsureSkuAvailableAsync(Product product, CancellationToken ct)
    {
        if (product.Sku is { } sku && await db.Products.AsNoTracking()
            .AnyAsync(other => other.Id != product.Id && other.Sku != null && other.Sku.Trim() == sku, ct))
            throw new CatalogValidationException("Артикул або товар у кошику вже існує.", "duplicate_identity");
        // The existing database trigger/index remains the concurrency backstop, including workbook writes.
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct, byte[]? expectedVersion = null)
    {
        var product = await db.Products.FindAsync([id], ct);
        if (product is null) return false;
        if (expectedVersion is not null && !product.RowVersion.SequenceEqual(expectedVersion))
            throw new CatalogValidationException("Дані вже змінено. Оновіть сторінку.", "stale_version");
        db.Products.Remove(product);
        await db.SaveChangesAsync(ct);
        return true;
    }
}
