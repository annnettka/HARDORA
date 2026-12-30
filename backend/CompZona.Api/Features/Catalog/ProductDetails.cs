using System.Linq.Expressions;
using CompZona.Api.DTO;
using CompZona.Api.Models;

namespace CompZona.Api.Features.Catalog;

internal static class ProductDetails
{
    public static readonly Expression<Func<Product, ProductListResponse>> ListProjection = p => new ProductListResponse
    {
        Id = p.Id,
        Title = p.Title,
        Price = p.Price,
        SalePrice = p.SalePrice,
        Stock = p.Stock,
        Sku = p.Sku,
        MainImage = p.MainImage,
        Images = p.Images,
        Categories = p.Categories,
        Brands = p.Brands,
        Tags = p.Tags,
        ShortText = p.Short,
        CreatedAt = p.CreatedAt,
        ProductType = p.ProductType,
        PeripheralKind = p.PeripheralKind,
        PartKind = p.PartKind,
        CpuBrand = p.CpuBrand,
        CpuModel = p.CpuModel,
        CpuCoresCount = p.CpuCoresCount,
        CoresThreads = p.CoresThreads,
        GpuBrand = p.GpuBrand,
        GpuModel = p.GpuModel,
        GpuMemory = p.GpuMemory,
        RamType = p.RamType,
        Ram = p.Ram,
        Ssd = p.Ssd,
        Hdd = p.Hdd,
        FanCount = p.FanCount,
        Chipset = p.Chipset,
        PsuWattage = p.PsuWattage,
        CoolingType = p.CoolingType,
        OperatingSystem = p.OperatingSystem,
        Warranty = p.Warranty,
        CoreClock = p.CoreClock,
    };
    private static readonly Func<Product, ProductListResponse> List = ListProjection.Compile();
    public static readonly Expression<Func<Product, Product>> SearchProjection = BuildSearchProjection();

    private static Expression<Func<Product, Product>> BuildSearchProjection()
    {
        // SQL projection only. Explicit typed schema bindings continue to own all data mapping decisions.
        var flatColumns = ((MemberInitExpression)ListProjection.Body).Bindings.OfType<MemberAssignment>()
            .Select(binding => ((MemberExpression)binding.Expression).Member.Name);
        var columns = flatColumns.Concat(ProductSpecifications.Columns)
            .Concat([nameof(Product.Fps1080p), nameof(Product.Fps1440p), nameof(Product.Fps4K), nameof(Product.FpsOther)]).Distinct();
        var source = Expression.Parameter(typeof(Product), "product");
        var bindings = columns.Select(name => Expression.Property(source, name)).Select(member => Expression.Bind(member.Member, member));
        return Expression.Lambda<Func<Product, Product>>(Expression.MemberInit(Expression.New(typeof(Product)), bindings), source);
    }

    public static ProductSearchResponse Search(Product p) => Search(p, detail: false);

    private static ProductSearchResponse Search(Product p, bool detail) => new(List(p))
    {
        Fps1080p = p.Fps1080p,
        Fps1440p = p.Fps1440p,
        Fps4K = p.Fps4K,
        FpsOther = p.FpsOther,
        Cpu = ProductSpecifications.Project(p, "cpu", detail),
        Gpu = ProductSpecifications.Project(p, "gpu", detail),
        Motherboard = ProductSpecifications.Project(p, "motherboard", detail),
        Cooler = ProductSpecifications.Project(p, "cooler", detail),
        RamPart = ProductSpecifications.Project(p, "ramPart", detail),
        SsdPart = ProductSpecifications.Project(p, "ssdPart", detail),
        HddPart = ProductSpecifications.Project(p, "hddPart", detail),
        PsuPart = ProductSpecifications.Project(p, "psuPart", detail),
        CasePart = ProductSpecifications.Project(p, "casePart", detail),
        FanPart = ProductSpecifications.Project(p, "fanPart", detail),
        Monitor = ProductSpecifications.Project(p, "monitor", detail),
        Mouse = ProductSpecifications.Project(p, "mouse", detail),
        Keyboard = ProductSpecifications.Project(p, "keyboard", detail),
        Headset = ProductSpecifications.Project(p, "headset", detail),
        Speakers = ProductSpecifications.Project(p, "speakers", detail),
        Webcam = ProductSpecifications.Project(p, "webcam", detail),
        Network = ProductSpecifications.Project(p, "network", detail),
        Cables = ProductSpecifications.Project(p, "cables", detail),
        PowerFilters = ProductSpecifications.Project(p, "powerFilters", detail),
        Misc = ProductSpecifications.Project(p, "misc", detail),
    };

    public static ProductDetailResponse From(Product p, bool includeVersion = true) => new(Search(p, detail: true))
    {
        Description = p.Description,
        Available = ProductStock.Allows(p.Stock, 1),
        CurrentPrice = p.SalePrice ?? p.Price,
        Purpose = p.Purpose,
        Promo = p.Promo,
        Installments = p.Installments,
        Ready = p.Ready,
        Resolution = p.Resolution,
        Color = p.Color,
        SalesCount = p.SalesCount,
        IsBestseller = p.IsBestseller,
        IsNew = p.IsNew,
        RowVersion = includeVersion ? p.RowVersion : null
    };
}
