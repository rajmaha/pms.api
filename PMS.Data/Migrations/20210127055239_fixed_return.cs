using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace PMS.Data.Migrations
{
    public partial class fixed_return : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BankAssessmentParameter",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CAR = table.Column<float>(type: "real", nullable: false),
                    CDRatio = table.Column<float>(type: "real", nullable: false),
                    NPA = table.Column<float>(type: "real", nullable: false),
                    NetWorthPerShare = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ROE = table.Column<float>(type: "real", nullable: false),
                    LiquidityRatio = table.Column<float>(type: "real", nullable: false),
                    BankId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BankAssessmentParameter", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BankAssessmentParameter_Bank_BankId",
                        column: x => x.BankId,
                        principalTable: "Bank",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "BFIBankAccount",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BankAccountNo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    BfiId = table.Column<int>(type: "int", nullable: false),
                    BfiBranchId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BFIBankAccount", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BFIBankAccount_Bank_BfiId",
                        column: x => x.BfiId,
                        principalTable: "Bank",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BFIBankAccount_BankBranch_BfiBranchId",
                        column: x => x.BfiBranchId,
                        principalTable: "BankBranch",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "FixedDepositAccount",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AccountOpeningDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AccountMaturityDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AccountNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    InterestAccountNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    AccountTitles = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    InvestmentAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    InterestRate = table.Column<float>(type: "real", nullable: false),
                    ClientInterestRate = table.Column<float>(type: "real", nullable: false),
                    OwnSharePercent = table.Column<float>(type: "real", nullable: false),
                    BranchSharePercent = table.Column<float>(type: "real", nullable: false),
                    SebonCommissionPercent = table.Column<float>(type: "real", nullable: false),
                    TdsPercent = table.Column<float>(type: "real", nullable: false),
                    RelationManagerId = table.Column<int>(type: "int", nullable: false),
                    ReferringBranchId = table.Column<int>(type: "int", nullable: false),
                    BfiForInterestId = table.Column<int>(type: "int", nullable: false),
                    BfiForInteresetId = table.Column<int>(type: "int", nullable: true),
                    BfiBranchId = table.Column<int>(type: "int", nullable: false),
                    BfiId = table.Column<int>(type: "int", nullable: false),
                    ClientId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FixedDepositAccount", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FixedDepositAccount_ApplicationUsers_RelationManagerId",
                        column: x => x.RelationManagerId,
                        principalTable: "ApplicationUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FixedDepositAccount_Bank_BfiForInteresetId",
                        column: x => x.BfiForInteresetId,
                        principalTable: "Bank",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FixedDepositAccount_Bank_BfiId",
                        column: x => x.BfiId,
                        principalTable: "Bank",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_FixedDepositAccount_BankBranch_BfiBranchId",
                        column: x => x.BfiBranchId,
                        principalTable: "BankBranch",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_FixedDepositAccount_Client_ClientId",
                        column: x => x.ClientId,
                        principalTable: "Client",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_FixedDepositAccount_CompanyBranch_ReferringBranchId",
                        column: x => x.ReferringBranchId,
                        principalTable: "CompanyBranch",
                        principalColumn: "CompanyBranchId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BankAssessmentParameter_BankId",
                table: "BankAssessmentParameter",
                column: "BankId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BFIBankAccount_BfiBranchId",
                table: "BFIBankAccount",
                column: "BfiBranchId");

            migrationBuilder.CreateIndex(
                name: "IX_BFIBankAccount_BfiId",
                table: "BFIBankAccount",
                column: "BfiId");

            migrationBuilder.CreateIndex(
                name: "IX_FixedDepositAccount_BfiBranchId",
                table: "FixedDepositAccount",
                column: "BfiBranchId");

            migrationBuilder.CreateIndex(
                name: "IX_FixedDepositAccount_BfiForInteresetId",
                table: "FixedDepositAccount",
                column: "BfiForInteresetId");

            migrationBuilder.CreateIndex(
                name: "IX_FixedDepositAccount_BfiId",
                table: "FixedDepositAccount",
                column: "BfiId");

            migrationBuilder.CreateIndex(
                name: "IX_FixedDepositAccount_ClientId",
                table: "FixedDepositAccount",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_FixedDepositAccount_ReferringBranchId",
                table: "FixedDepositAccount",
                column: "ReferringBranchId");

            migrationBuilder.CreateIndex(
                name: "IX_FixedDepositAccount_RelationManagerId",
                table: "FixedDepositAccount",
                column: "RelationManagerId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BankAssessmentParameter");

            migrationBuilder.DropTable(
                name: "BFIBankAccount");

            migrationBuilder.DropTable(
                name: "FixedDepositAccount");
        }
    }
}
