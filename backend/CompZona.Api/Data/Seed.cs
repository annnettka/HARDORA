using CompZona.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CompZona.Api.Data;

public static class Seed
{
    public static async Task EnsureSeedAsync(AppDbContext db)
    {

        if (!await db.Products.AnyAsync())
        {
            db.Products.AddRange(
                new Product
                {
                    Title = "HARDORA Demo One",
                    Price = 39999,
                    SalePrice = null,
                    Stock = "In stock",
                    ProductType = "pc",
                    MainImage = "/icons/hardora-placeholder.svg",
                    Images = new List<string>{ "/icons/hardora-placeholder.svg" },

                    // поля для фільтрів (під твою модель)
                    Purpose      = "Базовий Ігровий",
                    Promo        = "Рекомендуємо",
                    Installments = "6 платежів",
                    Ready        = "Готовий до відправки",
                    Resolution   = "FullHD (1080p)",
                    CpuBrand     = "AMD",
                    CpuModel     = "Ryzen 5 5500",
                    CoresThreads = "6/12",
                    GpuBrand     = "NVIDIA",
                    GpuModel     = "GeForce RTX 3060 12GB",
                    RamType      = "DDR4",
                    Ram          = "16GB",
                    Color        = "Чорний",
                    Ssd          = "1TB",
                    Hdd          = "Без HDD",

                    Categories = new List<string>{ "Ігрові ПК" },
                    Brands     = new List<string>{ "HARDORA Demo" },
                    CreatedAt  = DateTime.UtcNow
                },
                new Product
                {
                    Title = "HARDORA Demo Pro",
                    Price = 69999,
                    SalePrice = null,
                    Stock = "In stock",
                    ProductType = "pc",
                    MainImage = "/icons/hardora-placeholder.svg",
                    Images = new List<string>{ "/icons/hardora-placeholder.svg" },

                    Purpose      = "Прогресивний Ігровий",
                    Promo        = "Тільки в нас",
                    Installments = "8 платежів",
                    Ready        = "Збірка 3-5 днів",
                    Resolution   = "QuadHD 2K (1440p)",
                    CpuBrand     = "Intel",
                    CpuModel     = "Core i5 13400F",
                    CoresThreads = "10/16",
                    GpuBrand     = "NVIDIA",
                    GpuModel     = "GeForce RTX 4070",
                    RamType      = "DDR5",
                    Ram          = "32GB",
                    Color        = "Білий",
                    Ssd          = "1TB",
                    Hdd          = "Без HDD",

                    Categories = new List<string>{ "Ігрові ПК" },
                    Brands     = new List<string>{ "HARDORA Demo" },
                    CreatedAt  = DateTime.UtcNow
                }
            );

            await db.SaveChangesAsync();
        }
    }
}
