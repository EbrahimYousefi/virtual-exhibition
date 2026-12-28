using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace VirtualExhibition.Data.Migrations
{
    public partial class Update_Database1 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_User_Plan_PlanId",
                schema: "exhibition",
                table: "User");

            migrationBuilder.DropIndex(
                name: "IX_User_PlanId",
                schema: "exhibition",
                table: "User");

            migrationBuilder.DropIndex(
                name: "IX_Payment_UserId",
                schema: "exhibition",
                table: "Payment");

            migrationBuilder.DropColumn(
                name: "PlanId",
                schema: "exhibition",
                table: "User");

            migrationBuilder.CreateTable(
                name: "Company",
                schema: "exhibition",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    Description = table.Column<string>(nullable: true),
                    Code = table.Column<int>(nullable: false),
                    UserId = table.Column<Guid>(nullable: false),
                    PlanId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Company", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Company_Plan_PlanId",
                        column: x => x.PlanId,
                        principalSchema: "exhibition",
                        principalTable: "Plan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Company_User_UserId",
                        column: x => x.UserId,
                        principalSchema: "exhibition",
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Payment_UserId",
                schema: "exhibition",
                table: "Payment",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Company_PlanId",
                schema: "exhibition",
                table: "Company",
                column: "PlanId");

            migrationBuilder.CreateIndex(
                name: "IX_Company_UserId",
                schema: "exhibition",
                table: "Company",
                column: "UserId",
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Company",
                schema: "exhibition");

            migrationBuilder.DropIndex(
                name: "IX_Payment_UserId",
                schema: "exhibition",
                table: "Payment");

            migrationBuilder.AddColumn<Guid>(
                name: "PlanId",
                schema: "exhibition",
                table: "User",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_User_PlanId",
                schema: "exhibition",
                table: "User",
                column: "PlanId");

            migrationBuilder.CreateIndex(
                name: "IX_Payment_UserId",
                schema: "exhibition",
                table: "Payment",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_User_Plan_PlanId",
                schema: "exhibition",
                table: "User",
                column: "PlanId",
                principalSchema: "exhibition",
                principalTable: "Plan",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
