using Microsoft.EntityFrameworkCore.Migrations;

namespace PMS.Data.Migrations
{
    public partial class Added_ClientId_PortfolioAccount_BrokerClientCode : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ClientId",
                table: "PortfolioAccounts",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ClientId",
                table: "BrokerClientCode",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PortfolioAccounts_ClientId",
                table: "PortfolioAccounts",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_BrokerClientCode_ClientId",
                table: "BrokerClientCode",
                column: "ClientId");

            migrationBuilder.AddForeignKey(
                name: "FK_BrokerClientCode_Client_ClientId",
                table: "BrokerClientCode",
                column: "ClientId",
                principalTable: "Client",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PortfolioAccounts_Client_ClientId",
                table: "PortfolioAccounts",
                column: "ClientId",
                principalTable: "Client",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BrokerClientCode_Client_ClientId",
                table: "BrokerClientCode");

            migrationBuilder.DropForeignKey(
                name: "FK_PortfolioAccounts_Client_ClientId",
                table: "PortfolioAccounts");

            migrationBuilder.DropIndex(
                name: "IX_PortfolioAccounts_ClientId",
                table: "PortfolioAccounts");

            migrationBuilder.DropIndex(
                name: "IX_BrokerClientCode_ClientId",
                table: "BrokerClientCode");

            migrationBuilder.DropColumn(
                name: "ClientId",
                table: "PortfolioAccounts");

            migrationBuilder.DropColumn(
                name: "ClientId",
                table: "BrokerClientCode");
        }
    }
}
