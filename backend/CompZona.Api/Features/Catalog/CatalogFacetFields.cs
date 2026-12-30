using System.Linq.Expressions;
using System.Text.RegularExpressions;
using CompZona.Api.DTO;
using CompZona.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CompZona.Api.Features.Catalog;

// Filtering and counting read the same columns, including multi-column aliases.
internal static class CatalogFacetFields
{
    private sealed record Field(string[] Properties, bool Csv = false);

    private static readonly Dictionary<string, Field> Fields = BuildFields();
    private static Dictionary<string, Field> BuildFields()
    {
        var fields = new Dictionary<string, Field>(StringComparer.OrdinalIgnoreCase)
        {
            ["purpose"] = new([nameof(Product.Purpose)], Csv: true),
            ["promo"] = new([nameof(Product.Promo)], Csv: true),
            ["installments"] = new([nameof(Product.Installments)], Csv: true),
            ["ready"] = new([nameof(Product.Ready)], Csv: true),
            ["resolution"] = new([nameof(Product.Resolution)]),
            ["cpuBrand"] = new([nameof(Product.CpuBrand)]),
            ["cpuModel"] = new([nameof(Product.CpuModel)]),
            ["coresThreads"] = new([nameof(Product.CoresThreads)]),
            ["cpuCoresCount"] = new([nameof(Product.CpuCoresCount)]),
            ["gpuBrand"] = new([nameof(Product.GpuBrand)]),
            ["gpuModel"] = new([nameof(Product.GpuModel)]),
            ["gpuMemory"] = new([nameof(Product.GpuMemory)]),
            ["ramType"] = new([nameof(Product.RamType)]),
            ["ram"] = new([nameof(Product.Ram)]),
            ["ssd"] = new([nameof(Product.Ssd)]),
            ["hdd"] = new([nameof(Product.Hdd)]),
            ["color"] = new([nameof(Product.Color)]),
            ["chipset"] = new([nameof(Product.Chipset)]),
            ["psuWattage"] = new([nameof(Product.PsuWattage)]),
            ["coolingType"] = new([nameof(Product.CoolingType)]),
            ["fanCount"] = new([nameof(Product.FanCount)]),
            ["operatingSystem"] = new([nameof(Product.OperatingSystem)]),
            ["coreClock"] = new([nameof(Product.CoreClock)]),
            ["warranty"] = new([nameof(Product.Warranty)]),
        };
        foreach (var (key, column) in ProductSpecifications.FacetColumns)
        {
            fields.TryGetValue(key, out var field);
            fields[key] = new([.. (field?.Properties ?? []).Append(column).Distinct()], field?.Csv ?? false);
        }
        return fields;
    }

    private static readonly string[] Properties = Fields.Values.SelectMany(field => field.Properties).Distinct().ToArray();

    private static readonly (string Key, bool Csv, int[] Indexes)[] Facets = Fields.Select(pair =>
        (pair.Key, pair.Value.Csv, pair.Value.Properties.Select(name => Array.IndexOf(Properties, name)).ToArray())).ToArray();

    public static IQueryable<Product> Apply(IQueryable<Product> products, Dictionary<string, List<string>>? filters)
    {
        if (filters is null)
            return products;

        foreach (var (key, values) in filters)
        {
            if (!Fields.TryGetValue(key, out var field) || values is null)
                continue;
            var selected = values.Where(value => !string.IsNullOrWhiteSpace(value)).Select(value => value.Trim()).Distinct().ToArray();
            if (selected.Length == 0)
                continue;

            if (field.Csv)
            {
                foreach (var token in selected)
                {
                    var pattern = $@"(^|,)\s*{Regex.Escape(token)}\s*(,|$)";
                    products = products.Where(Match(field, value => Regex.IsMatch(value ?? "", pattern, RegexOptions.IgnoreCase)));
                }
            }
            else
            {
                products = products.Where(Match(field, value => selected.Contains(value)));
            }
        }
        return products;
    }

    public static IQueryable<Product> ApplyLegacySystems(IQueryable<Product> products, Dictionary<string, string[]?> filters)
    {
        foreach (var (key, selected) in filters)
        {
            if (selected is not { Length: > 0 }) continue;
            // Legacy systems matched one PC column exactly, including CSV strings and empty values.
            var field = Fields[key];
            products = products.Where(Match(new Field([field.Properties[0]]), value => selected.Contains(value)));
        }
        return products;
    }

    public static async Task<Dictionary<string, List<FacetValueDto>>> CountAsync(IQueryable<Product> products, CancellationToken ct)
    {
        var counters = Facets.Select(facet => new Dictionary<string, int>(
            facet.Csv ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal)).ToArray();

        await foreach (var row in products.Select(Projection).AsAsyncEnumerable().WithCancellation(ct))
        {
            for (var index = 0; index < Facets.Length; index++)
            {
                var facet = Facets[index];
                var counts = counters[index];
                IEnumerable<string?> values = facet.Csv
                    ? facet.Indexes.SelectMany(column => row[column]?.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries) ?? [])
                    : facet.Indexes.Select(column => row[column]);
                foreach (var value in values.OfType<string>().Where(value => !string.IsNullOrWhiteSpace(value)).Distinct(counts.Comparer))
                    counts[value] = counts.GetValueOrDefault(value) + 1;
            }
        }

        return Facets.Select((facet, index) => (facet.Key, Values: counters[index].Select(pair => new FacetValueDto(pair.Key, pair.Value))
            .OrderByDescending(facetValue => facetValue.count).ThenBy(facetValue => facetValue.value).ToList()))
            .ToDictionary(facet => facet.Key, facet => facet.Values, StringComparer.OrdinalIgnoreCase);
    }

    private static Expression<Func<Product, string?[]>> Projection { get; } = BuildProjection();

    private static Expression<Func<Product, string?[]>> BuildProjection()
    {
        var product = Expression.Parameter(typeof(Product), "product");
        return Expression.Lambda<Func<Product, string?[]>>(
            Expression.NewArrayInit(typeof(string), Properties.Select(name => Expression.Property(product, name))), product);
    }

    private static Expression<Func<Product, bool>> Match(Field field, Expression<Func<string?, bool>> predicate)
    {
        var product = Expression.Parameter(typeof(Product), "product");
        var clauses = field.Properties.Select(name =>
            new ReplaceValue(predicate.Parameters[0], Expression.Property(product, name)).Visit(predicate.Body));
        return Expression.Lambda<Func<Product, bool>>(clauses.Aggregate(Expression.OrElse), product);
    }

    private sealed class ReplaceValue(ParameterExpression source, Expression target) : ExpressionVisitor
    {
        protected override Expression VisitParameter(ParameterExpression node) => node == source ? target : base.VisitParameter(node);
    }
}
