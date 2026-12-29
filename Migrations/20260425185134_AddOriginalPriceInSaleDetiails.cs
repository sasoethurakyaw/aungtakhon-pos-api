using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AungTaKhonPOSAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddOriginalPriceInSaleDetiails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "OriginalPrice",
                table: "SaleDetails",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OriginalPrice",
                table: "SaleDetails");
        }
    }
}
