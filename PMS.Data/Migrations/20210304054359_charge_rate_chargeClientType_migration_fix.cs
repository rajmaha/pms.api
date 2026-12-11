using Microsoft.EntityFrameworkCore.Migrations;

namespace PMS.Data.Migrations
{
    public partial class charge_rate_chargeClientType_migration_fix : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ChargeRate_ChargeClientType_ChargeClientTypeId",
                table: "ChargeRate");

            migrationBuilder.DropIndex(
                name: "IX_ChargeRate_ChargeClientTypeId",
                table: "ChargeRate");

            migrationBuilder.DropColumn(
                name: "ChargeClientTypeId",
                table: "ChargeRate");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ChargeClientTypeId",
                table: "ChargeRate",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ChargeRate_ChargeClientTypeId",
                table: "ChargeRate",
                column: "ChargeClientTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_ChargeRate_ChargeClientType_ChargeClientTypeId",
                table: "ChargeRate",
                column: "ChargeClientTypeId",
                principalTable: "ChargeClientType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
