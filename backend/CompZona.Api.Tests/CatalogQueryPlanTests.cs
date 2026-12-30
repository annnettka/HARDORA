using System.Collections.Concurrent;
using System.Data.Common;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using CompZona.Api.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Npgsql;
using Xunit;

namespace CompZona.Api.Tests;

public sealed partial class ApiContractTests
{
    [PostgresFact]
    public async Task CatalogRealHttpQueriesRemainParameterizedBoundedAndHaveMeasuredPostgresPlans()
    {
        var connection = await CreateDatabaseAsync();
        var capture = new CatalogCommandCapture();
        await using var test = await TestHost.StartAsync(connection, configure: services =>
        {
            services.RemoveAll<DbContextOptions<AppDbContext>>();
            services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connection).AddInterceptors(capture));
        });
        await using var scope = test.App.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Database.MigrateAsync();
        Assert.False(db.Database.HasPendingModelChanges());
        await db.Database.ExecuteSqlRawAsync("""
            INSERT INTO "Products" ("Title", "Price", "Stock", "Sku", "ProductType", "PartKind", "CreatedAt",
                "Categories", "Brands", "Tags", "Images", "MainImage", "Description", "CpuBrand", "CpuSocket")
            SELECT 'Plan item ' || n, (n % 1000) + 1, '3', 'PLAN-' || n,
                CASE WHEN n % 5 = 0 THEN 'pc' ELSE 'part' END,
                CASE WHEN n % 5 = 0 THEN NULL ELSE 'cpu' END,
                now() - n * interval '1 minute',
                CASE WHEN n % 5 = 0 THEN ARRAY['Ігрові ПК'] ELSE ARRAY['Процесори'] END,
                ARRAY['AMD'], ARRAY[]::text[], ARRAY[]::text[], '', repeat('synthetic description ', 100), 'AMD', 'AM5'
            FROM generate_series(1, 3000) AS n;
            ANALYZE "Products";
            """);
        capture.Commands.Clear();
        var search = await ReadAsync(await test.Client.PostAsJsonAsync("/api/products/search", new
        {
            productType = "part",
            partKind = "cpu",
            search = "Plan item",
            sort = "price_asc",
            page = 2,
            pageSize = 60,
            price = new { from = 10, to = 900 },
            filters = new { socket = new[] { "AM5" }, brand = new[] { "AMD" } },
            includeFacets = false
        }));
        Assert.Equal(60, search.GetProperty("items").GetArrayLength());
        Assert.Equal(2, search.GetProperty("page").GetInt32());
        Assert.True(search.GetProperty("facetsOmitted").GetBoolean());
        var query = Assert.Single(capture.Commands);
        Assert.Contains("LIMIT", query.Sql);
        Assert.Contains("OFFSET", query.Sql);
        Assert.DoesNotContain("Plan item", query.Sql);
        Assert.DoesNotContain("AM5", query.Sql);
        Assert.DoesNotContain("\"Description\"", query.Sql);
        Assert.DoesNotContain("\"RowVersion\"", query.Sql);
        Assert.True(query.Parameters.Length >= 5);
        await RecordCatalogPlanAsync(connection, "search", query);

        capture.Commands.Clear();
        test.UseToken((await test.LoginAsync()).GetProperty("token").GetString());
        using var export = await test.Client.PostAsJsonAsync("/api/products/export-excel", new { pc = true });
        Assert.Equal(HttpStatusCode.OK, export.StatusCode);
        var exportQuery = Assert.Single(capture.Commands);
        Assert.Contains("LIMIT", exportQuery.Sql);
        Assert.Contains("\"Description\"", exportQuery.Sql);
        Assert.DoesNotContain("\"CpuSocket\"", exportQuery.Sql);
        Assert.DoesNotContain("\"RowVersion\"", exportQuery.Sql);
        await RecordCatalogPlanAsync(connection, "export", exportQuery);
    }

    private static async Task RecordCatalogPlanAsync(string connectionString, string name, CatalogCapturedCommand source)
    {
        await using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync();
        await using var command = new NpgsqlCommand("EXPLAIN (ANALYZE, BUFFERS, FORMAT JSON) " + source.Sql, connection);
        foreach (var parameter in source.Parameters) command.Parameters.Add((NpgsqlParameter)parameter.Clone());
        var json = (string)(await command.ExecuteScalarAsync())!;
        using var parsed = JsonDocument.Parse(json);
        Assert.True(parsed.RootElement[0].GetProperty("Execution Time").GetDouble() >= 0);
        var output = Environment.GetEnvironmentVariable("COMPZONA_CATALOG_PLAN_OUTPUT");
        if (!string.IsNullOrWhiteSpace(output))
        {
            Directory.CreateDirectory(output);
            await File.WriteAllTextAsync(Path.Combine(output, name + ".sql"), source.Sql);
            await File.WriteAllTextAsync(Path.Combine(output, name + ".json"), json);
        }
    }

    private sealed record CatalogCapturedCommand(string Sql, NpgsqlParameter[] Parameters);
    private sealed class CatalogCommandCapture : DbCommandInterceptor
    {
        public ConcurrentQueue<CatalogCapturedCommand> Commands { get; } = new();
        public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(DbCommand command, CommandEventData eventData,
            InterceptionResult<DbDataReader> result, CancellationToken cancellationToken = default)
        {
            if (command.CommandText.Contains("FROM \"Products\"") && command.CommandText.Contains("LIMIT"))
                Commands.Enqueue(new(command.CommandText, command.Parameters.Cast<NpgsqlParameter>().Select(parameter => (NpgsqlParameter)parameter.Clone()).ToArray()));
            return ValueTask.FromResult(result);
        }
    }
}
