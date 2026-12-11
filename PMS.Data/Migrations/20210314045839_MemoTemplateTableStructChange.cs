using Microsoft.EntityFrameworkCore.Migrations;

namespace PMS.Data.Migrations
{
    public partial class MemoTemplateTableStructChange : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "MemoContent",
                table: "MemoTemplate",
                newName: "Introduction");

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

            migrationBuilder.AddColumn<string>(
                name: "Footer",
                table: "MemoTemplate",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BodyOne",
                table: "MemoTemplate");

            migrationBuilder.DropColumn(
                name: "BodyTwo",
                table: "MemoTemplate");

            migrationBuilder.DropColumn(
                name: "Footer",
                table: "MemoTemplate");

            migrationBuilder.RenameColumn(
                name: "Introduction",
                table: "MemoTemplate",
                newName: "MemoContent");
        }
    }
}
