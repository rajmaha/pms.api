using Microsoft.EntityFrameworkCore.Migrations;

namespace PMS.Data.Migrations
{
    public partial class fd_deposit_risk_profiling : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "AccountNumber",
                table: "FixedDepositAccount",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                computedColumnSql: "'FR' + RIGHT('00000000' +  CAST([Id] AS VARCHAR(8)), 8)",
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "AccountNumber",
                table: "FixedDepositAccount",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true,
                oldComputedColumnSql: "'FR' + RIGHT('00000000' +  CAST([Id] AS VARCHAR(8)), 8)");
        }
    }
}
