using System.IO.Compression;
using ClosedXML.Excel;

namespace CompZona.Api.Features.Catalog;

public static class CatalogWorkbookFormat
{
    public const int MaxBytes = 8 * 1024 * 1024;
    public const int MaxExpandedBytes = 64 * 1024 * 1024;
    internal static readonly string[] Headers =
        ["Id", "Sku", "Title", "Price", "SalePrice", "Stock", "ProductType", "PartKind", "PeripheralKind", "Categories", "Brands", "Description"];

    internal static XLWorkbook Open(Stream stream)
    {
        try
        {
            using (var archive = new ZipArchive(stream, ZipArchiveMode.Read, leaveOpen: true))
            {
                if (archive.GetEntry("xl/workbook.xml") is null || archive.GetEntry("[Content_Types].xml") is null ||
                    archive.GetEntry("_rels/.rels") is null || archive.Entries.Count > 4096 ||
                    archive.Entries.Sum(entry => (decimal)entry.Length) > MaxExpandedBytes)
                    throw new InvalidDataException("Invalid or oversized workbook.");
            }
            stream.Position = 0;
            var workbook = new XLWorkbook(stream);
            if (workbook.Worksheets.Count > 0) return workbook;
            workbook.Dispose();
            throw new InvalidDataException("Workbook has no worksheet.");
        }
        // ClosedXML 0.105 can throw NullReferenceException for malformed package relationships.
        // Normalize it only at this decoder boundary; persistence/application exceptions are outside it.
        catch (Exception error) when (error is ArgumentException or FormatException or KeyNotFoundException or NullReferenceException)
        {
            throw new InvalidDataException("Invalid workbook structure.");
        }
    }
}

public sealed class CatalogWorkbookRowException(int row, string reason) : Exception($"Рядок {row}: {reason}");
