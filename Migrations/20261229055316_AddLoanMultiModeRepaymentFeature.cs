using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AungTaKhonPOSAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddLoanMultiModeRepaymentFeature : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "CarriedOverInterest",
                table: "Loans",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<Guid>(
                name: "ParentLoanId",
                table: "Loans",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "RolloverGroupId",
                table: "Loans",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "SaleId",
                table: "Loans",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LoanItemId",
                table: "LoanRepayments",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "RolloverLoanId",
                table: "LoanRepayments",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SettlementMode",
                table: "LoanRepayments",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "LoanItems",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    LoanId = table.Column<Guid>(type: "uuid", nullable: false),
                    SaleDetailId = table.Column<Guid>(type: "uuid", nullable: false),
                    ProductId = table.Column<Guid>(type: "uuid", nullable: false),
                    OriginalQuantity = table.Column<double>(type: "double precision", nullable: false),
                    RemainingQuantity = table.Column<double>(type: "double precision", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "numeric", nullable: false),
                    OriginalPrincipal = table.Column<decimal>(type: "numeric", nullable: false),
                    RemainingPrincipal = table.Column<decimal>(type: "numeric", nullable: false),
                    StartDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LoanItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LoanItems_Loans_LoanId",
                        column: x => x.LoanId,
                        principalTable: "Loans",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LoanItems_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LoanItems_SaleDetails_SaleDetailId",
                        column: x => x.SaleDetailId,
                        principalTable: "SaleDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Loans_ParentLoanId",
                table: "Loans",
                column: "ParentLoanId");

            migrationBuilder.CreateIndex(
                name: "IX_Loans_SaleId",
                table: "Loans",
                column: "SaleId");

            migrationBuilder.CreateIndex(
                name: "IX_LoanRepayments_LoanItemId",
                table: "LoanRepayments",
                column: "LoanItemId");

            migrationBuilder.CreateIndex(
                name: "IX_LoanRepayments_RolloverLoanId",
                table: "LoanRepayments",
                column: "RolloverLoanId");

            migrationBuilder.CreateIndex(
                name: "IX_LoanItems_LoanId",
                table: "LoanItems",
                column: "LoanId");

            migrationBuilder.CreateIndex(
                name: "IX_LoanItems_ProductId",
                table: "LoanItems",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_LoanItems_SaleDetailId",
                table: "LoanItems",
                column: "SaleDetailId");

            migrationBuilder.AddForeignKey(
                name: "FK_LoanRepayments_LoanItems_LoanItemId",
                table: "LoanRepayments",
                column: "LoanItemId",
                principalTable: "LoanItems",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_LoanRepayments_Loans_RolloverLoanId",
                table: "LoanRepayments",
                column: "RolloverLoanId",
                principalTable: "Loans",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Loans_Loans_ParentLoanId",
                table: "Loans",
                column: "ParentLoanId",
                principalTable: "Loans",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Loans_Sales_SaleId",
                table: "Loans",
                column: "SaleId",
                principalTable: "Sales",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LoanRepayments_LoanItems_LoanItemId",
                table: "LoanRepayments");

            migrationBuilder.DropForeignKey(
                name: "FK_LoanRepayments_Loans_RolloverLoanId",
                table: "LoanRepayments");

            migrationBuilder.DropForeignKey(
                name: "FK_Loans_Loans_ParentLoanId",
                table: "Loans");

            migrationBuilder.DropForeignKey(
                name: "FK_Loans_Sales_SaleId",
                table: "Loans");

            migrationBuilder.DropTable(
                name: "LoanItems");

            migrationBuilder.DropIndex(
                name: "IX_Loans_ParentLoanId",
                table: "Loans");

            migrationBuilder.DropIndex(
                name: "IX_Loans_SaleId",
                table: "Loans");

            migrationBuilder.DropIndex(
                name: "IX_LoanRepayments_LoanItemId",
                table: "LoanRepayments");

            migrationBuilder.DropIndex(
                name: "IX_LoanRepayments_RolloverLoanId",
                table: "LoanRepayments");

            migrationBuilder.DropColumn(
                name: "CarriedOverInterest",
                table: "Loans");

            migrationBuilder.DropColumn(
                name: "ParentLoanId",
                table: "Loans");

            migrationBuilder.DropColumn(
                name: "RolloverGroupId",
                table: "Loans");

            migrationBuilder.DropColumn(
                name: "SaleId",
                table: "Loans");

            migrationBuilder.DropColumn(
                name: "LoanItemId",
                table: "LoanRepayments");

            migrationBuilder.DropColumn(
                name: "RolloverLoanId",
                table: "LoanRepayments");

            migrationBuilder.DropColumn(
                name: "SettlementMode",
                table: "LoanRepayments");
        }
    }
}
