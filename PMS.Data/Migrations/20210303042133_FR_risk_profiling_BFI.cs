using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace PMS.Data.Migrations
{
    public partial class FR_risk_profiling_BFI : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedDate",
                table: "FixedDepositAccount",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddColumn<int>(
                name: "ApprovedBy",
                table: "FixedDepositAccount",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ApprovedDate",
                table: "FixedDepositAccount",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ChangedBy",
                table: "FixedDepositAccount",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ChangedDate",
                table: "FixedDepositAccount",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "FixedDepositAccount",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "FixedDepositAccount",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsApproved",
                table: "FixedDepositAccount",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "RiskGradingParameter",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Parameter = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RiskGradingParameter", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RiskLevel",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RiskName = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RiskLevel", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RiskGradingParameterDescription",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RiskLevelId = table.Column<int>(type: "int", nullable: false),
                    RiskGradingParameterId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RiskGradingParameterDescription", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RiskGradingParameterDescription_RiskGradingParameter_RiskGradingParameterId",
                        column: x => x.RiskGradingParameterId,
                        principalTable: "RiskGradingParameter",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RiskGradingParameterDescription_RiskLevel_RiskLevelId",
                        column: x => x.RiskLevelId,
                        principalTable: "RiskLevel",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "FDRiskProfiling",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FDAccountId = table.Column<int>(type: "int", nullable: false),
                    RiskGradingParameterDescriptionId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FDRiskProfiling", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FDRiskProfiling_FixedDepositAccount_FDAccountId",
                        column: x => x.FDAccountId,
                        principalTable: "FixedDepositAccount",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_FDRiskProfiling_RiskGradingParameterDescription_RiskGradingParameterDescriptionId",
                        column: x => x.RiskGradingParameterDescriptionId,
                        principalTable: "RiskGradingParameterDescription",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_FixedDepositAccount_ApprovedBy",
                table: "FixedDepositAccount",
                column: "ApprovedBy");

            migrationBuilder.CreateIndex(
                name: "IX_FixedDepositAccount_ChangedBy",
                table: "FixedDepositAccount",
                column: "ChangedBy");

            migrationBuilder.CreateIndex(
                name: "IX_FixedDepositAccount_CreatedBy",
                table: "FixedDepositAccount",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_FDRiskProfiling_FDAccountId",
                table: "FDRiskProfiling",
                column: "FDAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_FDRiskProfiling_RiskGradingParameterDescriptionId",
                table: "FDRiskProfiling",
                column: "RiskGradingParameterDescriptionId");

            migrationBuilder.CreateIndex(
                name: "IX_RiskGradingParameterDescription_RiskGradingParameterId",
                table: "RiskGradingParameterDescription",
                column: "RiskGradingParameterId");

            migrationBuilder.CreateIndex(
                name: "IX_RiskGradingParameterDescription_RiskLevelId",
                table: "RiskGradingParameterDescription",
                column: "RiskLevelId");

            migrationBuilder.AddForeignKey(
                name: "FK_FixedDepositAccount_ApplicationUsers_ApprovedBy",
                table: "FixedDepositAccount",
                column: "ApprovedBy",
                principalTable: "ApplicationUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_FixedDepositAccount_ApplicationUsers_ChangedBy",
                table: "FixedDepositAccount",
                column: "ChangedBy",
                principalTable: "ApplicationUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_FixedDepositAccount_ApplicationUsers_CreatedBy",
                table: "FixedDepositAccount",
                column: "CreatedBy",
                principalTable: "ApplicationUsers",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FixedDepositAccount_ApplicationUsers_ApprovedBy",
                table: "FixedDepositAccount");

            migrationBuilder.DropForeignKey(
                name: "FK_FixedDepositAccount_ApplicationUsers_ChangedBy",
                table: "FixedDepositAccount");

            migrationBuilder.DropForeignKey(
                name: "FK_FixedDepositAccount_ApplicationUsers_CreatedBy",
                table: "FixedDepositAccount");

            migrationBuilder.DropTable(
                name: "FDRiskProfiling");

            migrationBuilder.DropTable(
                name: "RiskGradingParameterDescription");

            migrationBuilder.DropTable(
                name: "RiskGradingParameter");

            migrationBuilder.DropTable(
                name: "RiskLevel");

            migrationBuilder.DropIndex(
                name: "IX_FixedDepositAccount_ApprovedBy",
                table: "FixedDepositAccount");

            migrationBuilder.DropIndex(
                name: "IX_FixedDepositAccount_ChangedBy",
                table: "FixedDepositAccount");

            migrationBuilder.DropIndex(
                name: "IX_FixedDepositAccount_CreatedBy",
                table: "FixedDepositAccount");

            migrationBuilder.DropColumn(
                name: "ApprovedBy",
                table: "FixedDepositAccount");

            migrationBuilder.DropColumn(
                name: "ApprovedDate",
                table: "FixedDepositAccount");

            migrationBuilder.DropColumn(
                name: "ChangedBy",
                table: "FixedDepositAccount");

            migrationBuilder.DropColumn(
                name: "ChangedDate",
                table: "FixedDepositAccount");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "FixedDepositAccount");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "FixedDepositAccount");

            migrationBuilder.DropColumn(
                name: "IsApproved",
                table: "FixedDepositAccount");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedDate",
                table: "FixedDepositAccount",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);
        }
    }
}
