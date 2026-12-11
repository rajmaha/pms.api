using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace PMS.Data.Migrations
{
    public partial class portfolioAccount_changeTrackFields : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ApprovedByUser",
                table: "PortfolioAccounts");

            migrationBuilder.DropColumn(
                name: "ChangedByUser",
                table: "PortfolioAccounts");

            migrationBuilder.DropColumn(
                name: "CreatedByUser",
                table: "PortfolioAccounts");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedDate",
                table: "PortfolioAccounts",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<DateTime>(
                name: "ChangedDate",
                table: "PortfolioAccounts",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<DateTime>(
                name: "ApprovedDate",
                table: "PortfolioAccounts",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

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

        protected override void Down(MigrationBuilder migrationBuilder)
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
                table: "PortfolioAccounts",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "ChangedDate",
                table: "PortfolioAccounts",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "ApprovedDate",
                table: "PortfolioAccounts",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ApprovedByUser",
                table: "PortfolioAccounts",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ChangedByUser",
                table: "PortfolioAccounts",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedByUser",
                table: "PortfolioAccounts",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
