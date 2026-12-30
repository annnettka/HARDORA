using CompZona.Api.DTO;
using CompZona.Api.Features.Catalog;
using CompZona.Api.Models;

namespace CompZona.Api.Features.Carts;

internal static class BuildCompatibility
{
    private static readonly string[] Required = ["cpu", "mobo", "ram", "psu", "case"];

    public static string? Validate(IEnumerable<AddToCartDto> items, IReadOnlyDictionary<int, Product> products)
    {
        var parts = new Dictionary<string, Product>(StringComparer.Ordinal);
        foreach (var item in items)
        {
            var product = products[item.ProductId];
            var slot = CatalogTaxonomy.PartSlot(product.PartKind) ??
                product.Categories.Select(CatalogTaxonomy.PartSlot).FirstOrDefault(value => value is not null);
            if (item.Qty != 1 || !string.Equals(product.ProductType, "part", StringComparison.OrdinalIgnoreCase) ||
                slot is null || !parts.TryAdd(slot, product))
                return "Збірка містить неприпустимі або повторні комплектуючі.";
        }

        if (Required.Any(slot => !parts.ContainsKey(slot)))
            return "Додайте всі обов'язкові комплектуючі.";
        if (Different(parts["cpu"].CpuSocket, parts["mobo"].MotherboardSocket))
            return "Сокети процесора та материнської плати не збігаються.";
        var board = NormalizeFormFactor(parts["mobo"].MotherboardFormFactor);
        var supported = parts["case"].CaseMbFormFactor?.Split(['/', ',', ';'], StringSplitOptions.RemoveEmptyEntries)
            .Select(NormalizeFormFactor).ToArray();
        if (board is not null && supported is { Length: > 0 } &&
            supported.All(value => value is not null) && !supported.Contains(board))
            return "Формфактор материнської плати не підтримується корпусом.";
        return null;
    }

    private static string? NormalizeFormFactor(string? value) =>
        value?.Trim().Replace("-", "").Replace(" ", "").ToLowerInvariant() switch
        {
            "atx" => "atx",
            "eatx" => "eatx",
            "matx" or "microatx" => "microatx",
            "mitx" or "miniitx" => "miniitx",
            _ => null
        };

    private static bool Different(string? left, string? right) =>
        !string.IsNullOrWhiteSpace(left) && !string.IsNullOrWhiteSpace(right) &&
        !string.Equals(left.Trim(), right.Trim(), StringComparison.OrdinalIgnoreCase);
}
