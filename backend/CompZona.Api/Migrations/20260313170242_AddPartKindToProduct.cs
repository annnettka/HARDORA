using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CompZona.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddPartKindToProduct : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PartKind",
                table: "Products",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PartKind",
                table: "Products");
        }
    }
}
