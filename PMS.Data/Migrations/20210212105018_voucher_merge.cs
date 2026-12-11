using Microsoft.EntityFrameworkCore.Migrations;

namespace PMS.Data.Migrations
{
    public partial class voucher_merge : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AccountTypeId",
                table: "PortfolioProduct",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "SystemAccount",
                table: "AccountType",
                type: "bit",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.CreateIndex(
                name: "IX_PortfolioProduct_AccountTypeId",
                table: "PortfolioProduct",
                column: "AccountTypeId",
                unique: true,
                filter: "[AccountTypeId] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_PortfolioProduct_AccountType_AccountTypeId",
                table: "PortfolioProduct",
                column: "AccountTypeId",
                principalTable: "AccountType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PortfolioProduct_AccountType_AccountTypeId",
                table: "PortfolioProduct");

            migrationBuilder.DropIndex(
                name: "IX_PortfolioProduct_AccountTypeId",
                table: "PortfolioProduct");

            migrationBuilder.DropColumn(
                name: "AccountTypeId",
                table: "PortfolioProduct");

            migrationBuilder.AlterColumn<int>(
                name: "SystemAccount",
                table: "AccountType",
                type: "int",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit");
        }
    }
}
