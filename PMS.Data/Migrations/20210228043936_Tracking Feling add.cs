using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace PMS.Data.Migrations
{
    public partial class TrackingFelingadd : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ApprovedBy",
                table: "ChargeTransactionType",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ApprovedByUserId",
                table: "ChargeTransactionType",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ApprovedDate",
                table: "ChargeTransactionType",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ChangedBy",
                table: "ChargeTransactionType",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ChangedByUserId",
                table: "ChargeTransactionType",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ChangedDate",
                table: "ChargeTransactionType",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "ChargeTransactionType",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CreatedByUserId",
                table: "ChargeTransactionType",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "ChargeTransactionType",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "ChargeTransactionType",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsApproved",
                table: "ChargeTransactionType",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "ApprovedBy",
                table: "ChargePortfolioProduct",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ApprovedByUserId",
                table: "ChargePortfolioProduct",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ApprovedDate",
                table: "ChargePortfolioProduct",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ChangedBy",
                table: "ChargePortfolioProduct",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ChangedByUserId",
                table: "ChargePortfolioProduct",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ChangedDate",
                table: "ChargePortfolioProduct",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "ChargePortfolioProduct",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CreatedByUserId",
                table: "ChargePortfolioProduct",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "ChargePortfolioProduct",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "ChargePortfolioProduct",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsApproved",
                table: "ChargePortfolioProduct",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "ApprovedBy",
                table: "ChargeGroup",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ApprovedByUserId",
                table: "ChargeGroup",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ApprovedDate",
                table: "ChargeGroup",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ChangedBy",
                table: "ChargeGroup",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ChangedByUserId",
                table: "ChargeGroup",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ChangedDate",
                table: "ChargeGroup",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "ChargeGroup",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CreatedByUserId",
                table: "ChargeGroup",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "ChargeGroup",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "ChargeGroup",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsApproved",
                table: "ChargeGroup",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "ApprovedBy",
                table: "ChargeClientType",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ApprovedByUserId",
                table: "ChargeClientType",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ApprovedDate",
                table: "ChargeClientType",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ChangedBy",
                table: "ChargeClientType",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ChangedByUserId",
                table: "ChargeClientType",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ChangedDate",
                table: "ChargeClientType",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "ChargeClientType",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CreatedByUserId",
                table: "ChargeClientType",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "ChargeClientType",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "ChargeClientType",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsApproved",
                table: "ChargeClientType",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_ChargeTransactionType_ApprovedByUserId",
                table: "ChargeTransactionType",
                column: "ApprovedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ChargeTransactionType_ChangedByUserId",
                table: "ChargeTransactionType",
                column: "ChangedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ChargeTransactionType_CreatedByUserId",
                table: "ChargeTransactionType",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ChargePortfolioProduct_ApprovedByUserId",
                table: "ChargePortfolioProduct",
                column: "ApprovedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ChargePortfolioProduct_ChangedByUserId",
                table: "ChargePortfolioProduct",
                column: "ChangedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ChargePortfolioProduct_CreatedByUserId",
                table: "ChargePortfolioProduct",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ChargeGroup_ApprovedByUserId",
                table: "ChargeGroup",
                column: "ApprovedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ChargeGroup_ChangedByUserId",
                table: "ChargeGroup",
                column: "ChangedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ChargeGroup_CreatedByUserId",
                table: "ChargeGroup",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ChargeClientType_ApprovedByUserId",
                table: "ChargeClientType",
                column: "ApprovedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ChargeClientType_ChangedByUserId",
                table: "ChargeClientType",
                column: "ChangedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ChargeClientType_CreatedByUserId",
                table: "ChargeClientType",
                column: "CreatedByUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_ChargeClientType_ApplicationUsers_ApprovedByUserId",
                table: "ChargeClientType",
                column: "ApprovedByUserId",
                principalTable: "ApplicationUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ChargeClientType_ApplicationUsers_ChangedByUserId",
                table: "ChargeClientType",
                column: "ChangedByUserId",
                principalTable: "ApplicationUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ChargeClientType_ApplicationUsers_CreatedByUserId",
                table: "ChargeClientType",
                column: "CreatedByUserId",
                principalTable: "ApplicationUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ChargeGroup_ApplicationUsers_ApprovedByUserId",
                table: "ChargeGroup",
                column: "ApprovedByUserId",
                principalTable: "ApplicationUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ChargeGroup_ApplicationUsers_ChangedByUserId",
                table: "ChargeGroup",
                column: "ChangedByUserId",
                principalTable: "ApplicationUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ChargeGroup_ApplicationUsers_CreatedByUserId",
                table: "ChargeGroup",
                column: "CreatedByUserId",
                principalTable: "ApplicationUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ChargePortfolioProduct_ApplicationUsers_ApprovedByUserId",
                table: "ChargePortfolioProduct",
                column: "ApprovedByUserId",
                principalTable: "ApplicationUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ChargePortfolioProduct_ApplicationUsers_ChangedByUserId",
                table: "ChargePortfolioProduct",
                column: "ChangedByUserId",
                principalTable: "ApplicationUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ChargePortfolioProduct_ApplicationUsers_CreatedByUserId",
                table: "ChargePortfolioProduct",
                column: "CreatedByUserId",
                principalTable: "ApplicationUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ChargeTransactionType_ApplicationUsers_ApprovedByUserId",
                table: "ChargeTransactionType",
                column: "ApprovedByUserId",
                principalTable: "ApplicationUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ChargeTransactionType_ApplicationUsers_ChangedByUserId",
                table: "ChargeTransactionType",
                column: "ChangedByUserId",
                principalTable: "ApplicationUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ChargeTransactionType_ApplicationUsers_CreatedByUserId",
                table: "ChargeTransactionType",
                column: "CreatedByUserId",
                principalTable: "ApplicationUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ChargeClientType_ApplicationUsers_ApprovedByUserId",
                table: "ChargeClientType");

            migrationBuilder.DropForeignKey(
                name: "FK_ChargeClientType_ApplicationUsers_ChangedByUserId",
                table: "ChargeClientType");

            migrationBuilder.DropForeignKey(
                name: "FK_ChargeClientType_ApplicationUsers_CreatedByUserId",
                table: "ChargeClientType");

            migrationBuilder.DropForeignKey(
                name: "FK_ChargeGroup_ApplicationUsers_ApprovedByUserId",
                table: "ChargeGroup");

            migrationBuilder.DropForeignKey(
                name: "FK_ChargeGroup_ApplicationUsers_ChangedByUserId",
                table: "ChargeGroup");

            migrationBuilder.DropForeignKey(
                name: "FK_ChargeGroup_ApplicationUsers_CreatedByUserId",
                table: "ChargeGroup");

            migrationBuilder.DropForeignKey(
                name: "FK_ChargePortfolioProduct_ApplicationUsers_ApprovedByUserId",
                table: "ChargePortfolioProduct");

            migrationBuilder.DropForeignKey(
                name: "FK_ChargePortfolioProduct_ApplicationUsers_ChangedByUserId",
                table: "ChargePortfolioProduct");

            migrationBuilder.DropForeignKey(
                name: "FK_ChargePortfolioProduct_ApplicationUsers_CreatedByUserId",
                table: "ChargePortfolioProduct");

            migrationBuilder.DropForeignKey(
                name: "FK_ChargeTransactionType_ApplicationUsers_ApprovedByUserId",
                table: "ChargeTransactionType");

            migrationBuilder.DropForeignKey(
                name: "FK_ChargeTransactionType_ApplicationUsers_ChangedByUserId",
                table: "ChargeTransactionType");

            migrationBuilder.DropForeignKey(
                name: "FK_ChargeTransactionType_ApplicationUsers_CreatedByUserId",
                table: "ChargeTransactionType");

            migrationBuilder.DropIndex(
                name: "IX_ChargeTransactionType_ApprovedByUserId",
                table: "ChargeTransactionType");

            migrationBuilder.DropIndex(
                name: "IX_ChargeTransactionType_ChangedByUserId",
                table: "ChargeTransactionType");

            migrationBuilder.DropIndex(
                name: "IX_ChargeTransactionType_CreatedByUserId",
                table: "ChargeTransactionType");

            migrationBuilder.DropIndex(
                name: "IX_ChargePortfolioProduct_ApprovedByUserId",
                table: "ChargePortfolioProduct");

            migrationBuilder.DropIndex(
                name: "IX_ChargePortfolioProduct_ChangedByUserId",
                table: "ChargePortfolioProduct");

            migrationBuilder.DropIndex(
                name: "IX_ChargePortfolioProduct_CreatedByUserId",
                table: "ChargePortfolioProduct");

            migrationBuilder.DropIndex(
                name: "IX_ChargeGroup_ApprovedByUserId",
                table: "ChargeGroup");

            migrationBuilder.DropIndex(
                name: "IX_ChargeGroup_ChangedByUserId",
                table: "ChargeGroup");

            migrationBuilder.DropIndex(
                name: "IX_ChargeGroup_CreatedByUserId",
                table: "ChargeGroup");

            migrationBuilder.DropIndex(
                name: "IX_ChargeClientType_ApprovedByUserId",
                table: "ChargeClientType");

            migrationBuilder.DropIndex(
                name: "IX_ChargeClientType_ChangedByUserId",
                table: "ChargeClientType");

            migrationBuilder.DropIndex(
                name: "IX_ChargeClientType_CreatedByUserId",
                table: "ChargeClientType");

            migrationBuilder.DropColumn(
                name: "ApprovedBy",
                table: "ChargeTransactionType");

            migrationBuilder.DropColumn(
                name: "ApprovedByUserId",
                table: "ChargeTransactionType");

            migrationBuilder.DropColumn(
                name: "ApprovedDate",
                table: "ChargeTransactionType");

            migrationBuilder.DropColumn(
                name: "ChangedBy",
                table: "ChargeTransactionType");

            migrationBuilder.DropColumn(
                name: "ChangedByUserId",
                table: "ChargeTransactionType");

            migrationBuilder.DropColumn(
                name: "ChangedDate",
                table: "ChargeTransactionType");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "ChargeTransactionType");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "ChargeTransactionType");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "ChargeTransactionType");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "ChargeTransactionType");

            migrationBuilder.DropColumn(
                name: "IsApproved",
                table: "ChargeTransactionType");

            migrationBuilder.DropColumn(
                name: "ApprovedBy",
                table: "ChargePortfolioProduct");

            migrationBuilder.DropColumn(
                name: "ApprovedByUserId",
                table: "ChargePortfolioProduct");

            migrationBuilder.DropColumn(
                name: "ApprovedDate",
                table: "ChargePortfolioProduct");

            migrationBuilder.DropColumn(
                name: "ChangedBy",
                table: "ChargePortfolioProduct");

            migrationBuilder.DropColumn(
                name: "ChangedByUserId",
                table: "ChargePortfolioProduct");

            migrationBuilder.DropColumn(
                name: "ChangedDate",
                table: "ChargePortfolioProduct");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "ChargePortfolioProduct");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "ChargePortfolioProduct");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "ChargePortfolioProduct");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "ChargePortfolioProduct");

            migrationBuilder.DropColumn(
                name: "IsApproved",
                table: "ChargePortfolioProduct");

            migrationBuilder.DropColumn(
                name: "ApprovedBy",
                table: "ChargeGroup");

            migrationBuilder.DropColumn(
                name: "ApprovedByUserId",
                table: "ChargeGroup");

            migrationBuilder.DropColumn(
                name: "ApprovedDate",
                table: "ChargeGroup");

            migrationBuilder.DropColumn(
                name: "ChangedBy",
                table: "ChargeGroup");

            migrationBuilder.DropColumn(
                name: "ChangedByUserId",
                table: "ChargeGroup");

            migrationBuilder.DropColumn(
                name: "ChangedDate",
                table: "ChargeGroup");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "ChargeGroup");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "ChargeGroup");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "ChargeGroup");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "ChargeGroup");

            migrationBuilder.DropColumn(
                name: "IsApproved",
                table: "ChargeGroup");

            migrationBuilder.DropColumn(
                name: "ApprovedBy",
                table: "ChargeClientType");

            migrationBuilder.DropColumn(
                name: "ApprovedByUserId",
                table: "ChargeClientType");

            migrationBuilder.DropColumn(
                name: "ApprovedDate",
                table: "ChargeClientType");

            migrationBuilder.DropColumn(
                name: "ChangedBy",
                table: "ChargeClientType");

            migrationBuilder.DropColumn(
                name: "ChangedByUserId",
                table: "ChargeClientType");

            migrationBuilder.DropColumn(
                name: "ChangedDate",
                table: "ChargeClientType");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "ChargeClientType");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "ChargeClientType");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "ChargeClientType");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "ChargeClientType");

            migrationBuilder.DropColumn(
                name: "IsApproved",
                table: "ChargeClientType");
        }
    }
}
