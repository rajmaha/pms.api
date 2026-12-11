using Microsoft.EntityFrameworkCore.Migrations;

namespace PMS.Data.Migrations
{
    public partial class changes_approval_struct : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ApprovalModuleSetting_ApprovalRoleSettings_ApprovalRoleSettingId",
                table: "ApprovalModuleSetting");

            migrationBuilder.DropTable(
                name: "ApprovalRoleSettings");

            migrationBuilder.DropIndex(
                name: "IX_ApprovalModuleSetting_ApprovalRoleSettingId",
                table: "ApprovalModuleSetting");

            migrationBuilder.DropColumn(
                name: "ApprovalRoleSettingId",
                table: "ApprovalModuleSetting");

            migrationBuilder.RenameColumn(
                name: "ModuleName",
                table: "ApprovalModuleSetting",
                newName: "ModuleId");

            migrationBuilder.AddColumn<string>(
                name: "RoleId",
                table: "ApprovalModuleSetting",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalModuleSetting_RoleId",
                table: "ApprovalModuleSetting",
                column: "RoleId");

            migrationBuilder.AddForeignKey(
                name: "FK_ApprovalModuleSetting_AspNetRoles_RoleId",
                table: "ApprovalModuleSetting",
                column: "RoleId",
                principalTable: "AspNetRoles",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ApprovalModuleSetting_AspNetRoles_RoleId",
                table: "ApprovalModuleSetting");

            migrationBuilder.DropIndex(
                name: "IX_ApprovalModuleSetting_RoleId",
                table: "ApprovalModuleSetting");

            migrationBuilder.DropColumn(
                name: "RoleId",
                table: "ApprovalModuleSetting");

            migrationBuilder.RenameColumn(
                name: "ModuleId",
                table: "ApprovalModuleSetting",
                newName: "ModuleName");

            migrationBuilder.AddColumn<int>(
                name: "ApprovalRoleSettingId",
                table: "ApprovalModuleSetting",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "ApprovalRoleSettings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PriorityLevel = table.Column<int>(type: "int", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApprovalRoleSettings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ApprovalRoleSettings_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalModuleSetting_ApprovalRoleSettingId",
                table: "ApprovalModuleSetting",
                column: "ApprovalRoleSettingId");

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalRoleSettings_RoleId",
                table: "ApprovalRoleSettings",
                column: "RoleId",
                unique: true,
                filter: "[RoleId] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_ApprovalModuleSetting_ApprovalRoleSettings_ApprovalRoleSettingId",
                table: "ApprovalModuleSetting",
                column: "ApprovalRoleSettingId",
                principalTable: "ApprovalRoleSettings",
                principalColumn: "Id");
        }
    }
}
