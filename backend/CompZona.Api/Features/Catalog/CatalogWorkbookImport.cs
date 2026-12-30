using CompZona.Api.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace CompZona.Api.Features.Catalog;

public sealed class CatalogWorkbookImport(AppDbContext db, IOptions<CatalogLimits> limits, CatalogWriter writer)
{
    public async Task<object> ImportAsync(Stream stream, CancellationToken ct)
    {
        var rows = CatalogWorkbookRows.Read(stream, limits.Value.MaxWorkbookRows, ct);
        var ids = rows.Where(row => row.Id.HasValue).Select(row => row.Id!.Value).ToArray();
        var skus = rows.Select(row => row.Values.Sku).OfType<string>().ToArray();
        var existing = await db.Products.Where(product => ids.Contains(product.Id) || product.Sku != null && skus.Contains(product.Sku.Trim()))
            .OrderBy(product => product.Id).ToListAsync(ct);
        var byId = existing.ToDictionary(product => product.Id);
        var bySku = existing.Where(product => !string.IsNullOrEmpty(product.Sku)).ToLookup(product => product.Sku!.Trim(), StringComparer.Ordinal);
        var changed = new HashSet<int>();
        var created = 0;
        foreach (var row in rows)
        {
            ct.ThrowIfCancellationRequested();
            var product = row.Id is { } id ? byId.GetValueOrDefault(id) : null;
            var matches = row.Values.Sku is { } sku ? bySku[sku].Take(2).ToArray() : [];
            if (matches.Length > 1 || matches.Length == 1 && product is not null && product.Id != matches[0].Id)
                throw new CatalogWorkbookRowException(row.Number, "Ідентифікатор та артикул не визначають один товар.");
            product ??= matches.SingleOrDefault();
            if (product is not null && !changed.Add(product.Id))
                throw new CatalogWorkbookRowException(row.Number, "Товар присутній у файлі декілька разів.");
            if (product is null) created++;
            try { await writer.StageAsync(new CatalogMutation(row.Values, CatalogMutationMode.Workbook), product, ct); }
            catch (CatalogValidationException invalid) when (invalid.Code != "duplicate_identity")
            { throw new CatalogWorkbookRowException(row.Number, invalid.Message); }
        }
        // One transaction protects the entire import; tracked versions detect writes racing the read above.
        await db.SaveChangesAsync(ct);
        return new { ok = true, imported = rows.Count, created, updated = rows.Count - created };
    }
}
