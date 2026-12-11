using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace PMS.Data.Migrations
{
    public partial class addedCol_BrokerIdBillDatetbl_Bill : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "BillDate",
                table: "Bill",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "BrokerId",
                table: "Bill",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Bill_BrokerId",
                table: "Bill",
                column: "BrokerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Bill_Broker_BrokerId",
                table: "Bill",
                column: "BrokerId",
                principalTable: "Broker",
                principalColumn: "BrokerId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bill_Broker_BrokerId",
                table: "Bill");

            migrationBuilder.DropIndex(
                name: "IX_Bill_BrokerId",
                table: "Bill");

            migrationBuilder.DropColumn(
                name: "BillDate",
                table: "Bill");

            migrationBuilder.DropColumn(
                name: "BrokerId",
                table: "Bill");
        }
    }
}
