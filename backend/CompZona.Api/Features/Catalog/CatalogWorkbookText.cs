namespace CompZona.Api.Features.Catalog;

internal static class CatalogWorkbookText
{
    public static string Clean(string? value, int maxLen = 32000)
    {
        if (string.IsNullOrEmpty(value))
            return string.Empty;

        value = value.Replace("\0", "").Trim();

        if (value.Length <= maxLen)
            return value;

        return value.Substring(0, maxLen);
    }
}
