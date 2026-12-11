using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace PMS.Data.Migrations
{
    public partial class IsActive_added_OrderMapping : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ApprovedByUser",
                table: "OrderMapping");

            migrationBuilder.DropColumn(
                name: "ChangedByUser",
                table: "OrderMapping");

            migrationBuilder.DropColumn(
                name: "CreatedByUser",
                table: "OrderMapping");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedDate",
                table: "OrderMapping",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<DateTime>(
                name: "ChangedDate",
                table: "OrderMapping",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<DateTime>(
                name: "ApprovedDate",
                table: "OrderMapping",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "OrderMapping",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrderMapping_ApprovedBy",
                table: "OrderMapping",
                column: "ApprovedBy");

            migrationBuilder.CreateIndex(
                name: "IX_OrderMapping_ChangedBy",
                table: "OrderMapping",
                column: "ChangedBy");

            migrationBuilder.CreateIndex(
                name: "IX_OrderMapping_CreatedBy",
                table: "OrderMapping",
                column: "CreatedBy");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderMapping_ApplicationUsers_ApprovedBy",
                table: "OrderMapping",
                column: "ApprovedBy",
                principalTable: "ApplicationUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderMapping_ApplicationUsers_ChangedBy",
                table: "OrderMapping",
                column: "ChangedBy",
                principalTable: "ApplicationUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderMapping_ApplicationUsers_CreatedBy",
                table: "OrderMapping",
                column: "CreatedBy",
                principalTable: "ApplicationUsers",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrderMapping_ApplicationUsers_ApprovedBy",
                table: "OrderMapping");

            migrationBuilder.DropForeignKey(
                name: "FK_OrderMapping_ApplicationUsers_ChangedBy",
                table: "OrderMapping");

            migrationBuilder.DropForeignKey(
                name: "FK_OrderMapping_ApplicationUsers_CreatedBy",
                table: "OrderMapping");

            migrationBuilder.DropIndex(
                name: "IX_OrderMapping_ApprovedBy",
                table: "OrderMapping");

            migrationBuilder.DropIndex(
                name: "IX_OrderMapping_ChangedBy",
                table: "OrderMapping");

            migrationBuilder.DropIndex(
                name: "IX_OrderMapping_CreatedBy",
                table: "OrderMapping");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "OrderMapping");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedDate",
                table: "OrderMapping",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "ChangedDate",
                table: "OrderMapping",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "ApprovedDate",
                table: "OrderMapping",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ApprovedByUser",
                table: "OrderMapping",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ChangedByUser",
                table: "OrderMapping",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedByUser",
                table: "OrderMapping",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
