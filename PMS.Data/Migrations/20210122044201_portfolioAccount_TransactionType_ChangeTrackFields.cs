using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace PMS.Data.Migrations
{
    public partial class portfolioAccount_TransactionType_ChangeTrackFields : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PortfolioAccounts_ApplicationUsers_ApprovedByUserId",
                table: "PortfolioAccounts");

            migrationBuilder.DropForeignKey(
                name: "FK_PortfolioAccounts_ApplicationUsers_ChangedByUserId",
                table: "PortfolioAccounts");

            migrationBuilder.DropForeignKey(
                name: "FK_PortfolioAccounts_ApplicationUsers_CreatedByUserId",
                table: "PortfolioAccounts");

            migrationBuilder.DropIndex(
                name: "IX_PortfolioAccounts_ApprovedByUserId",
                table: "PortfolioAccounts");

            migrationBuilder.DropIndex(
                name: "IX_PortfolioAccounts_ChangedByUserId",
                table: "PortfolioAccounts");

            migrationBuilder.DropIndex(
                name: "IX_PortfolioAccounts_CreatedByUserId",
                table: "PortfolioAccounts");

            migrationBuilder.DropColumn(
                name: "ApprovedByUser",
                table: "TransactionType");

            migrationBuilder.DropColumn(
                name: "ChangedByUser",
                table: "TransactionType");

            migrationBuilder.DropColumn(
                name: "CreatedByUser",
                table: "TransactionType");

            migrationBuilder.DropColumn(
                name: "ApprovedByUserId",
                table: "PortfolioAccounts");

            migrationBuilder.DropColumn(
                name: "ChangedByUserId",
                table: "PortfolioAccounts");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "PortfolioAccounts");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedDate",
                table: "TransactionType",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<DateTime>(
                name: "ChangedDate",
                table: "TransactionType",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<DateTime>(
                name: "ApprovedDate",
                table: "TransactionType",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.CreateIndex(
                name: "IX_TransactionType_ApprovedBy",
                table: "TransactionType",
                column: "ApprovedBy");

            migrationBuilder.CreateIndex(
                name: "IX_TransactionType_ChangedBy",
                table: "TransactionType",
                column: "ChangedBy");

            migrationBuilder.CreateIndex(
                name: "IX_TransactionType_CreatedBy",
                table: "TransactionType",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_PortfolioAccounts_ApprovedBy",
                table: "PortfolioAccounts",
                column: "ApprovedBy");

            migrationBuilder.CreateIndex(
                name: "IX_PortfolioAccounts_ChangedBy",
                table: "PortfolioAccounts",
                column: "ChangedBy");

            migrationBuilder.CreateIndex(
                name: "IX_PortfolioAccounts_CreatedBy",
                table: "PortfolioAccounts",
                column: "CreatedBy");

            migrationBuilder.AddForeignKey(
                name: "FK_PortfolioAccounts_ApplicationUsers_ApprovedBy",
                table: "PortfolioAccounts",
                column: "ApprovedBy",
                principalTable: "ApplicationUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PortfolioAccounts_ApplicationUsers_ChangedBy",
                table: "PortfolioAccounts",
                column: "ChangedBy",
                principalTable: "ApplicationUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PortfolioAccounts_ApplicationUsers_CreatedBy",
                table: "PortfolioAccounts",
                column: "CreatedBy",
                principalTable: "ApplicationUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_TransactionType_ApplicationUsers_ApprovedBy",
                table: "TransactionType",
                column: "ApprovedBy",
                principalTable: "ApplicationUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_TransactionType_ApplicationUsers_ChangedBy",
                table: "TransactionType",
                column: "ChangedBy",
                principalTable: "ApplicationUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_TransactionType_ApplicationUsers_CreatedBy",
                table: "TransactionType",
                column: "CreatedBy",
                principalTable: "ApplicationUsers",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PortfolioAccounts_ApplicationUsers_ApprovedBy",
                table: "PortfolioAccounts");

            migrationBuilder.DropForeignKey(
                name: "FK_PortfolioAccounts_ApplicationUsers_ChangedBy",
                table: "PortfolioAccounts");

            migrationBuilder.DropForeignKey(
                name: "FK_PortfolioAccounts_ApplicationUsers_CreatedBy",
                table: "PortfolioAccounts");

            migrationBuilder.DropForeignKey(
                name: "FK_TransactionType_ApplicationUsers_ApprovedBy",
                table: "TransactionType");

            migrationBuilder.DropForeignKey(
                name: "FK_TransactionType_ApplicationUsers_ChangedBy",
                table: "TransactionType");

            migrationBuilder.DropForeignKey(
                name: "FK_TransactionType_ApplicationUsers_CreatedBy",
                table: "TransactionType");

            migrationBuilder.DropIndex(
                name: "IX_TransactionType_ApprovedBy",
                table: "TransactionType");

            migrationBuilder.DropIndex(
                name: "IX_TransactionType_ChangedBy",
                table: "TransactionType");

            migrationBuilder.DropIndex(
                name: "IX_TransactionType_CreatedBy",
                table: "TransactionType");

            migrationBuilder.DropIndex(
                name: "IX_PortfolioAccounts_ApprovedBy",
                table: "PortfolioAccounts");

            migrationBuilder.DropIndex(
                name: "IX_PortfolioAccounts_ChangedBy",
                table: "PortfolioAccounts");

            migrationBuilder.DropIndex(
                name: "IX_PortfolioAccounts_CreatedBy",
                table: "PortfolioAccounts");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedDate",
                table: "TransactionType",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "ChangedDate",
                table: "TransactionType",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "ApprovedDate",
                table: "TransactionType",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ApprovedByUser",
                table: "TransactionType",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ChangedByUser",
                table: "TransactionType",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedByUser",
                table: "TransactionType",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ApprovedByUserId",
                table: "PortfolioAccounts",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ChangedByUserId",
                table: "PortfolioAccounts",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CreatedByUserId",
                table: "PortfolioAccounts",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PortfolioAccounts_ApprovedByUserId",
                table: "PortfolioAccounts",
                column: "ApprovedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_PortfolioAccounts_ChangedByUserId",
                table: "PortfolioAccounts",
                column: "ChangedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_PortfolioAccounts_CreatedByUserId",
                table: "PortfolioAccounts",
                column: "CreatedByUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_PortfolioAccounts_ApplicationUsers_ApprovedByUserId",
                table: "PortfolioAccounts",
                column: "ApprovedByUserId",
                principalTable: "ApplicationUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PortfolioAccounts_ApplicationUsers_ChangedByUserId",
                table: "PortfolioAccounts",
                column: "ChangedByUserId",
                principalTable: "ApplicationUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PortfolioAccounts_ApplicationUsers_CreatedByUserId",
                table: "PortfolioAccounts",
                column: "CreatedByUserId",
                principalTable: "ApplicationUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
