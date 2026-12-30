using System.Globalization;
using CompZona.Api.DTO;

namespace CompZona.Api.Features.Catalog;

internal sealed record CatalogWorkbookRow(int Number, int? Id, AdminSaveDto Values);

internal static class CatalogWorkbookRows
{
    public static IReadOnlyList<CatalogWorkbookRow> Read(Stream stream, int maximum, CancellationToken ct)
    {
        using var workbook = CatalogWorkbookFormat.Open(stream);
        var used = workbook.Worksheet(1).RowsUsed().Skip(1).Take(maximum + 1).ToList();
        if (used.Count > maximum) throw new InvalidDataException("Workbook contains too many product rows.");
        var ids = new HashSet<int>();
        var skus = new HashSet<string>(StringComparer.Ordinal);
        var rows = new List<CatalogWorkbookRow>();
        foreach (var row in used)
        {
            ct.ThrowIfCancellationRequested();
            string Cell(int column) => row.Cell(column).GetString().Trim();
            var idText = Cell(1);
            int? id = null;
            if (idText.Length > 0)
            {
                if (!int.TryParse(idText, out var parsed) || parsed <= 0 || !ids.Add(parsed))
                    throw new CatalogWorkbookRowException(row.RowNumber(), "Некоректний або повторний ідентифікатор.");
                id = parsed;
            }
            var sku = ProductMutationFields.NormalizeSku(CatalogWorkbookText.Clean(Cell(2), 200));
            if (sku?.Length > 120 || sku is not null && !skus.Add(sku))
                throw new CatalogWorkbookRowException(row.RowNumber(), "Повторний або задовгий артикул.");
            var title = Cell(3);
            if (title.Length is 0 or > 400)
                throw new CatalogWorkbookRowException(row.RowNumber(), "Назва обов'язкова і має містити до 400 символів.");
            var categories = Csv(Cell(10));
            var kind = Cell(8); var peripheral = Cell(9); var type = Cell(7).ToLowerInvariant();
            if (type.Length == 0) type = CatalogTaxonomy.InferType(kind, peripheral, categories);
            if (type == "part" && kind.Length == 0) kind = categories.FirstOrDefault() ?? "";
            if (type == "peripheral" && peripheral.Length == 0) peripheral = categories.FirstOrDefault() ?? "";
            var stock = Cell(6);
            if (int.TryParse(stock, out var quantity)) stock = quantity.ToString(CultureInfo.InvariantCulture);
            else if (stock.Length == 0) stock = "0";
            var sale = Cell(5);
            var values = new AdminSaveDto
            {
                Title = CatalogWorkbookText.Clean(title, 500),
                Sku = sku,
                Price = Price(Cell(4), row.RowNumber()),
                SalePrice = sale.Length == 0 ? null : Price(sale, row.RowNumber()),
                Stock = stock,
                ProductType = type,
                PartKind = kind.Length == 0 ? null : CatalogWorkbookText.Clean(kind, 200),
                PeripheralKind = peripheral.Length == 0 ? null : CatalogWorkbookText.Clean(peripheral, 200),
                Categories = categories,
                Brands = Csv(Cell(11)),
                Description = CatalogWorkbookText.Clean(Cell(12), 32000)
            };
            rows.Add(new(row.RowNumber(), id, values));
        }
        return rows;
    }

    private static List<string> Csv(string value) => value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
        .Distinct(StringComparer.OrdinalIgnoreCase).Select(item => CatalogWorkbookText.Clean(item, 200)).ToList();

    private static decimal Price(string text, int row)
    {
        var normalized = text.Replace(" ", "").Replace("\u00a0", "").Replace(',', '.');
        if (!decimal.TryParse(normalized, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var value) ||
            !ProductPrice.IsValid(value)) throw new CatalogWorkbookRowException(row, "Некоректна ціна.");
        return value;
    }
}
