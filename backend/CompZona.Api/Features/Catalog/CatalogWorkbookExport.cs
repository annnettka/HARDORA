using ClosedXML.Excel;
using CompZona.Api.Data;
using CompZona.Api.DTO;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace CompZona.Api.Features.Catalog;

public sealed class CatalogWorkbookExport(AppDbContext _db, IOptions<CatalogLimits> limits)
{
    public async Task<byte[]?> ExportAsync(ExportProductsExcelDto? filter, CancellationToken ct)
    {
        filter ??= new ExportProductsExcelDto();

        var query = _db.Products
            .AsNoTracking()
            .OrderByDescending(p => p.CreatedAt)
            .AsQueryable();

        var hasAnyFilter = filter.Pc || filter.Peripheral || filter.Parts;

        if (hasAnyFilter)
        {
            query = query.Where(p =>
                (filter.Pc && p.ProductType == "pc") ||
                (filter.Peripheral && p.ProductType == "peripheral") ||
                (filter.Parts && p.ProductType == "part"));
        }

        var products = await query.OrderByDescending(product => product.CreatedAt).ThenByDescending(product => product.Id)
            .Take(limits.Value.MaxWorkbookRows + 1).Select(product => new
            {
                product.Id,
                product.Sku,
                product.Title,
                product.Price,
                product.SalePrice,
                product.Stock,
                product.ProductType,
                product.PartKind,
                product.PeripheralKind,
                product.Categories,
                product.Brands,
                product.Description
            }).ToListAsync(ct);
        if (products.Count > limits.Value.MaxWorkbookRows)
            return null;

        using var workbook = new XLWorkbook();
        var ws = workbook.Worksheets.Add("Products");

        for (var column = 0; column < CatalogWorkbookFormat.Headers.Length; column++)
            ws.Cell(1, column + 1).Value = CatalogWorkbookFormat.Headers[column];

        var headerRange = ws.Range(1, 1, 1, 12);
        headerRange.Style.Font.Bold = true;
        headerRange.Style.Fill.BackgroundColor = XLColor.FromHtml("#EDE9FE");

        for (int i = 0; i < products.Count; i++)
        {
            var p = products[i];
            var row = i + 2;

            ws.Cell(row, 1).Value = p.Id;
            ws.Cell(row, 2).Value = CatalogWorkbookText.Clean(p.Sku);
            ws.Cell(row, 3).Value = CatalogWorkbookText.Clean(p.Title);
            ws.Cell(row, 4).Value = p.Price;
            ws.Cell(row, 5).Value = p.SalePrice;
            ws.Cell(row, 6).Value = CatalogWorkbookText.Clean(p.Stock);
            ws.Cell(row, 7).Value = CatalogWorkbookText.Clean(p.ProductType);
            ws.Cell(row, 8).Value = CatalogWorkbookText.Clean(p.PartKind);
            ws.Cell(row, 9).Value = CatalogWorkbookText.Clean(p.PeripheralKind);
            ws.Cell(row, 10).Value = CatalogWorkbookText.Clean(string.Join(", ", p.Categories ?? new List<string>()));
            ws.Cell(row, 11).Value = CatalogWorkbookText.Clean(string.Join(", ", p.Brands ?? new List<string>()));
            ws.Cell(row, 12).Value = CatalogWorkbookText.Clean(p.Description, 32000);
        }

        ws.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        stream.Position = 0;

        return stream.ToArray();
    }

}
