using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace PMS.Data.Migrations
{
    public partial class added_IsActive_changed_new_track_fieldn_dependencies : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Announcement_ApplicationUsers_ApprovedByUserId",
                table: "Announcement");

            migrationBuilder.DropForeignKey(
                name: "FK_Announcement_ApplicationUsers_ChangedByUserId",
                table: "Announcement");

            migrationBuilder.DropForeignKey(
                name: "FK_Announcement_ApplicationUsers_CreatedByUserId",
                table: "Announcement");

            migrationBuilder.DropForeignKey(
                name: "FK_Bill_ApplicationUsers_ApprovedByUserId",
                table: "Bill");

            migrationBuilder.DropForeignKey(
                name: "FK_Bill_ApplicationUsers_ChangedByUserId",
                table: "Bill");

            migrationBuilder.DropForeignKey(
                name: "FK_Bill_ApplicationUsers_CreatedByUserId",
                table: "Bill");

            migrationBuilder.DropForeignKey(
                name: "FK_BillPayment_ApplicationUsers_ApprovedByUserId",
                table: "BillPayment");

            migrationBuilder.DropForeignKey(
                name: "FK_BillPayment_ApplicationUsers_ChangedByUserId",
                table: "BillPayment");

            migrationBuilder.DropForeignKey(
                name: "FK_BillPayment_ApplicationUsers_CreatedByUserId",
                table: "BillPayment");

            migrationBuilder.DropForeignKey(
                name: "FK_BrokerClientCode_Broker_BrokerId",
                table: "BrokerClientCode");

            migrationBuilder.DropForeignKey(
                name: "FK_BrokerClientCode_Customer_CustomerId",
                table: "BrokerClientCode");

            migrationBuilder.DropForeignKey(
                name: "FK_BrokerClientCode_Institution_InstitutionId",
                table: "BrokerClientCode");

            migrationBuilder.DropIndex(
                name: "IX_BillPayment_ApprovedByUserId",
                table: "BillPayment");

            migrationBuilder.DropIndex(
                name: "IX_BillPayment_ChangedByUserId",
                table: "BillPayment");

            migrationBuilder.DropIndex(
                name: "IX_BillPayment_CreatedByUserId",
                table: "BillPayment");

            migrationBuilder.DropIndex(
                name: "IX_Bill_ApprovedByUserId",
                table: "Bill");

            migrationBuilder.DropIndex(
                name: "IX_Bill_ChangedByUserId",
                table: "Bill");

            migrationBuilder.DropIndex(
                name: "IX_Bill_CreatedByUserId",
                table: "Bill");

            migrationBuilder.DropIndex(
                name: "IX_Announcement_ApprovedByUserId",
                table: "Announcement");

            migrationBuilder.DropIndex(
                name: "IX_Announcement_ChangedByUserId",
                table: "Announcement");

            migrationBuilder.DropIndex(
                name: "IX_Announcement_CreatedByUserId",
                table: "Announcement");

            migrationBuilder.DropColumn(
                name: "ApprovedByUser",
                table: "VoucherDetails");

            migrationBuilder.DropColumn(
                name: "ChangedByUser",
                table: "VoucherDetails");

            migrationBuilder.DropColumn(
                name: "CreatedByUser",
                table: "VoucherDetails");

            migrationBuilder.DropColumn(
                name: "ApprovedByUser",
                table: "Voucher");

            migrationBuilder.DropColumn(
                name: "ChangedByUser",
                table: "Voucher");

            migrationBuilder.DropColumn(
                name: "CreatedByUser",
                table: "Voucher");

            migrationBuilder.DropColumn(
                name: "ApprovedByUser",
                table: "PortfolioProduct");

            migrationBuilder.DropColumn(
                name: "ChangedByUser",
                table: "PortfolioProduct");

            migrationBuilder.DropColumn(
                name: "CreatedByUser",
                table: "PortfolioProduct");

            migrationBuilder.DropColumn(
                name: "ApprovedByUser",
                table: "Company");

            migrationBuilder.DropColumn(
                name: "ChangedByUser",
                table: "Company");

            migrationBuilder.DropColumn(
                name: "CreatedByUser",
                table: "Company");

            migrationBuilder.DropColumn(
                name: "ApprovedByUser",
                table: "ChargeRate");

            migrationBuilder.DropColumn(
                name: "ChangedByUser",
                table: "ChargeRate");

            migrationBuilder.DropColumn(
                name: "CreatedByUser",
                table: "ChargeRate");

            migrationBuilder.DropColumn(
                name: "ApprovedByUser",
                table: "Charge");

            migrationBuilder.DropColumn(
                name: "ChangedByUser",
                table: "Charge");

            migrationBuilder.DropColumn(
                name: "CreatedByUser",
                table: "Charge");

            migrationBuilder.DropColumn(
                name: "ApprovedByUser",
                table: "BrokerClientCode");

            migrationBuilder.DropColumn(
                name: "ChangedByUser",
                table: "BrokerClientCode");

            migrationBuilder.DropColumn(
                name: "CreatedByUser",
                table: "BrokerClientCode");

            migrationBuilder.DropColumn(
                name: "ApprovedByUserId",
                table: "BillPayment");

            migrationBuilder.DropColumn(
                name: "ChangedByUserId",
                table: "BillPayment");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "BillPayment");

            migrationBuilder.DropColumn(
                name: "ApprovedByUserId",
                table: "Bill");

            migrationBuilder.DropColumn(
                name: "ChangedByUserId",
                table: "Bill");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "Bill");

            migrationBuilder.DropColumn(
                name: "ApprovedByUserId",
                table: "Announcement");

            migrationBuilder.DropColumn(
                name: "ChangedByUserId",
                table: "Announcement");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "Announcement");

            migrationBuilder.DropColumn(
                name: "ApprovedByUser",
                table: "AccountType");

            migrationBuilder.DropColumn(
                name: "ChangedByUser",
                table: "AccountType");

            migrationBuilder.DropColumn(
                name: "CreatedByUser",
                table: "AccountType");

            migrationBuilder.DropColumn(
                name: "ApprovedByUser",
                table: "AccountHead");

            migrationBuilder.DropColumn(
                name: "ChangedByUser",
                table: "AccountHead");

            migrationBuilder.DropColumn(
                name: "CreatedByUser",
                table: "AccountHead");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedDate",
                table: "VoucherDetails",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<DateTime>(
                name: "ChangedDate",
                table: "VoucherDetails",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<DateTime>(
                name: "ApprovedDate",
                table: "VoucherDetails",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedDate",
                table: "Voucher",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<DateTime>(
                name: "ChangedDate",
                table: "Voucher",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<DateTime>(
                name: "ApprovedDate",
                table: "Voucher",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddColumn<int>(
                name: "ApprovedBy",
                table: "PortfolioTransactions",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ApprovedDate",
                table: "PortfolioTransactions",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ChangedBy",
                table: "PortfolioTransactions",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ChangedDate",
                table: "PortfolioTransactions",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "PortfolioTransactions",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "PortfolioTransactions",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsApproved",
                table: "PortfolioTransactions",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedDate",
                table: "PortfolioProduct",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<DateTime>(
                name: "ChangedDate",
                table: "PortfolioProduct",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<DateTime>(
                name: "ApprovedDate",
                table: "PortfolioProduct",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "MeroShareDetail",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "IpoRightShare",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "ApprovedBy",
                table: "FloorsheetImportDetail",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ApprovedDate",
                table: "FloorsheetImportDetail",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ChangedBy",
                table: "FloorsheetImportDetail",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ChangedDate",
                table: "FloorsheetImportDetail",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "FloorsheetImportDetail",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "FloorsheetImportDetail",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsApproved",
                table: "FloorsheetImportDetail",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedDate",
                table: "Company",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<DateTime>(
                name: "ChangedDate",
                table: "Company",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<DateTime>(
                name: "ApprovedDate",
                table: "Company",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedDate",
                table: "ChargeRate",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<DateTime>(
                name: "ChangedDate",
                table: "ChargeRate",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<DateTime>(
                name: "ApprovedDate",
                table: "ChargeRate",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedDate",
                table: "Charge",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<DateTime>(
                name: "ChangedDate",
                table: "Charge",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<DateTime>(
                name: "ApprovedDate",
                table: "Charge",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedDate",
                table: "BrokerClientCode",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<DateTime>(
                name: "ChangedDate",
                table: "BrokerClientCode",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<DateTime>(
                name: "ApprovedDate",
                table: "BrokerClientCode",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedDate",
                table: "Broker",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<int>(
                name: "CreatedBy",
                table: "Broker",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ApprovedBy",
                table: "Broker",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ApprovedDate",
                table: "Broker",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ChangedBy",
                table: "Broker",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ChangedDate",
                table: "Broker",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsApproved",
                table: "Broker",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedDate",
                table: "AccountType",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<DateTime>(
                name: "ChangedDate",
                table: "AccountType",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<DateTime>(
                name: "ApprovedDate",
                table: "AccountType",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedDate",
                table: "AccountHead",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<DateTime>(
                name: "ChangedDate",
                table: "AccountHead",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<DateTime>(
                name: "ApprovedDate",
                table: "AccountHead",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.CreateIndex(
                name: "IX_VoucherDetails_ApprovedBy",
                table: "VoucherDetails",
                column: "ApprovedBy");

            migrationBuilder.CreateIndex(
                name: "IX_VoucherDetails_ChangedBy",
                table: "VoucherDetails",
                column: "ChangedBy");

            migrationBuilder.CreateIndex(
                name: "IX_VoucherDetails_CreatedBy",
                table: "VoucherDetails",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Voucher_ApprovedBy",
                table: "Voucher",
                column: "ApprovedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Voucher_ChangedBy",
                table: "Voucher",
                column: "ChangedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Voucher_CreatedBy",
                table: "Voucher",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_PortfolioTransactions_ApprovedBy",
                table: "PortfolioTransactions",
                column: "ApprovedBy");

            migrationBuilder.CreateIndex(
                name: "IX_PortfolioTransactions_ChangedBy",
                table: "PortfolioTransactions",
                column: "ChangedBy");

            migrationBuilder.CreateIndex(
                name: "IX_PortfolioTransactions_CreatedBy",
                table: "PortfolioTransactions",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_PortfolioProduct_ApprovedBy",
                table: "PortfolioProduct",
                column: "ApprovedBy");

            migrationBuilder.CreateIndex(
                name: "IX_PortfolioProduct_ChangedBy",
                table: "PortfolioProduct",
                column: "ChangedBy");

            migrationBuilder.CreateIndex(
                name: "IX_PortfolioProduct_CreatedBy",
                table: "PortfolioProduct",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_FloorsheetImportDetail_ApprovedBy",
                table: "FloorsheetImportDetail",
                column: "ApprovedBy");

            migrationBuilder.CreateIndex(
                name: "IX_FloorsheetImportDetail_ChangedBy",
                table: "FloorsheetImportDetail",
                column: "ChangedBy");

            migrationBuilder.CreateIndex(
                name: "IX_FloorsheetImportDetail_CreatedBy",
                table: "FloorsheetImportDetail",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Company_ApprovedBy",
                table: "Company",
                column: "ApprovedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Company_ChangedBy",
                table: "Company",
                column: "ChangedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Company_CreatedBy",
                table: "Company",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_ChargeRate_ApprovedBy",
                table: "ChargeRate",
                column: "ApprovedBy");

            migrationBuilder.CreateIndex(
                name: "IX_ChargeRate_ChangedBy",
                table: "ChargeRate",
                column: "ChangedBy");

            migrationBuilder.CreateIndex(
                name: "IX_ChargeRate_CreatedBy",
                table: "ChargeRate",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Charge_ApprovedBy",
                table: "Charge",
                column: "ApprovedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Charge_ChangedBy",
                table: "Charge",
                column: "ChangedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Charge_CreatedBy",
                table: "Charge",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_BrokerClientCode_ApprovedBy",
                table: "BrokerClientCode",
                column: "ApprovedBy");

            migrationBuilder.CreateIndex(
                name: "IX_BrokerClientCode_ChangedBy",
                table: "BrokerClientCode",
                column: "ChangedBy");

            migrationBuilder.CreateIndex(
                name: "IX_BrokerClientCode_CreatedBy",
                table: "BrokerClientCode",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Broker_ApprovedBy",
                table: "Broker",
                column: "ApprovedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Broker_ChangedBy",
                table: "Broker",
                column: "ChangedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Broker_CreatedBy",
                table: "Broker",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_BillPayment_ApprovedBy",
                table: "BillPayment",
                column: "ApprovedBy");

            migrationBuilder.CreateIndex(
                name: "IX_BillPayment_ChangedBy",
                table: "BillPayment",
                column: "ChangedBy");

            migrationBuilder.CreateIndex(
                name: "IX_BillPayment_CreatedBy",
                table: "BillPayment",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Bill_ApprovedBy",
                table: "Bill",
                column: "ApprovedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Bill_ChangedBy",
                table: "Bill",
                column: "ChangedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Bill_CreatedBy",
                table: "Bill",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Announcement_ApprovedBy",
                table: "Announcement",
                column: "ApprovedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Announcement_ChangedBy",
                table: "Announcement",
                column: "ChangedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Announcement_CreatedBy",
                table: "Announcement",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_AccountType_ApprovedBy",
                table: "AccountType",
                column: "ApprovedBy");

            migrationBuilder.CreateIndex(
                name: "IX_AccountType_ChangedBy",
                table: "AccountType",
                column: "ChangedBy");

            migrationBuilder.CreateIndex(
                name: "IX_AccountType_CreatedBy",
                table: "AccountType",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_AccountHead_ApprovedBy",
                table: "AccountHead",
                column: "ApprovedBy");

            migrationBuilder.CreateIndex(
                name: "IX_AccountHead_ChangedBy",
                table: "AccountHead",
                column: "ChangedBy");

            migrationBuilder.CreateIndex(
                name: "IX_AccountHead_CreatedBy",
                table: "AccountHead",
                column: "CreatedBy");

            migrationBuilder.AddForeignKey(
                name: "FK_AccountHead_ApplicationUsers_ApprovedBy",
                table: "AccountHead",
                column: "ApprovedBy",
                principalTable: "ApplicationUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AccountHead_ApplicationUsers_ChangedBy",
                table: "AccountHead",
                column: "ChangedBy",
                principalTable: "ApplicationUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AccountHead_ApplicationUsers_CreatedBy",
                table: "AccountHead",
                column: "CreatedBy",
                principalTable: "ApplicationUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AccountType_ApplicationUsers_ApprovedBy",
                table: "AccountType",
                column: "ApprovedBy",
                principalTable: "ApplicationUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AccountType_ApplicationUsers_ChangedBy",
                table: "AccountType",
                column: "ChangedBy",
                principalTable: "ApplicationUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AccountType_ApplicationUsers_CreatedBy",
                table: "AccountType",
                column: "CreatedBy",
                principalTable: "ApplicationUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Announcement_ApplicationUsers_ApprovedBy",
                table: "Announcement",
                column: "ApprovedBy",
                principalTable: "ApplicationUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Announcement_ApplicationUsers_ChangedBy",
                table: "Announcement",
                column: "ChangedBy",
                principalTable: "ApplicationUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Announcement_ApplicationUsers_CreatedBy",
                table: "Announcement",
                column: "CreatedBy",
                principalTable: "ApplicationUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Bill_ApplicationUsers_ApprovedBy",
                table: "Bill",
                column: "ApprovedBy",
                principalTable: "ApplicationUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Bill_ApplicationUsers_ChangedBy",
                table: "Bill",
                column: "ChangedBy",
                principalTable: "ApplicationUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Bill_ApplicationUsers_CreatedBy",
                table: "Bill",
                column: "CreatedBy",
                principalTable: "ApplicationUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_BillPayment_ApplicationUsers_ApprovedBy",
                table: "BillPayment",
                column: "ApprovedBy",
                principalTable: "ApplicationUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_BillPayment_ApplicationUsers_ChangedBy",
                table: "BillPayment",
                column: "ChangedBy",
                principalTable: "ApplicationUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_BillPayment_ApplicationUsers_CreatedBy",
                table: "BillPayment",
                column: "CreatedBy",
                principalTable: "ApplicationUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Broker_ApplicationUsers_ApprovedBy",
                table: "Broker",
                column: "ApprovedBy",
                principalTable: "ApplicationUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Broker_ApplicationUsers_ChangedBy",
                table: "Broker",
                column: "ChangedBy",
                principalTable: "ApplicationUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Broker_ApplicationUsers_CreatedBy",
                table: "Broker",
                column: "CreatedBy",
                principalTable: "ApplicationUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_BrokerClientCode_ApplicationUsers_ApprovedBy",
                table: "BrokerClientCode",
                column: "ApprovedBy",
                principalTable: "ApplicationUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_BrokerClientCode_ApplicationUsers_ChangedBy",
                table: "BrokerClientCode",
                column: "ChangedBy",
                principalTable: "ApplicationUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_BrokerClientCode_ApplicationUsers_CreatedBy",
                table: "BrokerClientCode",
                column: "CreatedBy",
                principalTable: "ApplicationUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_BrokerClientCode_Broker_BrokerId",
                table: "BrokerClientCode",
                column: "BrokerId",
                principalTable: "Broker",
                principalColumn: "BrokerId");

            migrationBuilder.AddForeignKey(
                name: "FK_BrokerClientCode_Customer_CustomerId",
                table: "BrokerClientCode",
                column: "CustomerId",
                principalTable: "Customer",
                principalColumn: "CustomerId");

            migrationBuilder.AddForeignKey(
                name: "FK_BrokerClientCode_Institution_InstitutionId",
                table: "BrokerClientCode",
                column: "InstitutionId",
                principalTable: "Institution",
                principalColumn: "InstitutionId");

            migrationBuilder.AddForeignKey(
                name: "FK_Charge_ApplicationUsers_ApprovedBy",
                table: "Charge",
                column: "ApprovedBy",
                principalTable: "ApplicationUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Charge_ApplicationUsers_ChangedBy",
                table: "Charge",
                column: "ChangedBy",
                principalTable: "ApplicationUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Charge_ApplicationUsers_CreatedBy",
                table: "Charge",
                column: "CreatedBy",
                principalTable: "ApplicationUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ChargeRate_ApplicationUsers_ApprovedBy",
                table: "ChargeRate",
                column: "ApprovedBy",
                principalTable: "ApplicationUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ChargeRate_ApplicationUsers_ChangedBy",
                table: "ChargeRate",
                column: "ChangedBy",
                principalTable: "ApplicationUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ChargeRate_ApplicationUsers_CreatedBy",
                table: "ChargeRate",
                column: "CreatedBy",
                principalTable: "ApplicationUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Company_ApplicationUsers_ApprovedBy",
                table: "Company",
                column: "ApprovedBy",
                principalTable: "ApplicationUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Company_ApplicationUsers_ChangedBy",
                table: "Company",
                column: "ChangedBy",
                principalTable: "ApplicationUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Company_ApplicationUsers_CreatedBy",
                table: "Company",
                column: "CreatedBy",
                principalTable: "ApplicationUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_FloorsheetImportDetail_ApplicationUsers_ApprovedBy",
                table: "FloorsheetImportDetail",
                column: "ApprovedBy",
                principalTable: "ApplicationUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_FloorsheetImportDetail_ApplicationUsers_ChangedBy",
                table: "FloorsheetImportDetail",
                column: "ChangedBy",
                principalTable: "ApplicationUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_FloorsheetImportDetail_ApplicationUsers_CreatedBy",
                table: "FloorsheetImportDetail",
                column: "CreatedBy",
                principalTable: "ApplicationUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PortfolioProduct_ApplicationUsers_ApprovedBy",
                table: "PortfolioProduct",
                column: "ApprovedBy",
                principalTable: "ApplicationUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PortfolioProduct_ApplicationUsers_ChangedBy",
                table: "PortfolioProduct",
                column: "ChangedBy",
                principalTable: "ApplicationUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PortfolioProduct_ApplicationUsers_CreatedBy",
                table: "PortfolioProduct",
                column: "CreatedBy",
                principalTable: "ApplicationUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PortfolioTransactions_ApplicationUsers_ApprovedBy",
                table: "PortfolioTransactions",
                column: "ApprovedBy",
                principalTable: "ApplicationUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PortfolioTransactions_ApplicationUsers_ChangedBy",
                table: "PortfolioTransactions",
                column: "ChangedBy",
                principalTable: "ApplicationUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PortfolioTransactions_ApplicationUsers_CreatedBy",
                table: "PortfolioTransactions",
                column: "CreatedBy",
                principalTable: "ApplicationUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Voucher_ApplicationUsers_ApprovedBy",
                table: "Voucher",
                column: "ApprovedBy",
                principalTable: "ApplicationUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Voucher_ApplicationUsers_ChangedBy",
                table: "Voucher",
                column: "ChangedBy",
                principalTable: "ApplicationUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Voucher_ApplicationUsers_CreatedBy",
                table: "Voucher",
                column: "CreatedBy",
                principalTable: "ApplicationUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_VoucherDetails_ApplicationUsers_ApprovedBy",
                table: "VoucherDetails",
                column: "ApprovedBy",
                principalTable: "ApplicationUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_VoucherDetails_ApplicationUsers_ChangedBy",
                table: "VoucherDetails",
                column: "ChangedBy",
                principalTable: "ApplicationUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_VoucherDetails_ApplicationUsers_CreatedBy",
                table: "VoucherDetails",
                column: "CreatedBy",
                principalTable: "ApplicationUsers",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AccountHead_ApplicationUsers_ApprovedBy",
                table: "AccountHead");

            migrationBuilder.DropForeignKey(
                name: "FK_AccountHead_ApplicationUsers_ChangedBy",
                table: "AccountHead");

            migrationBuilder.DropForeignKey(
                name: "FK_AccountHead_ApplicationUsers_CreatedBy",
                table: "AccountHead");

            migrationBuilder.DropForeignKey(
                name: "FK_AccountType_ApplicationUsers_ApprovedBy",
                table: "AccountType");

            migrationBuilder.DropForeignKey(
                name: "FK_AccountType_ApplicationUsers_ChangedBy",
                table: "AccountType");

            migrationBuilder.DropForeignKey(
                name: "FK_AccountType_ApplicationUsers_CreatedBy",
                table: "AccountType");

            migrationBuilder.DropForeignKey(
                name: "FK_Announcement_ApplicationUsers_ApprovedBy",
                table: "Announcement");

            migrationBuilder.DropForeignKey(
                name: "FK_Announcement_ApplicationUsers_ChangedBy",
                table: "Announcement");

            migrationBuilder.DropForeignKey(
                name: "FK_Announcement_ApplicationUsers_CreatedBy",
                table: "Announcement");

            migrationBuilder.DropForeignKey(
                name: "FK_Bill_ApplicationUsers_ApprovedBy",
                table: "Bill");

            migrationBuilder.DropForeignKey(
                name: "FK_Bill_ApplicationUsers_ChangedBy",
                table: "Bill");

            migrationBuilder.DropForeignKey(
                name: "FK_Bill_ApplicationUsers_CreatedBy",
                table: "Bill");

            migrationBuilder.DropForeignKey(
                name: "FK_BillPayment_ApplicationUsers_ApprovedBy",
                table: "BillPayment");

            migrationBuilder.DropForeignKey(
                name: "FK_BillPayment_ApplicationUsers_ChangedBy",
                table: "BillPayment");

            migrationBuilder.DropForeignKey(
                name: "FK_BillPayment_ApplicationUsers_CreatedBy",
                table: "BillPayment");

            migrationBuilder.DropForeignKey(
                name: "FK_Broker_ApplicationUsers_ApprovedBy",
                table: "Broker");

            migrationBuilder.DropForeignKey(
                name: "FK_Broker_ApplicationUsers_ChangedBy",
                table: "Broker");

            migrationBuilder.DropForeignKey(
                name: "FK_Broker_ApplicationUsers_CreatedBy",
                table: "Broker");

            migrationBuilder.DropForeignKey(
                name: "FK_BrokerClientCode_ApplicationUsers_ApprovedBy",
                table: "BrokerClientCode");

            migrationBuilder.DropForeignKey(
                name: "FK_BrokerClientCode_ApplicationUsers_ChangedBy",
                table: "BrokerClientCode");

            migrationBuilder.DropForeignKey(
                name: "FK_BrokerClientCode_ApplicationUsers_CreatedBy",
                table: "BrokerClientCode");

            migrationBuilder.DropForeignKey(
                name: "FK_BrokerClientCode_Broker_BrokerId",
                table: "BrokerClientCode");

            migrationBuilder.DropForeignKey(
                name: "FK_BrokerClientCode_Customer_CustomerId",
                table: "BrokerClientCode");

            migrationBuilder.DropForeignKey(
                name: "FK_BrokerClientCode_Institution_InstitutionId",
                table: "BrokerClientCode");

            migrationBuilder.DropForeignKey(
                name: "FK_Charge_ApplicationUsers_ApprovedBy",
                table: "Charge");

            migrationBuilder.DropForeignKey(
                name: "FK_Charge_ApplicationUsers_ChangedBy",
                table: "Charge");

            migrationBuilder.DropForeignKey(
                name: "FK_Charge_ApplicationUsers_CreatedBy",
                table: "Charge");

            migrationBuilder.DropForeignKey(
                name: "FK_ChargeRate_ApplicationUsers_ApprovedBy",
                table: "ChargeRate");

            migrationBuilder.DropForeignKey(
                name: "FK_ChargeRate_ApplicationUsers_ChangedBy",
                table: "ChargeRate");

            migrationBuilder.DropForeignKey(
                name: "FK_ChargeRate_ApplicationUsers_CreatedBy",
                table: "ChargeRate");

            migrationBuilder.DropForeignKey(
                name: "FK_Company_ApplicationUsers_ApprovedBy",
                table: "Company");

            migrationBuilder.DropForeignKey(
                name: "FK_Company_ApplicationUsers_ChangedBy",
                table: "Company");

            migrationBuilder.DropForeignKey(
                name: "FK_Company_ApplicationUsers_CreatedBy",
                table: "Company");

            migrationBuilder.DropForeignKey(
                name: "FK_FloorsheetImportDetail_ApplicationUsers_ApprovedBy",
                table: "FloorsheetImportDetail");

            migrationBuilder.DropForeignKey(
                name: "FK_FloorsheetImportDetail_ApplicationUsers_ChangedBy",
                table: "FloorsheetImportDetail");

            migrationBuilder.DropForeignKey(
                name: "FK_FloorsheetImportDetail_ApplicationUsers_CreatedBy",
                table: "FloorsheetImportDetail");

            migrationBuilder.DropForeignKey(
                name: "FK_PortfolioProduct_ApplicationUsers_ApprovedBy",
                table: "PortfolioProduct");

            migrationBuilder.DropForeignKey(
                name: "FK_PortfolioProduct_ApplicationUsers_ChangedBy",
                table: "PortfolioProduct");

            migrationBuilder.DropForeignKey(
                name: "FK_PortfolioProduct_ApplicationUsers_CreatedBy",
                table: "PortfolioProduct");

            migrationBuilder.DropForeignKey(
                name: "FK_PortfolioTransactions_ApplicationUsers_ApprovedBy",
                table: "PortfolioTransactions");

            migrationBuilder.DropForeignKey(
                name: "FK_PortfolioTransactions_ApplicationUsers_ChangedBy",
                table: "PortfolioTransactions");

            migrationBuilder.DropForeignKey(
                name: "FK_PortfolioTransactions_ApplicationUsers_CreatedBy",
                table: "PortfolioTransactions");

            migrationBuilder.DropForeignKey(
                name: "FK_Voucher_ApplicationUsers_ApprovedBy",
                table: "Voucher");

            migrationBuilder.DropForeignKey(
                name: "FK_Voucher_ApplicationUsers_ChangedBy",
                table: "Voucher");

            migrationBuilder.DropForeignKey(
                name: "FK_Voucher_ApplicationUsers_CreatedBy",
                table: "Voucher");

            migrationBuilder.DropForeignKey(
                name: "FK_VoucherDetails_ApplicationUsers_ApprovedBy",
                table: "VoucherDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_VoucherDetails_ApplicationUsers_ChangedBy",
                table: "VoucherDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_VoucherDetails_ApplicationUsers_CreatedBy",
                table: "VoucherDetails");

            migrationBuilder.DropIndex(
                name: "IX_VoucherDetails_ApprovedBy",
                table: "VoucherDetails");

            migrationBuilder.DropIndex(
                name: "IX_VoucherDetails_ChangedBy",
                table: "VoucherDetails");

            migrationBuilder.DropIndex(
                name: "IX_VoucherDetails_CreatedBy",
                table: "VoucherDetails");

            migrationBuilder.DropIndex(
                name: "IX_Voucher_ApprovedBy",
                table: "Voucher");

            migrationBuilder.DropIndex(
                name: "IX_Voucher_ChangedBy",
                table: "Voucher");

            migrationBuilder.DropIndex(
                name: "IX_Voucher_CreatedBy",
                table: "Voucher");

            migrationBuilder.DropIndex(
                name: "IX_PortfolioTransactions_ApprovedBy",
                table: "PortfolioTransactions");

            migrationBuilder.DropIndex(
                name: "IX_PortfolioTransactions_ChangedBy",
                table: "PortfolioTransactions");

            migrationBuilder.DropIndex(
                name: "IX_PortfolioTransactions_CreatedBy",
                table: "PortfolioTransactions");

            migrationBuilder.DropIndex(
                name: "IX_PortfolioProduct_ApprovedBy",
                table: "PortfolioProduct");

            migrationBuilder.DropIndex(
                name: "IX_PortfolioProduct_ChangedBy",
                table: "PortfolioProduct");

            migrationBuilder.DropIndex(
                name: "IX_PortfolioProduct_CreatedBy",
                table: "PortfolioProduct");

            migrationBuilder.DropIndex(
                name: "IX_FloorsheetImportDetail_ApprovedBy",
                table: "FloorsheetImportDetail");

            migrationBuilder.DropIndex(
                name: "IX_FloorsheetImportDetail_ChangedBy",
                table: "FloorsheetImportDetail");

            migrationBuilder.DropIndex(
                name: "IX_FloorsheetImportDetail_CreatedBy",
                table: "FloorsheetImportDetail");

            migrationBuilder.DropIndex(
                name: "IX_Company_ApprovedBy",
                table: "Company");

            migrationBuilder.DropIndex(
                name: "IX_Company_ChangedBy",
                table: "Company");

            migrationBuilder.DropIndex(
                name: "IX_Company_CreatedBy",
                table: "Company");

            migrationBuilder.DropIndex(
                name: "IX_ChargeRate_ApprovedBy",
                table: "ChargeRate");

            migrationBuilder.DropIndex(
                name: "IX_ChargeRate_ChangedBy",
                table: "ChargeRate");

            migrationBuilder.DropIndex(
                name: "IX_ChargeRate_CreatedBy",
                table: "ChargeRate");

            migrationBuilder.DropIndex(
                name: "IX_Charge_ApprovedBy",
                table: "Charge");

            migrationBuilder.DropIndex(
                name: "IX_Charge_ChangedBy",
                table: "Charge");

            migrationBuilder.DropIndex(
                name: "IX_Charge_CreatedBy",
                table: "Charge");

            migrationBuilder.DropIndex(
                name: "IX_BrokerClientCode_ApprovedBy",
                table: "BrokerClientCode");

            migrationBuilder.DropIndex(
                name: "IX_BrokerClientCode_ChangedBy",
                table: "BrokerClientCode");

            migrationBuilder.DropIndex(
                name: "IX_BrokerClientCode_CreatedBy",
                table: "BrokerClientCode");

            migrationBuilder.DropIndex(
                name: "IX_Broker_ApprovedBy",
                table: "Broker");

            migrationBuilder.DropIndex(
                name: "IX_Broker_ChangedBy",
                table: "Broker");

            migrationBuilder.DropIndex(
                name: "IX_Broker_CreatedBy",
                table: "Broker");

            migrationBuilder.DropIndex(
                name: "IX_BillPayment_ApprovedBy",
                table: "BillPayment");

            migrationBuilder.DropIndex(
                name: "IX_BillPayment_ChangedBy",
                table: "BillPayment");

            migrationBuilder.DropIndex(
                name: "IX_BillPayment_CreatedBy",
                table: "BillPayment");

            migrationBuilder.DropIndex(
                name: "IX_Bill_ApprovedBy",
                table: "Bill");

            migrationBuilder.DropIndex(
                name: "IX_Bill_ChangedBy",
                table: "Bill");

            migrationBuilder.DropIndex(
                name: "IX_Bill_CreatedBy",
                table: "Bill");

            migrationBuilder.DropIndex(
                name: "IX_Announcement_ApprovedBy",
                table: "Announcement");

            migrationBuilder.DropIndex(
                name: "IX_Announcement_ChangedBy",
                table: "Announcement");

            migrationBuilder.DropIndex(
                name: "IX_Announcement_CreatedBy",
                table: "Announcement");

            migrationBuilder.DropIndex(
                name: "IX_AccountType_ApprovedBy",
                table: "AccountType");

            migrationBuilder.DropIndex(
                name: "IX_AccountType_ChangedBy",
                table: "AccountType");

            migrationBuilder.DropIndex(
                name: "IX_AccountType_CreatedBy",
                table: "AccountType");

            migrationBuilder.DropIndex(
                name: "IX_AccountHead_ApprovedBy",
                table: "AccountHead");

            migrationBuilder.DropIndex(
                name: "IX_AccountHead_ChangedBy",
                table: "AccountHead");

            migrationBuilder.DropIndex(
                name: "IX_AccountHead_CreatedBy",
                table: "AccountHead");

            migrationBuilder.DropColumn(
                name: "ApprovedBy",
                table: "PortfolioTransactions");

            migrationBuilder.DropColumn(
                name: "ApprovedDate",
                table: "PortfolioTransactions");

            migrationBuilder.DropColumn(
                name: "ChangedBy",
                table: "PortfolioTransactions");

            migrationBuilder.DropColumn(
                name: "ChangedDate",
                table: "PortfolioTransactions");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "PortfolioTransactions");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "PortfolioTransactions");

            migrationBuilder.DropColumn(
                name: "IsApproved",
                table: "PortfolioTransactions");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "MeroShareDetail");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "IpoRightShare");

            migrationBuilder.DropColumn(
                name: "ApprovedBy",
                table: "FloorsheetImportDetail");

            migrationBuilder.DropColumn(
                name: "ApprovedDate",
                table: "FloorsheetImportDetail");

            migrationBuilder.DropColumn(
                name: "ChangedBy",
                table: "FloorsheetImportDetail");

            migrationBuilder.DropColumn(
                name: "ChangedDate",
                table: "FloorsheetImportDetail");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "FloorsheetImportDetail");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "FloorsheetImportDetail");

            migrationBuilder.DropColumn(
                name: "IsApproved",
                table: "FloorsheetImportDetail");

            migrationBuilder.DropColumn(
                name: "ApprovedBy",
                table: "Broker");

            migrationBuilder.DropColumn(
                name: "ApprovedDate",
                table: "Broker");

            migrationBuilder.DropColumn(
                name: "ChangedBy",
                table: "Broker");

            migrationBuilder.DropColumn(
                name: "ChangedDate",
                table: "Broker");

            migrationBuilder.DropColumn(
                name: "IsApproved",
                table: "Broker");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedDate",
                table: "VoucherDetails",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "ChangedDate",
                table: "VoucherDetails",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "ApprovedDate",
                table: "VoucherDetails",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ApprovedByUser",
                table: "VoucherDetails",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ChangedByUser",
                table: "VoucherDetails",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedByUser",
                table: "VoucherDetails",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedDate",
                table: "Voucher",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "ChangedDate",
                table: "Voucher",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "ApprovedDate",
                table: "Voucher",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ApprovedByUser",
                table: "Voucher",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ChangedByUser",
                table: "Voucher",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedByUser",
                table: "Voucher",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedDate",
                table: "PortfolioProduct",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "ChangedDate",
                table: "PortfolioProduct",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "ApprovedDate",
                table: "PortfolioProduct",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ApprovedByUser",
                table: "PortfolioProduct",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ChangedByUser",
                table: "PortfolioProduct",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedByUser",
                table: "PortfolioProduct",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedDate",
                table: "Company",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "ChangedDate",
                table: "Company",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "ApprovedDate",
                table: "Company",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ApprovedByUser",
                table: "Company",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ChangedByUser",
                table: "Company",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedByUser",
                table: "Company",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedDate",
                table: "ChargeRate",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "ChangedDate",
                table: "ChargeRate",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "ApprovedDate",
                table: "ChargeRate",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ApprovedByUser",
                table: "ChargeRate",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ChangedByUser",
                table: "ChargeRate",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedByUser",
                table: "ChargeRate",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedDate",
                table: "Charge",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "ChangedDate",
                table: "Charge",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "ApprovedDate",
                table: "Charge",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ApprovedByUser",
                table: "Charge",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ChangedByUser",
                table: "Charge",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedByUser",
                table: "Charge",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedDate",
                table: "BrokerClientCode",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "ChangedDate",
                table: "BrokerClientCode",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "ApprovedDate",
                table: "BrokerClientCode",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ApprovedByUser",
                table: "BrokerClientCode",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ChangedByUser",
                table: "BrokerClientCode",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedByUser",
                table: "BrokerClientCode",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedDate",
                table: "Broker",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedBy",
                table: "Broker",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ApprovedByUserId",
                table: "BillPayment",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ChangedByUserId",
                table: "BillPayment",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CreatedByUserId",
                table: "BillPayment",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ApprovedByUserId",
                table: "Bill",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ChangedByUserId",
                table: "Bill",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CreatedByUserId",
                table: "Bill",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ApprovedByUserId",
                table: "Announcement",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ChangedByUserId",
                table: "Announcement",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CreatedByUserId",
                table: "Announcement",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedDate",
                table: "AccountType",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "ChangedDate",
                table: "AccountType",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "ApprovedDate",
                table: "AccountType",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ApprovedByUser",
                table: "AccountType",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ChangedByUser",
                table: "AccountType",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedByUser",
                table: "AccountType",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedDate",
                table: "AccountHead",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "ChangedDate",
                table: "AccountHead",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "ApprovedDate",
                table: "AccountHead",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ApprovedByUser",
                table: "AccountHead",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ChangedByUser",
                table: "AccountHead",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedByUser",
                table: "AccountHead",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_BillPayment_ApprovedByUserId",
                table: "BillPayment",
                column: "ApprovedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_BillPayment_ChangedByUserId",
                table: "BillPayment",
                column: "ChangedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_BillPayment_CreatedByUserId",
                table: "BillPayment",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Bill_ApprovedByUserId",
                table: "Bill",
                column: "ApprovedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Bill_ChangedByUserId",
                table: "Bill",
                column: "ChangedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Bill_CreatedByUserId",
                table: "Bill",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Announcement_ApprovedByUserId",
                table: "Announcement",
                column: "ApprovedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Announcement_ChangedByUserId",
                table: "Announcement",
                column: "ChangedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Announcement_CreatedByUserId",
                table: "Announcement",
                column: "CreatedByUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Announcement_ApplicationUsers_ApprovedByUserId",
                table: "Announcement",
                column: "ApprovedByUserId",
                principalTable: "ApplicationUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Announcement_ApplicationUsers_ChangedByUserId",
                table: "Announcement",
                column: "ChangedByUserId",
                principalTable: "ApplicationUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Announcement_ApplicationUsers_CreatedByUserId",
                table: "Announcement",
                column: "CreatedByUserId",
                principalTable: "ApplicationUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Bill_ApplicationUsers_ApprovedByUserId",
                table: "Bill",
                column: "ApprovedByUserId",
                principalTable: "ApplicationUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Bill_ApplicationUsers_ChangedByUserId",
                table: "Bill",
                column: "ChangedByUserId",
                principalTable: "ApplicationUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Bill_ApplicationUsers_CreatedByUserId",
                table: "Bill",
                column: "CreatedByUserId",
                principalTable: "ApplicationUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_BillPayment_ApplicationUsers_ApprovedByUserId",
                table: "BillPayment",
                column: "ApprovedByUserId",
                principalTable: "ApplicationUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_BillPayment_ApplicationUsers_ChangedByUserId",
                table: "BillPayment",
                column: "ChangedByUserId",
                principalTable: "ApplicationUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_BillPayment_ApplicationUsers_CreatedByUserId",
                table: "BillPayment",
                column: "CreatedByUserId",
                principalTable: "ApplicationUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_BrokerClientCode_Broker_BrokerId",
                table: "BrokerClientCode",
                column: "BrokerId",
                principalTable: "Broker",
                principalColumn: "BrokerId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_BrokerClientCode_Customer_CustomerId",
                table: "BrokerClientCode",
                column: "CustomerId",
                principalTable: "Customer",
                principalColumn: "CustomerId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_BrokerClientCode_Institution_InstitutionId",
                table: "BrokerClientCode",
                column: "InstitutionId",
                principalTable: "Institution",
                principalColumn: "InstitutionId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
