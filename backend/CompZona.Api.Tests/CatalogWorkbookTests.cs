using System.Data.Common;
using System.IO.Compression;
using System.Net;
using System.Net.Http.Json;
using ClosedXML.Excel;
using CompZona.Api.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Xunit;

namespace CompZona.Api.Tests;

public sealed partial class ApiContractTests
{
    [PostgresFact]
    public async Task CatalogWorkbookCreatesAndUpdatesWithSharedRulesAndPreservesNonInterchangeData()
    {
        await using var test = await StartMigratedAsync();
        test.UseToken((await test.LoginAsync()).GetProperty("token").GetString());
        var original = await ReadAsync(await test.Client.PostAsJsonAsync("/api/products", new
        {
            title = "Before import",
            price = 100,
            salePrice = 120,
            sku = "EXISTING",
            stock = "In stock",
            productType = "part",
            partKind = "cpu",
            tags = new[] { "preserve" },
            images = new[] { "/images/existing.png" },
            mainImage = "/images/main.png",
            cpu = new { socket = "AM5" }
        }));
        var id = original.GetProperty("id").GetInt32();
        using var response = await CatalogUploadAsync(test, CatalogWorkbook(
            [id.ToString(), "EXISTING", "After import", "69,95", "", "", "part", "cpu", "", "Процесори", "AMD", "Imported"],
            ["", "NEW", "New workbook product", "12,50", "0", "003", "", "cpu", "", "Процесори", "AMD", "New description"]));
        var result = await ReadAsync(response);
        Assert.Equal(1, result.GetProperty("created").GetInt32());
        Assert.Equal(1, result.GetProperty("updated").GetInt32());
        var updated = await ReadAsync(await test.Client.GetAsync($"/api/products/{id}"));
        Assert.Equal(69.95m, updated.GetProperty("price").GetDecimal());
        Assert.Equal(System.Text.Json.JsonValueKind.Null, updated.GetProperty("salePrice").ValueKind);
        Assert.Equal("0", updated.GetProperty("stock").GetString());
        Assert.Equal("preserve", Assert.Single(updated.GetProperty("tags").EnumerateArray()).GetString());
        Assert.Equal("/images/main.png", updated.GetProperty("mainImage").GetString());
        Assert.Equal("AM5", updated.GetProperty("cpu").GetProperty("socket").GetString());
        using var exported = await test.Client.PostAsJsonAsync("/api/products/export-excel", new { parts = true });
        Assert.Equal(HttpStatusCode.OK, exported.StatusCode);
        using var workbook = new XLWorkbook(new MemoryStream(await exported.Content.ReadAsByteArrayAsync()));
        var sheet = workbook.Worksheet("Products");
        Assert.Equal(new[] { "Id", "Sku", "Title", "Price", "SalePrice", "Stock", "ProductType", "PartKind", "PeripheralKind", "Categories", "Brands", "Description" },
            Enumerable.Range(1, 12).Select(column => sheet.Cell(1, column).GetString()));
        Assert.Equal(12, sheet.LastColumnUsed()!.ColumnNumber());
        Assert.Equal(3, sheet.RowsUsed().Count());
        var added = sheet.RowsUsed().Single(row => row.Cell(2).GetString() == "NEW");
        Assert.Equal(12.50m, added.Cell(4).GetValue<decimal>());
        Assert.Equal(0m, added.Cell(5).GetValue<decimal>());
        Assert.Equal("3", added.Cell(6).GetString());
        Assert.Equal("part", added.Cell(7).GetString());
    }

