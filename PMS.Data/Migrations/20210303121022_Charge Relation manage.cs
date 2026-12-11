using Microsoft.EntityFrameworkCore.Migrations;

namespace PMS.Data.Migrations
{
    public partial class ChargeRelationmanage : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ChargePortfolioProduct_PortfolioProduct_PortfolioProductId",
                table: "ChargePortfolioProduct");

            migrationBuilder.DropForeignKey(
                name: "FK_ChargeRate_PortfolioProduct_PortfolioProductId",
                table: "ChargeRate");

            migrationBuilder.DropForeignKey(
                name: "FK_ChargeRate_TransactionType_TransactionTypeId",
                table: "ChargeRate");

            migrationBuilder.DropForeignKey(
                name: "FK_ChargeTransactionType_TransactionType_TransactionTypeId",
                table: "ChargeTransactionType");

            migrationBuilder.DropIndex(
                name: "IX_ChargeRate_PortfolioProductId",
                table: "ChargeRate");

            migrationBuilder.DropIndex(
                name: "IX_ChargeRate_TransactionTypeId",
                table: "ChargeRate");

            migrationBuilder.DropColumn(
                name: "PortfolioProductId",
                table: "ChargeRate");

            migrationBuilder.DropColumn(
                name: "TransactionTypeId",
                table: "ChargeRate");

            migrationBuilder.AddForeignKey(
                name: "FK_ChargePortfolioProduct_PortfolioProduct_PortfolioProductId",
                table: "ChargePortfolioProduct",
                column: "PortfolioProductId",
                principalTable: "PortfolioProduct",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ChargeTransactionType_TransactionType_TransactionTypeId",
                table: "ChargeTransactionType",
                column: "TransactionTypeId",
                principalTable: "TransactionType",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ChargePortfolioProduct_PortfolioProduct_PortfolioProductId",
                table: "ChargePortfolioProduct");

            migrationBuilder.DropForeignKey(
                name: "FK_ChargeTransactionType_TransactionType_TransactionTypeId",
                table: "ChargeTransactionType");

            migrationBuilder.AddColumn<int>(
                name: "PortfolioProductId",
                table: "ChargeRate",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TransactionTypeId",
                table: "ChargeRate",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ChargeRate_PortfolioProductId",
                table: "ChargeRate",
                column: "PortfolioProductId");

            migrationBuilder.CreateIndex(
                name: "IX_ChargeRate_TransactionTypeId",
                table: "ChargeRate",
                column: "TransactionTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_ChargePortfolioProduct_PortfolioProduct_PortfolioProductId",
                table: "ChargePortfolioProduct",
                column: "PortfolioProductId",
                principalTable: "PortfolioProduct",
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

            migrationBuilder.AddForeignKey(
                name: "FK_ChargeTransactionType_TransactionType_TransactionTypeId",
                table: "ChargeTransactionType",
                column: "TransactionTypeId",
                principalTable: "TransactionType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
