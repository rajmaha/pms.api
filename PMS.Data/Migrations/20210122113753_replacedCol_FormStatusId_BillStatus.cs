using Microsoft.EntityFrameworkCore.Migrations;

namespace PMS.Data.Migrations
{
    public partial class replacedCol_FormStatusId_BillStatus : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bill_FormStatus_StatusId",
                table: "Bill");

            migrationBuilder.DropIndex(
                name: "IX_Bill_StatusId",
                table: "Bill");

            migrationBuilder.RenameColumn(
                name: "StatusId",
                table: "Bill",
                newName: "BillStatus");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "BillStatus",
                table: "Bill",
                newName: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Bill_StatusId",
                table: "Bill",
                column: "StatusId");

            migrationBuilder.AddForeignKey(
                name: "FK_Bill_FormStatus_StatusId",
                table: "Bill",
                column: "StatusId",
                principalTable: "FormStatus",
                principalColumn: "Id");
        }
    }
}
