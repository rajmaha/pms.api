using Microsoft.EntityFrameworkCore.Migrations;

namespace PMS.Data.Migrations
{
    public partial class BFI : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BankAssessmentParameter_Bank_BankId",
                table: "BankAssessmentParameter");

            migrationBuilder.DropForeignKey(
                name: "FK_BFIBankAccount_Bank_BfiId",
                table: "BFIBankAccount");

            migrationBuilder.DropForeignKey(
                name: "FK_FixedDepositAccount_Bank_BfiId",
                table: "FixedDepositAccount");

            migrationBuilder.DropIndex(
                name: "IX_BankAssessmentParameter_BankId",
                table: "BankAssessmentParameter");

            migrationBuilder.RenameColumn(
                name: "BankId",
                table: "BankAssessmentParameter",
                newName: "BfiId");

            migrationBuilder.AddColumn<int>(
                name: "BankId",
                table: "BFIBankAccount",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "BankAssessmentParameterId",
                table: "Bank",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Bfi",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BankId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bfi", x => x.id);
                    table.ForeignKey(
                        name: "FK_Bfi_Bank_BankId",
                        column: x => x.BankId,
                        principalTable: "Bank",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_BFIBankAccount_BankId",
                table: "BFIBankAccount",
                column: "BankId");

            migrationBuilder.CreateIndex(
                name: "IX_BankAssessmentParameter_BfiId",
                table: "BankAssessmentParameter",
                column: "BfiId");

            migrationBuilder.CreateIndex(
                name: "IX_Bank_BankAssessmentParameterId",
                table: "Bank",
                column: "BankAssessmentParameterId");

            migrationBuilder.CreateIndex(
                name: "IX_Bfi_BankId",
                table: "Bfi",
                column: "BankId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Bank_BankAssessmentParameter_BankAssessmentParameterId",
                table: "Bank",
                column: "BankAssessmentParameterId",
                principalTable: "BankAssessmentParameter",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_BankAssessmentParameter_Bfi_BfiId",
                table: "BankAssessmentParameter",
                column: "BfiId",
                principalTable: "Bfi",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_BFIBankAccount_Bank_BankId",
                table: "BFIBankAccount",
                column: "BankId",
                principalTable: "Bank",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_BFIBankAccount_Bfi_BfiId",
                table: "BFIBankAccount",
                column: "BfiId",
                principalTable: "Bfi",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_FixedDepositAccount_Bfi_BfiId",
                table: "FixedDepositAccount",
                column: "BfiId",
                principalTable: "Bfi",
                principalColumn: "id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bank_BankAssessmentParameter_BankAssessmentParameterId",
                table: "Bank");

            migrationBuilder.DropForeignKey(
                name: "FK_BankAssessmentParameter_Bfi_BfiId",
                table: "BankAssessmentParameter");

            migrationBuilder.DropForeignKey(
                name: "FK_BFIBankAccount_Bank_BankId",
                table: "BFIBankAccount");

            migrationBuilder.DropForeignKey(
                name: "FK_BFIBankAccount_Bfi_BfiId",
                table: "BFIBankAccount");

            migrationBuilder.DropForeignKey(
                name: "FK_FixedDepositAccount_Bfi_BfiId",
                table: "FixedDepositAccount");

            migrationBuilder.DropTable(
                name: "Bfi");

            migrationBuilder.DropIndex(
                name: "IX_BFIBankAccount_BankId",
                table: "BFIBankAccount");

            migrationBuilder.DropIndex(
                name: "IX_BankAssessmentParameter_BfiId",
                table: "BankAssessmentParameter");

            migrationBuilder.DropIndex(
                name: "IX_Bank_BankAssessmentParameterId",
                table: "Bank");

            migrationBuilder.DropColumn(
                name: "BankId",
                table: "BFIBankAccount");

            migrationBuilder.DropColumn(
                name: "BankAssessmentParameterId",
                table: "Bank");

            migrationBuilder.RenameColumn(
                name: "BfiId",
                table: "BankAssessmentParameter",
                newName: "BankId");

            migrationBuilder.CreateIndex(
                name: "IX_BankAssessmentParameter_BankId",
                table: "BankAssessmentParameter",
                column: "BankId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_BankAssessmentParameter_Bank_BankId",
                table: "BankAssessmentParameter",
                column: "BankId",
                principalTable: "Bank",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_BFIBankAccount_Bank_BfiId",
                table: "BFIBankAccount",
                column: "BfiId",
                principalTable: "Bank",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_FixedDepositAccount_Bank_BfiId",
                table: "FixedDepositAccount",
                column: "BfiId",
                principalTable: "Bank",
                principalColumn: "Id");
        }
    }
}
