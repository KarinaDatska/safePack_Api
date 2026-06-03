using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace pakyvalniMaterialuApi.Migrations
{
    /// <inheritdoc />
    public partial class AddMinOptQuantityToProduct : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MinOptQuantity",
                table: "Products",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MinOptQuantity",
                table: "Products");
        }
    }
}
