using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace VirtualExhibition.Data.Migrations
{
    public partial class Add_HallTbl : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Hall",
                schema: "exhibition",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    Title = table.Column<string>(nullable: true),
                    Code = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Hall", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PlanHall",
                schema: "exhibition",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    PlanId = table.Column<Guid>(nullable: false),
                    HallId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlanHall", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PlanHall_Hall_HallId",
                        column: x => x.HallId,
                        principalSchema: "exhibition",
                        principalTable: "Hall",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PlanHall_Plan_PlanId",
                        column: x => x.PlanId,
                        principalSchema: "exhibition",
                        principalTable: "Plan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PlanHall_HallId",
                schema: "exhibition",
                table: "PlanHall",
                column: "HallId");

            migrationBuilder.CreateIndex(
                name: "IX_PlanHall_PlanId",
                schema: "exhibition",
                table: "PlanHall",
                column: "PlanId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PlanHall",
                schema: "exhibition");

            migrationBuilder.DropTable(
                name: "Hall",
                schema: "exhibition");
        }
    }
}
