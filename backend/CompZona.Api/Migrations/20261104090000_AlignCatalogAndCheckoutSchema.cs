using CompZona.Api.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace CompZona.Api.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261104090000_AlignCatalogAndCheckoutSchema")]
public sealed class AlignCatalogAndCheckoutSchema : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder) => migrationBuilder.Sql("""
        ALTER TABLE "Products"
            ADD COLUMN IF NOT EXISTS "PeripheralKind" text,
            ALTER COLUMN "Short" DROP NOT NULL,
            ALTER COLUMN "Description" DROP NOT NULL,
            ALTER COLUMN "Sku" DROP NOT NULL;

        ALTER TABLE "Orders" ADD COLUMN IF NOT EXISTS "IdempotencyKey" varchar(120);
        CREATE UNIQUE INDEX IF NOT EXISTS "IX_Orders_IdempotencyKey" ON "Orders" ("IdempotencyKey");

        CREATE FUNCTION compzona_set_product_row_version() RETURNS trigger
        LANGUAGE plpgsql AS $body$
        BEGIN
            NEW."RowVersion" := uuid_send(gen_random_uuid());
            RETURN NEW;
        END;
        $body$;

        CREATE TRIGGER compzona_product_row_version
        BEFORE INSERT OR UPDATE ON "Products"
        FOR EACH ROW EXECUTE FUNCTION compzona_set_product_row_version();
        """);

    // Keep the compatible catalog columns and nullability to preserve data written after this migration.
    protected override void Down(MigrationBuilder migrationBuilder) => migrationBuilder.Sql("""
        DROP TRIGGER compzona_product_row_version ON "Products";
        DROP FUNCTION compzona_set_product_row_version();
        """);
}
