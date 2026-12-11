using Microsoft.EntityFrameworkCore.Migrations;

namespace PMS.Data.Migrations
{
    public partial class accounthead_portfolioAccount_relation_fix : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PortfolioAccounts_AccountHead_AccountHeadId",
                table: "PortfolioAccounts");

            migrationBuilder.DropIndex(
                name: "IX_PortfolioAccounts_AccountHeadId",
                table: "PortfolioAccounts");

            migrationBuilder.DropColumn(
                name: "AccountHeadId",
                table: "PortfolioAccounts");

            migrationBuilder.AddColumn<int>(
                name: "ReferenceAccountTypeId",
                table: "AccountType",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<string>(
                name: "AccountCode",
                table: "AccountHead",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true,
                oldComputedColumnSql: "CAST(Id AS NVARCHAR(10))");

            migrationBuilder.AddColumn<int>(
                name: "PortfolioAccountId",
                table: "AccountHead",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_AccountHead_PortfolioAccountId",
                table: "AccountHead",
                column: "PortfolioAccountId",
                unique: true,
                filter: "[PortfolioAccountId] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_AccountHead_PortfolioAccounts_PortfolioAccountId",
                table: "AccountHead",
                column: "PortfolioAccountId",
                principalTable: "PortfolioAccounts",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AccountHead_PortfolioAccounts_PortfolioAccountId",
                table: "AccountHead");

            migrationBuilder.DropIndex(
                name: "IX_AccountHead_PortfolioAccountId",
                table: "AccountHead");

            migrationBuilder.DropColumn(
                name: "ReferenceAccountTypeId",
                table: "AccountType");

            migrationBuilder.DropColumn(
                name: "PortfolioAccountId",
                table: "AccountHead");

            migrationBuilder.AddColumn<int>(
                name: "AccountHeadId",
                table: "PortfolioAccounts",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "AccountCode",
                table: "AccountHead",
                type: "nvarchar(max)",
                nullable: true,
                computedColumnSql: "CAST(Id AS NVARCHAR(10))",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PortfolioAccounts_AccountHeadId",
                table: "PortfolioAccounts",
                column: "AccountHeadId",
                unique: true,
                filter: "[AccountHeadId] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_PortfolioAccounts_AccountHead_AccountHeadId",
                table: "PortfolioAccounts",
                column: "AccountHeadId",
                principalTable: "AccountHead",
                principalColumn: "Id");
        }
    }
}
