using System.Globalization;
using System.Numerics;
using CompZona.Api.Models;

namespace CompZona.Api.Features.Catalog;

internal static class CatalogMutationValidation
{
    public static void Input(CatalogMutation input)
    {
        var dto = input.Values;
        if (dto.Price is { } price && !ProductPrice.IsValid(price) || dto.SalePrice is { } sale && !ProductPrice.IsValid(sale))
            throw new CatalogValidationException("Некоректна ціна.");
        if (input.Merging)
        {
            if (dto.RowVersion is not { Length: > 0 }) throw new CatalogValidationException("A current rowVersion is required.", "version_required");
            if (input.Has("price") && dto.Price is null || input.Has("stock") && dto.Stock is null ||
                input.Has("title") && string.IsNullOrWhiteSpace(dto.Title) || input.Has("productType") && string.IsNullOrWhiteSpace(dto.ProductType) ||
                input.Has("salesCount") && dto.SalesCount is null || input.Has("isNew") && dto.IsNew is null || input.Has("isBestseller") && dto.IsBestseller is null)
                throw new CatalogValidationException("A required product field cannot be cleared.");
        }
        if (dto.Sku?.Contains('\0') == true || dto.Sku?.Length > 120 || dto.Title?.Length > 400 || dto.Stock?.Length > 100 ||
            new[] { dto.Images, dto.Categories, dto.Brands, dto.Tags }.Any(list => list?.Any(item => item is null) == true))
            throw new CatalogValidationException("Invalid product text or collection.");
    }

    public static void Product(Product product, CatalogMutation input)
    {
        if ((input.Creating || input.Values.Title is not null || input.Has("title")) && string.IsNullOrWhiteSpace(product.Title))
            throw new CatalogValidationException("Назва товару обов'язкова.");
        if ((input.Creating || input.Values.ProductType is not null || input.Has("productType")) &&
            product.ProductType?.Trim().ToLowerInvariant() is not ("pc" or "part" or "peripheral"))
            throw new CatalogValidationException("Невідомий тип товару.");
        var stock = product.Stock.Trim();
        var digits = stock.StartsWith('+') || stock.StartsWith('-') ? stock[1..] : stock;
        if (digits.Length > 0 && digits.All(char.IsAsciiDigit) &&
            (!BigInteger.TryParse(stock, NumberStyles.Integer, CultureInfo.InvariantCulture, out var quantity) || quantity < 0 || quantity > int.MaxValue || stock.Length > 10))
            throw new CatalogValidationException("Некоректний числовий залишок.");
    }
}
