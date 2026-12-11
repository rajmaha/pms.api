using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace PMS.Data.Migrations
{
    public partial class RateNew : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ChargeRate_PortfolioProduct_PortfolioProductId",
                table: "ChargeRate");

            migrationBuilder.DropForeignKey(
                name: "FK_ChargeRate_TransactionType_TransactionTypeId",
                table: "ChargeRate");

            migrationBuilder.DropColumn(
                name: "EffectiveDate",
                table: "ChargeRate");

            migrationBuilder.RenameColumn(
                name: "ClientType",
                table: "ChargeRate",
                newName: "ChargeGroupId");

            migrationBuilder.AlterColumn<int>(
                name: "TransactionTypeId",
                table: "ChargeRate",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "PortfolioProductId",
                table: "ChargeRate",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "ChargeClientTypeId",
                table: "ChargeRate",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ChargeGroup",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EffectiveDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChargeGroup", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ChargeClientType",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientType = table.Column<int>(type: "int", nullable: false),
                    ChargeGroupId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChargeClientType", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChargeClientType_ChargeGroup_ChargeGroupId",
                        column: x => x.ChargeGroupId,
                        principalTable: "ChargeGroup",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ChargePortfolioProduct",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PortfolioProductId = table.Column<int>(type: "int", nullable: false),
                    ChargeGroupId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChargePortfolioProduct", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChargePortfolioProduct_ChargeGroup_ChargeGroupId",
                        column: x => x.ChargeGroupId,
                        principalTable: "ChargeGroup",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ChargePortfolioProduct_PortfolioProduct_PortfolioProductId",
                        column: x => x.PortfolioProductId,
                        principalTable: "PortfolioProduct",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ChargeTransactionType",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TransactionTypeId = table.Column<int>(type: "int", nullable: false),
                    ChargeGroupId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChargeTransactionType", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChargeTransactionType_ChargeGroup_ChargeGroupId",
                        column: x => x.ChargeGroupId,
                        principalTable: "ChargeGroup",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ChargeTransactionType_TransactionType_TransactionTypeId",
                        column: x => x.TransactionTypeId,
                        principalTable: "TransactionType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ChargeRate_ChargeClientTypeId",
                table: "ChargeRate",
                column: "ChargeClientTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ChargeRate_ChargeGroupId",
                table: "ChargeRate",
                column: "ChargeGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_ChargeClientType_ChargeGroupId",
                table: "ChargeClientType",
                column: "ChargeGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_ChargePortfolioProduct_ChargeGroupId",
                table: "ChargePortfolioProduct",
                column: "ChargeGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_ChargePortfolioProduct_PortfolioProductId",
                table: "ChargePortfolioProduct",
                column: "PortfolioProductId");

            migrationBuilder.CreateIndex(
                name: "IX_ChargeTransactionType_ChargeGroupId",
                table: "ChargeTransactionType",
                column: "ChargeGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_ChargeTransactionType_TransactionTypeId",
                table: "ChargeTransactionType",
                column: "TransactionTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_ChargeRate_ChargeClientType_ChargeClientTypeId",
                table: "ChargeRate",
                column: "ChargeClientTypeId",
                principalTable: "ChargeClientType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ChargeRate_ChargeGroup_ChargeGroupId",
                table: "ChargeRate",
                column: "ChargeGroupId",
                principalTable: "ChargeGroup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ChargeRate_PortfolioProduct_PortfolioProductId",
                table: "ChargeRate",
                column: "PortfolioProductId",
                principalTable: "PortfolioProduct",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ChargeRate_TransactionType_TransactionTypeId",
                table: "ChargeRate",
                column: "TransactionTypeId",
                principalTable: "TransactionType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ChargeRate_ChargeClientType_ChargeClientTypeId",
                table: "ChargeRate");

            migrationBuilder.DropForeignKey(
                name: "FK_ChargeRate_ChargeGroup_ChargeGroupId",
                table: "ChargeRate");

            migrationBuilder.DropForeignKey(
                name: "FK_ChargeRate_PortfolioProduct_PortfolioProductId",
                table: "ChargeRate");

            migrationBuilder.DropForeignKey(
                name: "FK_ChargeRate_TransactionType_TransactionTypeId",
                table: "ChargeRate");

            migrationBuilder.DropTable(
                name: "ChargeClientType");

            migrationBuilder.DropTable(
                name: "ChargePortfolioProduct");

            migrationBuilder.DropTable(
                name: "ChargeTransactionType");

            migrationBuilder.DropTable(
                name: "ChargeGroup");

            migrationBuilder.DropIndex(
                name: "IX_ChargeRate_ChargeClientTypeId",
                table: "ChargeRate");

            migrationBuilder.DropIndex(
                name: "IX_ChargeRate_ChargeGroupId",
                table: "ChargeRate");

            migrationBuilder.DropColumn(
                name: "ChargeClientTypeId",
                table: "ChargeRate");

            migrationBuilder.RenameColumn(
                name: "ChargeGroupId",
                table: "ChargeRate",
                newName: "ClientType");

            migrationBuilder.AlterColumn<int>(
                name: "TransactionTypeId",
                table: "ChargeRate",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "PortfolioProductId",
                table: "ChargeRate",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "EffectiveDate",
                table: "ChargeRate",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddForeignKey(
                name: "FK_ChargeRate_PortfolioProduct_PortfolioProductId",
                table: "ChargeRate",
                column: "PortfolioProductId",
                principalTable: "PortfolioProduct",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ChargeRate_TransactionType_TransactionTypeId",
                table: "ChargeRate",
                column: "TransactionTypeId",
                principalTable: "TransactionType",
                principalColumn: "Id");
        }
    }
}
