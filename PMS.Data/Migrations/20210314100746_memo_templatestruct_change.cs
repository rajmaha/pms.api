using Microsoft.EntityFrameworkCore.Migrations;

namespace PMS.Data.Migrations
{
    public partial class memo_templatestruct_change : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BodyOne",
                table: "MemoTemplate");

            migrationBuilder.DropColumn(
                name: "BodyTwo",
                table: "MemoTemplate");

            migrationBuilder.RenameColumn(
                name: "Introduction",
                table: "MemoTemplate",
                newName: "TemplateName");

            migrationBuilder.RenameColumn(
                name: "Footer",
                table: "MemoTemplate",
                newName: "TemplateContent");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TemplateName",
                table: "MemoTemplate",
                newName: "Introduction");

            migrationBuilder.RenameColumn(
                name: "TemplateContent",
                table: "MemoTemplate",
                newName: "Footer");

            migrationBuilder.AddColumn<string>(
                name: "BodyOne",
                table: "MemoTemplate",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BodyTwo",
                table: "MemoTemplate",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
