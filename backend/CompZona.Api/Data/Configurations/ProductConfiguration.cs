using CompZona.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CompZona.Api.Data.Configurations;

internal sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> e)
    {
        e.ToTable("Products", table =>
        {
            table.HasCheckConstraint("CK_Products_Prices",
                """ "Price" BETWEEN 0 AND 100000000 AND ("SalePrice" IS NULL OR "SalePrice" BETWEEN 0 AND 100000000) """.Trim());
            table.HasCheckConstraint("CK_Products_NumericStock",
                """CASE WHEN btrim("Stock") ~ '^[+-]?[0-9]+$' THEN length(btrim("Stock")) <= 10 AND btrim("Stock")::numeric BETWEEN 0 AND 2147483647 ELSE true END""");
        });
        e.Property<string>("SkuIdentity").HasColumnType("text").ValueGeneratedOnAddOrUpdate();
        e.HasIndex("SkuIdentity").IsUnique();
        e.HasIndex(p => new { p.ProductType, p.CreatedAt, p.Id }).HasDatabaseName("IX_Products_Type_Created_Id");
        e.HasIndex(p => p.Categories).HasMethod("gin");
        e.Property(p => p.Short).HasColumnType("text");
        e.Property(p => p.Description).HasColumnType("text");
        e.Property(p => p.PartKind).HasColumnType("text");
        e.Property(p => p.PeripheralKind).HasColumnType("text");
        e.Property(p => p.Purpose).HasColumnType("text");
        e.Property(p => p.Promo).HasColumnType("text");
        e.Property(p => p.Installments).HasColumnType("text");
        e.Property(p => p.Ready).HasColumnType("text");
        e.Property(p => p.Resolution).HasColumnType("text");
        e.Property(p => p.CpuBrand).HasColumnType("text");
        e.Property(p => p.CpuModel).HasColumnType("text");
        e.Property(p => p.CoresThreads).HasColumnType("text");
        e.Property(p => p.GpuBrand).HasColumnType("text");
        e.Property(p => p.GpuModel).HasColumnType("text");
        e.Property(p => p.RamType).HasColumnType("text");
        e.Property(p => p.Ram).HasColumnType("text");
        e.Property(p => p.Color).HasColumnType("text");
        e.Property(p => p.Ssd).HasColumnType("text");
        e.Property(p => p.Hdd).HasColumnType("text");

        e.Property(p => p.CpuCoresCount).HasColumnType("text");
        e.Property(p => p.FanCount).HasColumnType("text");
        e.Property(p => p.GpuMemory).HasColumnType("text");
        e.Property(p => p.CoreClock).HasColumnType("text");
        e.Property(p => p.Warranty).HasColumnType("text");
        e.Property(p => p.PsuWattage).HasColumnType("text");
        e.Property(p => p.OperatingSystem).HasColumnType("text");
        e.Property(p => p.CoolingType).HasColumnType("text");
        e.Property(p => p.Chipset).HasColumnType("text");
        e.Property(p => p.Sku).HasColumnType("text");

        e.Property(p => p.Images).HasColumnType("text[]");
        e.Property(p => p.Categories).HasColumnType("text[]");
        e.Property(p => p.Brands).HasColumnType("text[]");
        e.Property(p => p.Tags).HasColumnType("text[]");
    }
}
