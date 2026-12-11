using Microsoft.EntityFrameworkCore.Migrations;

namespace PMS.Data.Migrations
{
    public partial class renamedCol_MenuCodetbl_ApprovalModuleSetting : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ModuleId",
                table: "ApprovalModuleSetting");

            migrationBuilder.AddColumn<string>(
                name: "ModuleCode",
                table: "ApprovalModuleSetting",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ModuleCode",
                table: "ApprovalModuleSetting");

            migrationBuilder.AddColumn<int>(
                name: "ModuleId",
                table: "ApprovalModuleSetting",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
