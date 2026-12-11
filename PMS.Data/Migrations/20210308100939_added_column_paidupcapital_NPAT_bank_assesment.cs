using Microsoft.EntityFrameworkCore.Migrations;

namespace PMS.Data.Migrations
{
    public partial class added_column_paidupcapital_NPAT_bank_assesment : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "NPAT",
                table: "BankAssessmentParameter",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "PaidUpCapital",
                table: "BankAssessmentParameter",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NPAT",
                table: "BankAssessmentParameter");

            migrationBuilder.DropColumn(
                name: "PaidUpCapital",
                table: "BankAssessmentParameter");
        }
    }
}
