using System.Text.Json;
using CompZona.Api.DTO;

namespace CompZona.Api.Features.Catalog;

internal enum CatalogMutationMode { Create, LegacyUpdate, MergeUpdate, Workbook }

// The legacy transport remains stable. Modern merge updates retain the exact supplied field paths.
internal sealed class CatalogMutation(AdminSaveDto values, CatalogMutationMode mode, JsonElement? document = null)
{
    public AdminSaveDto Values { get; } = values;
    public CatalogMutationMode Mode { get; } = mode;
    public bool Creating => Mode == CatalogMutationMode.Create;
    public bool Merging => Mode == CatalogMutationMode.MergeUpdate;
    public bool Has(string field, string? nested = null)
    {
        if (Mode == CatalogMutationMode.Workbook) return WorkbookFields.Contains(field);
        if (document is not { ValueKind: JsonValueKind.Object } root) return false;
        var property = root.EnumerateObject().FirstOrDefault(item => item.Name.Equals(field, StringComparison.OrdinalIgnoreCase));
        if (property.Value.ValueKind == JsonValueKind.Undefined) return false;
        if (nested is null || property.Value.ValueKind == JsonValueKind.Null) return true;
        return property.Value.ValueKind == JsonValueKind.Object && property.Value.EnumerateObject()
            .Any(item => item.Name.Equals(nested, StringComparison.OrdinalIgnoreCase));
    }

    private static readonly HashSet<string> WorkbookFields = new(StringComparer.OrdinalIgnoreCase)
    { "title", "sku", "price", "salePrice", "stock", "productType", "partKind", "peripheralKind", "categories", "brands", "description" };
    public static CatalogMutation Merge(ProductMergeRequest request)
    {
        var body = request.Document;
        if (body.ValueKind != JsonValueKind.Object) throw new CatalogValidationException("Expected a product object.");
        UniqueProperties(body);
        return new(request.Fields, CatalogMutationMode.MergeUpdate, body);
    }

    private static void UniqueProperties(JsonElement node)
    {
        if (node.ValueKind != JsonValueKind.Object) return;
        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var property in node.EnumerateObject())
        {
            if (!names.Add(property.Name)) throw new CatalogValidationException("Duplicate product fields are ambiguous.");
            UniqueProperties(property.Value);
        }
    }
}

public sealed class CatalogValidationException(string message, string code = "invalid_values") : Exception(message)
{
    public string Code { get; } = code;
}
