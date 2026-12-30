using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CompZona.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddGameFps : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "FpsCs2",
                table: "Products",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "FpsCyberpunk2077",
                table: "Products",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "FpsFortnite",
                table: "Products",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "FpsRdr2",
                table: "Products",
                type: "integer",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FpsCs2",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "FpsCyberpunk2077",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "FpsFortnite",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "FpsRdr2",
                table: "Products");
        }
    }
}