    [PostgresFact]
    public async Task CatalogWorkbookRejectsMalformedInvalidAndOversizedImportsAtomically()
    {
        await using var test = await StartMigratedAsync("--CatalogLimits:MaxWorkbookRows=2");
        var valid = new[] { "", "VALID", "Valid", "10", "", "1", "pc" };
        Assert.Equal(HttpStatusCode.Unauthorized, (await CatalogUploadAsync(test, CatalogWorkbook(valid))).StatusCode);
        test.UseToken((await test.LoginAsync()).GetProperty("token").GetString());
        foreach (var invalid in new[]
        {
            new[] { "", "BAD", "", "10" }, new[] { "", "BAD", "Invalid", "NaN" },
            new[] { "", "BAD", "Invalid", "-1" }, new[] { "", "BAD", "Invalid", "10", "100000001" },
            new[] { "", "BAD", "Invalid", "10", "", "-1" }, new[] { "", "BAD", "Invalid", "10", "", "1", "unknown" },
            new[] { "", "VALID", "Duplicate", "10" }, new[] { "-1", "BAD", "Invalid ID", "10" }
        }) Assert.Equal(HttpStatusCode.BadRequest, (await CatalogUploadAsync(test, CatalogWorkbook(valid, invalid))).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await CatalogUploadAsync(test, CatalogWorkbook(valid, ["", "TWO", "Two", "2"], ["", "THREE", "Three", "3"]))).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await CatalogUploadAsync(test, [1, 2, 3, 4])).StatusCode);
        using var zip = new MemoryStream();
        using (var archive = new ZipArchive(zip, ZipArchiveMode.Create, leaveOpen: true))
        { using var writer = new StreamWriter(archive.CreateEntry("xl/workbook.xml").Open()); writer.Write("<invalid>"); }
        Assert.Equal(HttpStatusCode.BadRequest, (await CatalogUploadAsync(test, zip.ToArray())).StatusCode);
        Assert.Equal(HttpStatusCode.RequestEntityTooLarge, (await CatalogUploadAsync(test, new byte[8 * 1024 * 1024 + 1])).StatusCode);
        await using var scope = test.App.Services.CreateAsyncScope();
        Assert.Empty(await scope.ServiceProvider.GetRequiredService<AppDbContext>().Products.ToListAsync());
    }

    [PostgresFact]
    public async Task CatalogWorkbookExportIsBoundedAndImportConflictsRollBackEveryRow()
    {
        var connection = await CreateDatabaseAsync();
        var gate = new CatalogReadGate();
        await using var test = await TestHost.StartAsync(connection, configure: services =>
        {
            services.RemoveAll<DbContextOptions<AppDbContext>>();
            services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connection).AddInterceptors(gate));
        }, settings: ["--CatalogLimits:MaxWorkbookRows=2"]);
        await using var scope = test.App.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Database.MigrateAsync();
        test.UseToken((await test.LoginAsync()).GetProperty("token").GetString());
        var id = await CreateProductAsync(test, new { title = "Concurrent", price = 100, sku = "CONCURRENT", productType = "pc" });
        gate.Arm();
        using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        using var releaseOnTimeout = deadline.Token.Register(() => gate.Release.TrySetResult());
        var import = CatalogUploadAsync(test, CatalogWorkbook([id.ToString(), "CONCURRENT", "Stale file", "1", "", "1", "pc"],
            ["", "NO-PARTIAL", "Must roll back", "1", "", "1", "pc"]));
        await gate.Entered.Task.WaitAsync(deadline.Token);
        await db.Products.Where(product => product.Id == id).ExecuteUpdateAsync(update => update.SetProperty(product => product.Title, "External edit"));
        gate.Release.TrySetResult();
        Assert.Equal(HttpStatusCode.Conflict, (await import.WaitAsync(deadline.Token)).StatusCode);
        Assert.Equal("External edit", await db.Products.Where(product => product.Id == id).Select(product => product.Title).SingleAsync());
        Assert.Equal(100m, await db.Products.Where(product => product.Id == id).Select(product => product.Price).SingleAsync());
        Assert.Equal(1, await db.Products.CountAsync());
        await CreateProductAsync(test, new { title = "Second", price = 1, productType = "pc" });
        await CreateProductAsync(test, new { title = "Third", price = 1, productType = "pc" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, (await test.Client.PostAsJsonAsync("/api/products/export-excel", new { })).StatusCode);
    }

    private static byte[] CatalogWorkbook(params string[][] rows)
    {
        using var workbook = new XLWorkbook();
        var sheet = workbook.Worksheets.Add("Products");
        sheet.Cell(1, 1).Value = "Id";
        for (var index = 0; index < rows.Length; index++)
            for (var column = 0; column < rows[index].Length; column++) sheet.Cell(index + 2, column + 1).Value = rows[index][column];
        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }

    private static async Task<HttpResponseMessage> CatalogUploadAsync(TestHost test, byte[] data)
    {
        using var form = new MultipartFormDataContent();
        form.Add(new ByteArrayContent(data), "file", "products.xlsx");
        return await test.Client.PostAsync("/api/products/import-excel", form);
    }

    private sealed class CatalogReadGate : DbCommandInterceptor
    {
        private int armed;
        public TaskCompletionSource Entered { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public TaskCompletionSource Release { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public void Arm() => Volatile.Write(ref armed, 1);
        public override async ValueTask<DbDataReader> ReaderExecutedAsync(DbCommand command, CommandExecutedEventData eventData, DbDataReader result,
            CancellationToken cancellationToken = default)
        {
            if (command.CommandText.Contains("FROM \"Products\"") && Interlocked.Exchange(ref armed, 0) == 1)
            {
                Entered.TrySetResult();
                await Release.Task.WaitAsync(cancellationToken);
            }
            return result;
        }
    }
}
