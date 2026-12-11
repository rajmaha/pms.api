using Microsoft.EntityFrameworkCore.Migrations;

namespace PMS.Data.Migrations
{
    public partial class TransactionIdonVoucher : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "VoucherNumber",
                table: "PortfolioTransactions");

            migrationBuilder.AddColumn<int>(
                name: "PortfolioTransactionId",
                table: "Voucher",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Voucher_PortfolioTransactionId",
                table: "Voucher",
                column: "PortfolioTransactionId",
                unique: true,
                filter: "[PortfolioTransactionId] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_Voucher_PortfolioTransactions_PortfolioTransactionId",
                table: "Voucher",
                column: "PortfolioTransactionId",
                principalTable: "PortfolioTransactions",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Voucher_PortfolioTransactions_PortfolioTransactionId",
                table: "Voucher");

            migrationBuilder.DropIndex(
                name: "IX_Voucher_PortfolioTransactionId",
                table: "Voucher");

            migrationBuilder.DropColumn(
                name: "PortfolioTransactionId",
                table: "Voucher");

            migrationBuilder.AddColumn<string>(
                name: "VoucherNumber",
                table: "PortfolioTransactions",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
