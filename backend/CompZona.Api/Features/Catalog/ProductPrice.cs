namespace CompZona.Api.Features.Catalog;

internal static class ProductPrice
{
    public const decimal Maximum = 100_000_000m;

    public static bool IsValid(decimal price) => price is >= 0 and <= Maximum;
}
