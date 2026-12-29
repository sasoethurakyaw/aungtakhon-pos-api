using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AungTaKhonPOSAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddDebitPurchaseAndCashlessAssetAndLinkTransactionsWithShift : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "AccountId",
                table: "Transactions",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ShiftId",
                table: "Transactions",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "TotalOwedBalance",
                table: "Suppliers",
                type: "numeric",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ShiftId",
                table: "Sales",
                type: "uuid",
                nullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "SupplierId",
                table: "Purchases",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AddColumn<decimal>(
                name: "PaidAmount",
                table: "Purchases",
                type: "numeric",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PaymentStatus",
                table: "Purchases",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ShiftId",
                table: "Purchases",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CashlessAssetPostfixName",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsCashlessAsset",
                table: "Products",
                type: "boolean",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LinkedProductId",
                table: "Products",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ShiftId",
                table: "LoanRepayments",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ShiftId",
                table: "Expenses",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_AccountId",
                table: "Transactions",
                column: "AccountId");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_ShiftId",
                table: "Transactions",
                column: "ShiftId");

            migrationBuilder.CreateIndex(
                name: "IX_Sales_ShiftId",
                table: "Sales",
                column: "ShiftId");

            migrationBuilder.CreateIndex(
                name: "IX_Purchases_ShiftId",
                table: "Purchases",
                column: "ShiftId");

            migrationBuilder.CreateIndex(
                name: "IX_LoanRepayments_ShiftId",
                table: "LoanRepayments",
                column: "ShiftId");

            migrationBuilder.CreateIndex(
                name: "IX_Expenses_ShiftId",
                table: "Expenses",
                column: "ShiftId");

            migrationBuilder.AddForeignKey(
                name: "FK_Expenses_Shiifts_ShiftId",
                table: "Expenses",
                column: "ShiftId",
                principalTable: "Shiifts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_LoanRepayments_Shiifts_ShiftId",
                table: "LoanRepayments",
                column: "ShiftId",
                principalTable: "Shiifts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Purchases_Shiifts_ShiftId",
                table: "Purchases",
                column: "ShiftId",
                principalTable: "Shiifts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Sales_Shiifts_ShiftId",
                table: "Sales",
                column: "ShiftId",
                principalTable: "Shiifts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Transactions_Accounts_AccountId",
                table: "Transactions",
                column: "AccountId",
                principalTable: "Accounts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Transactions_Shiifts_ShiftId",
                table: "Transactions",
                column: "ShiftId",
                principalTable: "Shiifts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Expenses_Shiifts_ShiftId",
                table: "Expenses");

            migrationBuilder.DropForeignKey(
                name: "FK_LoanRepayments_Shiifts_ShiftId",
                table: "LoanRepayments");

            migrationBuilder.DropForeignKey(
                name: "FK_Purchases_Shiifts_ShiftId",
                table: "Purchases");

            migrationBuilder.DropForeignKey(
                name: "FK_Sales_Shiifts_ShiftId",
                table: "Sales");

            migrationBuilder.DropForeignKey(
                name: "FK_Transactions_Accounts_AccountId",
                table: "Transactions");

            migrationBuilder.DropForeignKey(
                name: "FK_Transactions_Shiifts_ShiftId",
                table: "Transactions");

            migrationBuilder.DropIndex(
                name: "IX_Transactions_AccountId",
                table: "Transactions");

            migrationBuilder.DropIndex(
                name: "IX_Transactions_ShiftId",
                table: "Transactions");

            migrationBuilder.DropIndex(
                name: "IX_Sales_ShiftId",
                table: "Sales");

            migrationBuilder.DropIndex(
                name: "IX_Purchases_ShiftId",
                table: "Purchases");

            migrationBuilder.DropIndex(
                name: "IX_LoanRepayments_ShiftId",
                table: "LoanRepayments");

            migrationBuilder.DropIndex(
                name: "IX_Expenses_ShiftId",
                table: "Expenses");

            migrationBuilder.DropColumn(
                name: "AccountId",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "ShiftId",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "TotalOwedBalance",
                table: "Suppliers");

            migrationBuilder.DropColumn(
                name: "ShiftId",
                table: "Sales");

            migrationBuilder.DropColumn(
                name: "PaidAmount",
                table: "Purchases");

            migrationBuilder.DropColumn(
                name: "PaymentStatus",
                table: "Purchases");

            migrationBuilder.DropColumn(
                name: "ShiftId",
                table: "Purchases");

            migrationBuilder.DropColumn(
                name: "CashlessAssetPostfixName",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "IsCashlessAsset",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "LinkedProductId",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "ShiftId",
                table: "LoanRepayments");

            migrationBuilder.DropColumn(
                name: "ShiftId",
                table: "Expenses");

            migrationBuilder.AlterColumn<Guid>(
                name: "SupplierId",
                table: "Purchases",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);
        }
    }
}
