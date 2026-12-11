using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace PMS.Data.Migrations
{
    public partial class col_changeTrackFieldsAddedtbl_MeroshareDetail : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ApprovedBy",
                table: "MeroShareDetail",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ApprovedByUserId",
                table: "MeroShareDetail",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ApprovedDate",
                table: "MeroShareDetail",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ChangedBy",
                table: "MeroShareDetail",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ChangedByUserId",
                table: "MeroShareDetail",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ChangedDate",
                table: "MeroShareDetail",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "MeroShareDetail",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CreatedByUserId",
                table: "MeroShareDetail",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "MeroShareDetail",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsApproved",
                table: "MeroShareDetail",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_MeroShareDetail_ApprovedByUserId",
                table: "MeroShareDetail",
                column: "ApprovedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_MeroShareDetail_ChangedByUserId",
                table: "MeroShareDetail",
                column: "ChangedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_MeroShareDetail_CreatedByUserId",
                table: "MeroShareDetail",
                column: "CreatedByUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_MeroShareDetail_ApplicationUsers_ApprovedByUserId",
                table: "MeroShareDetail",
                column: "ApprovedByUserId",
                principalTable: "ApplicationUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MeroShareDetail_ApplicationUsers_ChangedByUserId",
                table: "MeroShareDetail",
                column: "ChangedByUserId",
                principalTable: "ApplicationUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MeroShareDetail_ApplicationUsers_CreatedByUserId",
                table: "MeroShareDetail",
                column: "CreatedByUserId",
                principalTable: "ApplicationUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MeroShareDetail_ApplicationUsers_ApprovedByUserId",
                table: "MeroShareDetail");

            migrationBuilder.DropForeignKey(
                name: "FK_MeroShareDetail_ApplicationUsers_ChangedByUserId",
                table: "MeroShareDetail");

            migrationBuilder.DropForeignKey(
                name: "FK_MeroShareDetail_ApplicationUsers_CreatedByUserId",
                table: "MeroShareDetail");

            migrationBuilder.DropIndex(
                name: "IX_MeroShareDetail_ApprovedByUserId",
                table: "MeroShareDetail");

            migrationBuilder.DropIndex(
                name: "IX_MeroShareDetail_ChangedByUserId",
                table: "MeroShareDetail");

            migrationBuilder.DropIndex(
                name: "IX_MeroShareDetail_CreatedByUserId",
                table: "MeroShareDetail");

            migrationBuilder.DropColumn(
                name: "ApprovedBy",
                table: "MeroShareDetail");

            migrationBuilder.DropColumn(
                name: "ApprovedByUserId",
                table: "MeroShareDetail");

            migrationBuilder.DropColumn(
                name: "ApprovedDate",
                table: "MeroShareDetail");

            migrationBuilder.DropColumn(
                name: "ChangedBy",
                table: "MeroShareDetail");

            migrationBuilder.DropColumn(
                name: "ChangedByUserId",
                table: "MeroShareDetail");

            migrationBuilder.DropColumn(
                name: "ChangedDate",
                table: "MeroShareDetail");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "MeroShareDetail");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "MeroShareDetail");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "MeroShareDetail");

            migrationBuilder.DropColumn(
                name: "IsApproved",
                table: "MeroShareDetail");
        }
    }
}
