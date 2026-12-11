using Microsoft.EntityFrameworkCore.Migrations;

namespace PMS.Data.Migrations
{
    public partial class voucher_new : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AccountHead_AccountType_AccountTypeId",
                table: "AccountHead");

            migrationBuilder.DropForeignKey(
                name: "FK_PortfolioProduct_AccountType_AccountTypeId",
                table: "PortfolioProduct");

            migrationBuilder.DropForeignKey(
                name: "FK_VoucherDetails_AccountHead_AccountHeadId",
                table: "VoucherDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_VoucherDetails_Client_ClientId",
                table: "VoucherDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_VoucherDetails_FloorsheetImport_FloorSheetImportId",
                table: "VoucherDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_VoucherDetails_Voucher_VoucherId",
                table: "VoucherDetails");

            migrationBuilder.AddColumn<int>(
                name: "ResponseVoucherId",
                table: "Voucher",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddForeignKey(
                name: "FK_AccountHead_AccountType_AccountTypeId",
                table: "AccountHead",
                column: "AccountTypeId",
                principalTable: "AccountType",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PortfolioProduct_AccountType_AccountTypeId",
                table: "PortfolioProduct",
                column: "AccountTypeId",
                principalTable: "AccountType",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_VoucherDetails_AccountHead_AccountHeadId",
                table: "VoucherDetails",
                column: "AccountHeadId",
                principalTable: "AccountHead",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_VoucherDetails_Client_ClientId",
                table: "VoucherDetails",
                column: "ClientId",
                principalTable: "Client",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_VoucherDetails_FloorsheetImport_FloorSheetImportId",
                table: "VoucherDetails",
                column: "FloorSheetImportId",
                principalTable: "FloorsheetImport",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_VoucherDetails_Voucher_VoucherId",
                table: "VoucherDetails",
                column: "VoucherId",
                principalTable: "Voucher",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AccountHead_AccountType_AccountTypeId",
                table: "AccountHead");

            migrationBuilder.DropForeignKey(
                name: "FK_PortfolioProduct_AccountType_AccountTypeId",
                table: "PortfolioProduct");

            migrationBuilder.DropForeignKey(
                name: "FK_VoucherDetails_AccountHead_AccountHeadId",
                table: "VoucherDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_VoucherDetails_Client_ClientId",
                table: "VoucherDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_VoucherDetails_FloorsheetImport_FloorSheetImportId",
                table: "VoucherDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_VoucherDetails_Voucher_VoucherId",
                table: "VoucherDetails");

            migrationBuilder.DropColumn(
                name: "ResponseVoucherId",
                table: "Voucher");

            migrationBuilder.AddForeignKey(
                name: "FK_AccountHead_AccountType_AccountTypeId",
                table: "AccountHead",
                column: "AccountTypeId",
                principalTable: "AccountType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PortfolioProduct_AccountType_AccountTypeId",
                table: "PortfolioProduct",
                column: "AccountTypeId",
                principalTable: "AccountType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_VoucherDetails_AccountHead_AccountHeadId",
                table: "VoucherDetails",
                column: "AccountHeadId",
                principalTable: "AccountHead",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_VoucherDetails_Client_ClientId",
                table: "VoucherDetails",
                column: "ClientId",
                principalTable: "Client",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_VoucherDetails_FloorsheetImport_FloorSheetImportId",
                table: "VoucherDetails",
                column: "FloorSheetImportId",
                principalTable: "FloorsheetImport",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_VoucherDetails_Voucher_VoucherId",
                table: "VoucherDetails",
                column: "VoucherId",
                principalTable: "Voucher",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
