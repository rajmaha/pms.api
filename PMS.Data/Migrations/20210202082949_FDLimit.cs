using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace PMS.Data.Migrations
{
    public partial class FDLimit : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "FDLimit",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    BfiId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FDLimit", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FDLimit_Bfi_BfiId",
                        column: x => x.BfiId,
                        principalTable: "Bfi",
                        principalColumn: "id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_FDLimit_BfiId",
                table: "FDLimit",
                column: "BfiId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FDLimit");
        }
    }
}
