using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CompZona.Api.Migrations
{
    public partial class Sync_Products_FilterColumns : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Ідемпотентні оновлення таблиці Products
            migrationBuilder.Sql("""
                -- додаємо колонки тільки якщо їх ще нема
                ALTER TABLE "Products" ADD COLUMN IF NOT EXISTS "Purpose"      text;
                ALTER TABLE "Products" ADD COLUMN IF NOT EXISTS "Promo"        text;
                ALTER TABLE "Products" ADD COLUMN IF NOT EXISTS "Installments" text;
                ALTER TABLE "Products" ADD COLUMN IF NOT EXISTS "Ready"        text;
                ALTER TABLE "Products" ADD COLUMN IF NOT EXISTS "Resolution"   text;
                ALTER TABLE "Products" ADD COLUMN IF NOT EXISTS "CpuBrand"     text;
                ALTER TABLE "Products" ADD COLUMN IF NOT EXISTS "CpuModel"     text;
                ALTER TABLE "Products" ADD COLUMN IF NOT EXISTS "CoresThreads" text;
                ALTER TABLE "Products" ADD COLUMN IF NOT EXISTS "GpuBrand"     text;
                ALTER TABLE "Products" ADD COLUMN IF NOT EXISTS "GpuModel"     text;
                ALTER TABLE "Products" ADD COLUMN IF NOT EXISTS "RamType"      text;
                ALTER TABLE "Products" ADD COLUMN IF NOT EXISTS "Ram"          text;
                ALTER TABLE "Products" ADD COLUMN IF NOT EXISTS "Color"        text;
                ALTER TABLE "Products" ADD COLUMN IF NOT EXISTS "Ssd"          text;
                ALTER TABLE "Products" ADD COLUMN IF NOT EXISTS "Hdd"          text;
                ALTER TABLE "Products" ADD COLUMN IF NOT EXISTS "CreatedAt"    timestamp with time zone;

                -- робимо Hdd nullable (безпечно, навіть якщо вже так)
                ALTER TABLE "Products" ALTER COLUMN "Hdd" DROP NOT NULL;
            """);

            // індекси для швидших фільтрів (створюються тільки якщо їх ще нема)
            migrationBuilder.Sql("""
                CREATE INDEX IF NOT EXISTS ix_products_purpose       ON "Products" ("Purpose");
                CREATE INDEX IF NOT EXISTS ix_products_promo         ON "Products" ("Promo");
                CREATE INDEX IF NOT EXISTS ix_products_installments  ON "Products" ("Installments");
                CREATE INDEX IF NOT EXISTS ix_products_ready         ON "Products" ("Ready");
                CREATE INDEX IF NOT EXISTS ix_products_resolution    ON "Products" ("Resolution");
                CREATE INDEX IF NOT EXISTS ix_products_cpu_brand     ON "Products" ("CpuBrand");
                CREATE INDEX IF NOT EXISTS ix_products_cpu_model     ON "Products" ("CpuModel");
                CREATE INDEX IF NOT EXISTS ix_products_cores_threads ON "Products" ("CoresThreads");
                CREATE INDEX IF NOT EXISTS ix_products_gpu_brand     ON "Products" ("GpuBrand");
                CREATE INDEX IF NOT EXISTS ix_products_gpu_model     ON "Products" ("GpuModel");
                CREATE INDEX IF NOT EXISTS ix_products_ramtype       ON "Products" ("RamType");
                CREATE INDEX IF NOT EXISTS ix_products_ram           ON "Products" ("Ram");
                CREATE INDEX IF NOT EXISTS ix_products_color         ON "Products" ("Color");
                CREATE INDEX IF NOT EXISTS ix_products_ssd           ON "Products" ("Ssd");
                CREATE INDEX IF NOT EXISTS ix_products_created_at    ON "Products" ("CreatedAt");
            """);

            // переіменування таблиці OrderItems (якщо ще не виконано)
            migrationBuilder.Sql("""
                DO $$
                BEGIN
                    IF EXISTS (
                        SELECT 1 FROM information_schema.tables 
                        WHERE table_name = 'OrderItems'
                    ) THEN
                        ALTER TABLE "OrderItems" RENAME TO "OrderItem";
                    END IF;
                END $$;
            """);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Відкат не потрібен, залишаємо пустим, щоб не ламати існуючу БД
        }
    }
}
