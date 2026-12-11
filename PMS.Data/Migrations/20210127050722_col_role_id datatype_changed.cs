using Microsoft.EntityFrameworkCore.Migrations;

namespace PMS.Data.Migrations
{
    public partial class col_role_iddatatype_changed : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "RoleId",
                table: "ApprovalRoleSettings",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalRoleSettings_RoleId",
                table: "ApprovalRoleSettings",
                column: "RoleId",
                unique: true,
                filter: "[RoleId] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_ApprovalRoleSettings_AspNetRoles_RoleId",
                table: "ApprovalRoleSettings",
                column: "RoleId",
                principalTable: "AspNetRoles",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ApprovalRoleSettings_AspNetRoles_RoleId",
                table: "ApprovalRoleSettings");

            migrationBuilder.DropIndex(
                name: "IX_ApprovalRoleSettings_RoleId",
                table: "ApprovalRoleSettings");

            migrationBuilder.AlterColumn<int>(
                name: "RoleId",
                table: "ApprovalRoleSettings",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);
        }
    }
}
