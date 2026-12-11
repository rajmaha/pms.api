using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace PMS.Data.Migrations
{
    public partial class addedTbl_MeroshareDetail_DepositoryParticipant : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ApprovalModuleSetting",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ModuleId = table.Column<int>(type: "int", nullable: false),
                    PriorityLevel = table.Column<int>(type: "int", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApprovalModuleSetting", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ApprovalModuleSetting_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "DepositoryParticipant",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MeroshareDpId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DepositoryParticipant", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Approvals",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IndId = table.Column<int>(type: "int", nullable: false),
                    ApprovedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ApprovedBy = table.Column<int>(type: "int", nullable: false),
                    ApprovalModuleSettingId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Approvals", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Approvals_ApplicationUsers_ApprovedBy",
                        column: x => x.ApprovedBy,
                        principalTable: "ApplicationUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Approvals_ApprovalModuleSetting_ApprovalModuleSettingId",
                        column: x => x.ApprovalModuleSettingId,
                        principalTable: "ApprovalModuleSetting",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "MeroShareDetail",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    DepositoryParticipantId = table.Column<int>(type: "int", nullable: false),
                    CasbaRegistrationNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TransactionPin = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MeroShareDetail", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MeroShareDetail_Client_ClientId",
                        column: x => x.ClientId,
                        principalTable: "Client",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_MeroShareDetail_DepositoryParticipant_DepositoryParticipantId",
                        column: x => x.DepositoryParticipantId,
                        principalTable: "DepositoryParticipant",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalModuleSetting_RoleId",
                table: "ApprovalModuleSetting",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_Approvals_ApprovalModuleSettingId",
                table: "Approvals",
                column: "ApprovalModuleSettingId");

            migrationBuilder.CreateIndex(
                name: "IX_Approvals_ApprovedBy",
                table: "Approvals",
                column: "ApprovedBy");

            migrationBuilder.CreateIndex(
                name: "IX_MeroShareDetail_ClientId",
                table: "MeroShareDetail",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_MeroShareDetail_DepositoryParticipantId",
                table: "MeroShareDetail",
                column: "DepositoryParticipantId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Approvals");

            migrationBuilder.DropTable(
                name: "MeroShareDetail");

            migrationBuilder.DropTable(
                name: "ApprovalModuleSetting");

            migrationBuilder.DropTable(
                name: "DepositoryParticipant");
        }
    }
}
