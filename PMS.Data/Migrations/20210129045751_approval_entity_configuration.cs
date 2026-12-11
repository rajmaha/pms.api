using Microsoft.EntityFrameworkCore.Migrations;

namespace PMS.Data.Migrations
{
    public partial class approval_entity_configuration : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ApprovalRoleSettingId",
                table: "ApprovalModuleSetting",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalModuleSetting_ApprovalRoleSettingId",
                table: "ApprovalModuleSetting",
                column: "ApprovalRoleSettingId");

            migrationBuilder.AddForeignKey(
                name: "FK_ApprovalModuleSetting_ApprovalRoleSettings_ApprovalRoleSettingId",
                table: "ApprovalModuleSetting",
                column: "ApprovalRoleSettingId",
                principalTable: "ApprovalRoleSettings",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ApprovalModuleSetting_ApprovalRoleSettings_ApprovalRoleSettingId",
                table: "ApprovalModuleSetting");

            migrationBuilder.DropIndex(
                name: "IX_ApprovalModuleSetting_ApprovalRoleSettingId",
                table: "ApprovalModuleSetting");

            migrationBuilder.DropColumn(
                name: "ApprovalRoleSettingId",
                table: "ApprovalModuleSetting");
        }
    }
}
