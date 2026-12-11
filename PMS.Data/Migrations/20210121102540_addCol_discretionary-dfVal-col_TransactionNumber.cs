using Microsoft.EntityFrameworkCore.Migrations;

namespace PMS.Data.Migrations
{
    public partial class addCol_discretionarydfValcol_TransactionNumber : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Customer_FormStatus_StatusId",
                table: "Customer");

            migrationBuilder.DropIndex(
                name: "IX_Customer_StatusId",
                table: "Customer");

            migrationBuilder.DropColumn(
                name: "StatusId",
                table: "Customer");

            migrationBuilder.AlterColumn<string>(
                name: "TransactionNumber",
                table: "PortfolioTransactions",
                type: "nvarchar(450)",
                nullable: true,
                defaultValueSql: "'INT' + RIGHT('00000000' +  CAST(IDENT_CURRENT('[PortfolioTransactions]') AS VARCHAR(8)), 8)",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Discretionary",
                table: "PortfolioAccounts",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "StatusId",
                table: "Client",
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
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PortfolioTransactions_TransactionNumber",
                table: "PortfolioTransactions",
                column: "TransactionNumber",
                unique: true,
                filter: "[TransactionNumber] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Client_StatusId",
                table: "Client",
                column: "StatusId");

            migrationBuilder.AddForeignKey(
                name: "FK_Client_FormStatus_StatusId",
                table: "Client",
                column: "StatusId",
                principalTable: "FormStatus",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Client_FormStatus_StatusId",
                table: "Client");

            migrationBuilder.DropIndex(
                name: "IX_PortfolioTransactions_TransactionNumber",
                table: "PortfolioTransactions");

            migrationBuilder.DropIndex(
                name: "IX_Client_StatusId",
                table: "Client");

            migrationBuilder.DropColumn(
                name: "Discretionary",
                table: "PortfolioAccounts");

            migrationBuilder.DropColumn(
                name: "StatusId",
                table: "Client");

            migrationBuilder.AlterColumn<string>(
                name: "TransactionNumber",
                table: "PortfolioTransactions",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true,
                oldDefaultValueSql: "'INT' + RIGHT('00000000' +  CAST(IDENT_CURRENT('[PortfolioTransactions]') AS VARCHAR(8)), 8)");

            migrationBuilder.AlterColumn<string>(
                name: "PortfolioAccountNumber",
                table: "PortfolioAccounts",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true,
                oldComputedColumnSql: "case when [InstitutionId] is null then 'IND' + RIGHT('00000000' +  CAST([Id] AS VARCHAR(8)), 8) when [CustomerId] is null then 'INS' + RIGHT('00000000' +  CAST([Id] AS VARCHAR(8)), 8) else RIGHT('00000000' +  CAST([Id] AS VARCHAR(8)), 8) end");

            migrationBuilder.AddColumn<int>(
                name: "StatusId",
                table: "Customer",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Customer_StatusId",
                table: "Customer",
                column: "StatusId");

            migrationBuilder.AddForeignKey(
                name: "FK_Customer_FormStatus_StatusId",
                table: "Customer",
                column: "StatusId",
                principalTable: "FormStatus",
                principalColumn: "Id");
        }
    }
}
