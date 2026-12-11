using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace PMS.Data.Migrations
{
    public partial class bank_assessment : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ApprovedBy",
                table: "BankAssessmentParameter",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ApprovedDate",
                table: "BankAssessmentParameter",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ChangedBy",
                table: "BankAssessmentParameter",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ChangedDate",
                table: "BankAssessmentParameter",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "BankAssessmentParameter",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "BankAssessmentParameter",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "FiscalPaymentPeriod",
                table: "BankAssessmentParameter",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "FiscalYearId",
                table: "BankAssessmentParameter",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "BankAssessmentParameter",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsApproved",
                table: "BankAssessmentParameter",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_BankAssessmentParameter_ApprovedBy",
                table: "BankAssessmentParameter",
                column: "ApprovedBy");

            migrationBuilder.CreateIndex(
                name: "IX_BankAssessmentParameter_ChangedBy",
                table: "BankAssessmentParameter",
                column: "ChangedBy");

            migrationBuilder.CreateIndex(
                name: "IX_BankAssessmentParameter_CreatedBy",
                table: "BankAssessmentParameter",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_BankAssessmentParameter_FiscalYearId",
                table: "BankAssessmentParameter",
                column: "FiscalYearId");

            migrationBuilder.AddForeignKey(
                name: "FK_BankAssessmentParameter_ApplicationUsers_ApprovedBy",
                table: "BankAssessmentParameter",
                column: "ApprovedBy",
                principalTable: "ApplicationUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_BankAssessmentParameter_ApplicationUsers_ChangedBy",
                table: "BankAssessmentParameter",
                column: "ChangedBy",
                principalTable: "ApplicationUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_BankAssessmentParameter_ApplicationUsers_CreatedBy",
                table: "BankAssessmentParameter",
                column: "CreatedBy",
                principalTable: "ApplicationUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_BankAssessmentParameter_FiscalYear_FiscalYearId",
                table: "BankAssessmentParameter",
                column: "FiscalYearId",
                principalTable: "FiscalYear",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BankAssessmentParameter_ApplicationUsers_ApprovedBy",
                table: "BankAssessmentParameter");

            migrationBuilder.DropForeignKey(
                name: "FK_BankAssessmentParameter_ApplicationUsers_ChangedBy",
                table: "BankAssessmentParameter");

            migrationBuilder.DropForeignKey(
                name: "FK_BankAssessmentParameter_ApplicationUsers_CreatedBy",
                table: "BankAssessmentParameter");

            migrationBuilder.DropForeignKey(
                name: "FK_BankAssessmentParameter_FiscalYear_FiscalYearId",
                table: "BankAssessmentParameter");

            migrationBuilder.DropIndex(
                name: "IX_BankAssessmentParameter_ApprovedBy",
                table: "BankAssessmentParameter");

            migrationBuilder.DropIndex(
                name: "IX_BankAssessmentParameter_ChangedBy",
                table: "BankAssessmentParameter");

            migrationBuilder.DropIndex(
                name: "IX_BankAssessmentParameter_CreatedBy",
                table: "BankAssessmentParameter");

            migrationBuilder.DropIndex(
                name: "IX_BankAssessmentParameter_FiscalYearId",
                table: "BankAssessmentParameter");

            migrationBuilder.DropColumn(
                name: "ApprovedBy",
                table: "BankAssessmentParameter");

            migrationBuilder.DropColumn(
                name: "ApprovedDate",
                table: "BankAssessmentParameter");

            migrationBuilder.DropColumn(
                name: "ChangedBy",
                table: "BankAssessmentParameter");

            migrationBuilder.DropColumn(
                name: "ChangedDate",
                table: "BankAssessmentParameter");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "BankAssessmentParameter");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "BankAssessmentParameter");

            migrationBuilder.DropColumn(
                name: "FiscalPaymentPeriod",
                table: "BankAssessmentParameter");

            migrationBuilder.DropColumn(
                name: "FiscalYearId",
                table: "BankAssessmentParameter");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "BankAssessmentParameter");

            migrationBuilder.DropColumn(
                name: "IsApproved",
                table: "BankAssessmentParameter");
        }
    }
}
