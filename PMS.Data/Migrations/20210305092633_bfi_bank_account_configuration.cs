using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace PMS.Data.Migrations
{
    public partial class bfi_bank_account_configuration : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Discretionary",
                table: "PortfolioAccounts");

            migrationBuilder.AddColumn<int>(
                name: "ApprovedBy",
                table: "BFIBankAccount",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ApprovedDate",
                table: "BFIBankAccount",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ChangedBy",
                table: "BFIBankAccount",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ChangedDate",
                table: "BFIBankAccount",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "BFIBankAccount",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "BFIBankAccount",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "BFIBankAccount",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsApproved",
                table: "BFIBankAccount",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_BFIBankAccount_ApprovedBy",
                table: "BFIBankAccount",
                column: "ApprovedBy");

            migrationBuilder.CreateIndex(
                name: "IX_BFIBankAccount_ChangedBy",
                table: "BFIBankAccount",
                column: "ChangedBy");

            migrationBuilder.CreateIndex(
                name: "IX_BFIBankAccount_CreatedBy",
                table: "BFIBankAccount",
                column: "CreatedBy");

            migrationBuilder.AddForeignKey(
                name: "FK_BFIBankAccount_ApplicationUsers_ApprovedBy",
                table: "BFIBankAccount",
                column: "ApprovedBy",
                principalTable: "ApplicationUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_BFIBankAccount_ApplicationUsers_ChangedBy",
                table: "BFIBankAccount",
                column: "ChangedBy",
                principalTable: "ApplicationUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_BFIBankAccount_ApplicationUsers_CreatedBy",
                table: "BFIBankAccount",
                column: "CreatedBy",
                principalTable: "ApplicationUsers",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BFIBankAccount_ApplicationUsers_ApprovedBy",
                table: "BFIBankAccount");

            migrationBuilder.DropForeignKey(
                name: "FK_BFIBankAccount_ApplicationUsers_ChangedBy",
                table: "BFIBankAccount");

            migrationBuilder.DropForeignKey(
                name: "FK_BFIBankAccount_ApplicationUsers_CreatedBy",
                table: "BFIBankAccount");

            migrationBuilder.DropIndex(
                name: "IX_BFIBankAccount_ApprovedBy",
                table: "BFIBankAccount");

            migrationBuilder.DropIndex(
                name: "IX_BFIBankAccount_ChangedBy",
                table: "BFIBankAccount");

            migrationBuilder.DropIndex(
                name: "IX_BFIBankAccount_CreatedBy",
                table: "BFIBankAccount");

            migrationBuilder.DropColumn(
                name: "ApprovedBy",
                table: "BFIBankAccount");

            migrationBuilder.DropColumn(
                name: "ApprovedDate",
                table: "BFIBankAccount");

            migrationBuilder.DropColumn(
                name: "ChangedBy",
                table: "BFIBankAccount");

            migrationBuilder.DropColumn(
                name: "ChangedDate",
                table: "BFIBankAccount");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "BFIBankAccount");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "BFIBankAccount");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "BFIBankAccount");

            migrationBuilder.DropColumn(
                name: "IsApproved",
                table: "BFIBankAccount");

            migrationBuilder.AddColumn<bool>(
                name: "Discretionary",
                table: "PortfolioAccounts",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
