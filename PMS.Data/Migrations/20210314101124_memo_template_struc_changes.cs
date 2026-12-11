using Microsoft.EntityFrameworkCore.Migrations;

namespace PMS.Data.Migrations
{
    public partial class memo_template_struc_changes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_MemoTemplate",
                table: "MemoTemplate");

            migrationBuilder.RenameTable(
                name: "MemoTemplate",
                newName: "Template");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Template",
                table: "Template",
                column: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Template",
                table: "Template");

            migrationBuilder.RenameTable(
                name: "Template",
                newName: "MemoTemplate");

            migrationBuilder.AddPrimaryKey(
                name: "PK_MemoTemplate",
                table: "MemoTemplate",
                column: "Id");
        }
    }
}
