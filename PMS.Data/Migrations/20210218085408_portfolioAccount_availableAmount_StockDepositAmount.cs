using Microsoft.EntityFrameworkCore.Migrations;

namespace PMS.Data.Migrations
{
    public partial class portfolioAccount_availableAmount_StockDepositAmount : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "InvestmentAmount",
                table: "PortfolioAccounts",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "money");

            migrationBuilder.AddColumn<decimal>(
                name: "AvailableAmount",
                table: "PortfolioAccounts",
                type: "money",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "StockDepositAmount",
                table: "PortfolioAccounts",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AvailableAmount",
                table: "PortfolioAccounts");

            migrationBuilder.DropColumn(
                name: "StockDepositAmount",
                table: "PortfolioAccounts");

            migrationBuilder.AlterColumn<decimal>(
                name: "InvestmentAmount",
                table: "PortfolioAccounts",
                type: "money",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");
        }
    }
}
