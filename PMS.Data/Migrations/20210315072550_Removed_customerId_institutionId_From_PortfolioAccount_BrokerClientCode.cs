using Microsoft.EntityFrameworkCore.Migrations;

namespace PMS.Data.Migrations
{
    public partial class Removed_customerId_institutionId_From_PortfolioAccount_BrokerClientCode : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "PortfolioAccountNumber",
                table: "PortfolioAccounts",
                type: "nvarchar(max)",
                nullable: true,
                computedColumnSql: "RIGHT('00000000' + CAST([Id] AS VARCHAR(8)), 8)",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true,
                oldComputedColumnSql: "case when [InstitutionId] is null then 'IND' + RIGHT('00000000' +  CAST([Id] AS VARCHAR(8)), 8) when [CustomerId] is null then 'INS' + RIGHT('00000000' +  CAST([Id] AS VARCHAR(8)), 8) else RIGHT('00000000' +  CAST([Id] AS VARCHAR(8)), 8) end");

            migrationBuilder.DropForeignKey(
                name: "FK_BrokerClientCode_Customer_CustomerId",
                table: "BrokerClientCode");

            migrationBuilder.DropForeignKey(
                name: "FK_BrokerClientCode_Institution_InstitutionId",
                table: "BrokerClientCode");

            migrationBuilder.DropForeignKey(
                name: "FK_PortfolioAccounts_Customer_CustomerId",
                table: "PortfolioAccounts");

            migrationBuilder.DropForeignKey(
                name: "FK_PortfolioAccounts_Institution_InstitutionId",
                table: "PortfolioAccounts");

            migrationBuilder.DropIndex(
                name: "IX_PortfolioAccounts_CustomerId",
                table: "PortfolioAccounts");

            migrationBuilder.DropIndex(
                name: "IX_PortfolioAccounts_InstitutionId",
                table: "PortfolioAccounts");

            migrationBuilder.DropIndex(
                name: "IX_BrokerClientCode_CustomerId",
                table: "BrokerClientCode");

            migrationBuilder.DropIndex(
                name: "IX_BrokerClientCode_InstitutionId",
                table: "BrokerClientCode");

            migrationBuilder.DropColumn(
                name: "CustomerId",
                table: "PortfolioAccounts");

            migrationBuilder.DropColumn(
                name: "InstitutionId",
                table: "PortfolioAccounts");

            migrationBuilder.DropColumn(
                name: "CustomerId",
                table: "BrokerClientCode");

            migrationBuilder.DropColumn(
                name: "InstitutionId",
                table: "BrokerClientCode");

            migrationBuilder.AlterColumn<int>(
                name: "ClientId",
                table: "PortfolioAccounts",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "ClientId",
                table: "BrokerClientCode",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "ClientId",
                table: "PortfolioAccounts",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "CustomerId",
                table: "PortfolioAccounts",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "InstitutionId",
                table: "PortfolioAccounts",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "ClientId",
                table: "BrokerClientCode",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "CustomerId",
                table: "BrokerClientCode",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "InstitutionId",
                table: "BrokerClientCode",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PortfolioAccountNumber",
                table: "PortfolioAccounts",
                type: "nvarchar(max)",
                nullable: true,
                computedColumnSql: "case when [InstitutionId] is null then 'IND' + RIGHT('00000000' +  CAST([Id] AS VARCHAR(8)), 8) when [CustomerId] is null then 'INS' + RIGHT('00000000' +  CAST([Id] AS VARCHAR(8)), 8) else RIGHT('00000000' +  CAST([Id] AS VARCHAR(8)), 8) end",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true,
                oldComputedColumnSql: "RIGHT('00000000' + CAST([Id] AS VARCHAR(8)), 8)");

            migrationBuilder.CreateIndex(
                name: "IX_PortfolioAccounts_CustomerId",
                table: "PortfolioAccounts",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_PortfolioAccounts_InstitutionId",
                table: "PortfolioAccounts",
                column: "InstitutionId");

            migrationBuilder.CreateIndex(
                name: "IX_BrokerClientCode_CustomerId",
                table: "BrokerClientCode",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_BrokerClientCode_InstitutionId",
                table: "BrokerClientCode",
                column: "InstitutionId");

            migrationBuilder.AddForeignKey(
                name: "FK_BrokerClientCode_Customer_CustomerId",
                table: "BrokerClientCode",
                column: "CustomerId",
                principalTable: "Customer",
                principalColumn: "CustomerId");

            migrationBuilder.AddForeignKey(
                name: "FK_BrokerClientCode_Institution_InstitutionId",
                table: "BrokerClientCode",
                column: "InstitutionId",
                principalTable: "Institution",
                principalColumn: "InstitutionId");

            migrationBuilder.AddForeignKey(
                name: "FK_PortfolioAccounts_Customer_CustomerId",
                table: "PortfolioAccounts",
                column: "CustomerId",
                principalTable: "Customer",
                principalColumn: "CustomerId");

            migrationBuilder.AddForeignKey(
                name: "FK_PortfolioAccounts_Institution_InstitutionId",
                table: "PortfolioAccounts",
                column: "InstitutionId",
                principalTable: "Institution",
                principalColumn: "InstitutionId");
        }
    }
}
