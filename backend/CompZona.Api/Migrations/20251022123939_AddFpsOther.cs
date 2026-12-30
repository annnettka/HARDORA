using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CompZona.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddFpsOther : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "FpsOther",
                table: "Products",
                type: "integer",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FpsOther",
                table: "Products");
        }
    }
}
