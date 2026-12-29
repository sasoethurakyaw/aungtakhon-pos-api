using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AungTaKhonPOSAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddSerivceField : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsService",
                table: "Products",
                type: "boolean",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ServiceFee",
                table: "Products",
                type: "numeric",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ServiceFeeAppliedOnAmount",
                table: "Products",
                type: "numeric",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ServiceFeeMethod",
                table: "Products",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ServiceFlow",
                table: "Products",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ServiceType",
                table: "Products",
                type: "integer",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsService",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "ServiceFee",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "ServiceFeeAppliedOnAmount",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "ServiceFeeMethod",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "ServiceFlow",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "ServiceType",
                table: "Products");
        }
    }
}
