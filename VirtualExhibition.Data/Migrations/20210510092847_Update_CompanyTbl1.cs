using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace VirtualExhibition.Data.Migrations
{
    public partial class Update_CompanyTbl1 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Company_Plan_PlanId",
                schema: "exhibition",
                table: "Company");

            migrationBuilder.AlterColumn<Guid>(
                name: "PlanId",
                schema: "exhibition",
                table: "Company",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddForeignKey(
                name: "FK_Company_Plan_PlanId",
                schema: "exhibition",
                table: "Company",
                column: "PlanId",
                principalSchema: "exhibition",
                principalTable: "Plan",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Company_Plan_PlanId",
                schema: "exhibition",
                table: "Company");

            migrationBuilder.AlterColumn<Guid>(
                name: "PlanId",
                schema: "exhibition",
                table: "Company",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(Guid),
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Company_Plan_PlanId",
                schema: "exhibition",
                table: "Company",
                column: "PlanId",
                principalSchema: "exhibition",
                principalTable: "Plan",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
