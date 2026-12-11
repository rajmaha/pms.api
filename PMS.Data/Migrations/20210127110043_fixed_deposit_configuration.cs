using Microsoft.EntityFrameworkCore.Migrations;

namespace PMS.Data.Migrations
{
    public partial class fixed_deposit_configuration : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FixedDepositAccount_Bank_BfiForInteresetId",
                table: "FixedDepositAccount");

            migrationBuilder.DropIndex(
                name: "IX_FixedDepositAccount_BfiForInteresetId",
                table: "FixedDepositAccount");

            migrationBuilder.DropColumn(
                name: "BfiForInteresetId",
                table: "FixedDepositAccount");

            migrationBuilder.CreateIndex(
                name: "IX_FixedDepositAccount_BfiForInterestId",
                table: "FixedDepositAccount",
                column: "BfiForInterestId");

            migrationBuilder.AddForeignKey(
                name: "FK_FixedDepositAccount_Bank_BfiForInterestId",
                table: "FixedDepositAccount",
                column: "BfiForInterestId",
                principalTable: "Bank",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FixedDepositAccount_Bank_BfiForInterestId",
                table: "FixedDepositAccount");

            migrationBuilder.DropIndex(
                name: "IX_FixedDepositAccount_BfiForInterestId",
                table: "FixedDepositAccount");

            migrationBuilder.AddColumn<int>(
                name: "BfiForInteresetId",
                table: "FixedDepositAccount",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_FixedDepositAccount_BfiForInteresetId",
                table: "FixedDepositAccount",
                column: "BfiForInteresetId");

            migrationBuilder.AddForeignKey(
                name: "FK_FixedDepositAccount_Bank_BfiForInteresetId",
                table: "FixedDepositAccount",
                column: "BfiForInteresetId",
                principalTable: "Bank",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
