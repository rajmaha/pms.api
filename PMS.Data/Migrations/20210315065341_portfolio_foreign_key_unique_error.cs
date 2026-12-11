using Microsoft.EntityFrameworkCore.Migrations;

namespace PMS.Data.Migrations
{
    public partial class portfolio_foreign_key_unique_error : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PortfolioTransactions_TransactionNumber",
                table: "PortfolioTransactions");

            migrationBuilder.AlterColumn<string>(
                name: "TransactionNumber",
                table: "PortfolioTransactions",
                type: "nvarchar(max)",
                nullable: true,
                defaultValueSql: "'INT' + RIGHT('00000000' +  CAST(IDENT_CURRENT('[PortfolioTransactions]') AS VARCHAR(8)), 8)",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true,
                oldDefaultValueSql: "'INT' + RIGHT('00000000' +  CAST(IDENT_CURRENT('[PortfolioTransactions]') AS VARCHAR(8)), 8)");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "TransactionNumber",
                table: "PortfolioTransactions",
                type: "nvarchar(450)",
                nullable: true,
                defaultValueSql: "'INT' + RIGHT('00000000' +  CAST(IDENT_CURRENT('[PortfolioTransactions]') AS VARCHAR(8)), 8)",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true,
                oldDefaultValueSql: "'INT' + RIGHT('00000000' +  CAST(IDENT_CURRENT('[PortfolioTransactions]') AS VARCHAR(8)), 8)");

            migrationBuilder.CreateIndex(
                name: "IX_PortfolioTransactions_TransactionNumber",
                table: "PortfolioTransactions",
                column: "TransactionNumber",
                unique: true,
                filter: "[TransactionNumber] IS NOT NULL");
        }
    }
}
