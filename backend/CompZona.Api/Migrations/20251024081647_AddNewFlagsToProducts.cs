#nullable disable
using Microsoft.EntityFrameworkCore.Migrations;

namespace CompZona.Api.Migrations
{
    public partial class AddNewFlagsToProducts : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsBestseller",
                table: "Products",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsNew",
                table: "Products",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "SalesCount",
                table: "Products",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.Sql("""
                CREATE INDEX IF NOT EXISTS "IX_Products_CreatedAt" ON "Products" ("CreatedAt");
                CREATE INDEX IF NOT EXISTS "IX_Products_SalesCount" ON "Products" ("SalesCount");
                CREATE INDEX IF NOT EXISTS "IX_Products_IsBestseller" ON "Products" ("IsBestseller");
                """);
            // Помітити "новинки" (молодше 30 днів)
            migrationBuilder.Sql(@"
UPDATE ""Products""
SET ""IsNew"" = TRUE
WHERE ""CreatedAt"" >= NOW() - INTERVAL '30 days';
");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Падаємо назад акуратно
            migrationBuilder.Sql(@"DROP INDEX IF EXISTS ""IX_Products_SalesCount"";");
            migrationBuilder.Sql(@"DROP INDEX IF EXISTS ""IX_Products_IsBestseller"";");

            migrationBuilder.DropColumn(name: "IsBestseller", table: "Products");
            migrationBuilder.DropColumn(name: "IsNew",        table: "Products");
            migrationBuilder.DropColumn(name: "SalesCount",   table: "Products");
        }
    }
}
