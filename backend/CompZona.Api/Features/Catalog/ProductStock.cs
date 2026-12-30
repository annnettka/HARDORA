using System.Globalization;
using CompZona.Api.Data;
using CompZona.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CompZona.Api.Features.Catalog;

internal static class ProductStock
{
    public const int MaxLineQuantity = 1000;

    public static int? Quantity(string? stock) =>
        int.TryParse(stock, NumberStyles.Integer, CultureInfo.InvariantCulture, out var quantity)
            ? Math.Max(0, quantity)
            : null;

    public static bool IsLegacyAvailable(string? stock) =>
        stock?.Trim().ToLowerInvariant() is "in stock" or "in_stock" or "instock" or "в наявності";

    public static bool Allows(string? stock, int quantity) =>
        Quantity(stock) is { } available ? available >= quantity : IsLegacyAvailable(stock);

    public static void SetQuantity(Product product, int quantity) =>
        product.Stock = quantity.ToString(CultureInfo.InvariantCulture);

    public static async Task<Dictionary<int, Product>> LockAsync(AppDbContext db, int[] ids, CancellationToken ct)
    {
        // Inventory writers acquire product locks in the same order.
        var products = await db.Products.FromSqlInterpolated(
            $"""SELECT * FROM "Products" WHERE "Id" = ANY({ids}) ORDER BY "Id" FOR UPDATE""").ToListAsync(ct);
        return products.ToDictionary(product => product.Id);
    }
}
