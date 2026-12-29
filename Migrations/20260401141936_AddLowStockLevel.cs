using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AungTaKhonPOSAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddLowStockLevel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "LowStockLevel",
                table: "Products",
                type: "integer",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LowStockLevel",
                table: "Products");
        }
    }
}
