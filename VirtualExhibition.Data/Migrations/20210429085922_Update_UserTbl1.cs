using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace VirtualExhibition.Data.Migrations
{
    public partial class Update_UserTbl1 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_User_Exhibition_ExhibitionId",
                schema: "exhibition",
                table: "User");

            migrationBuilder.DropForeignKey(
                name: "FK_User_Plan_PlanId",
                schema: "exhibition",
                table: "User");

            migrationBuilder.AlterColumn<Guid>(
                name: "PlanId",
                schema: "exhibition",
                table: "User",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<Guid>(
                name: "ExhibitionId",
                schema: "exhibition",
                table: "User",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddForeignKey(
                name: "FK_User_Exhibition_ExhibitionId",
                schema: "exhibition",
                table: "User",
                column: "ExhibitionId",
                principalSchema: "exhibition",
                principalTable: "Exhibition",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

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

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_User_Exhibition_ExhibitionId",
                schema: "exhibition",
                table: "User");

            migrationBuilder.DropForeignKey(
                name: "FK_User_Plan_PlanId",
                schema: "exhibition",
                table: "User");

            migrationBuilder.AlterColumn<Guid>(
                name: "PlanId",
                schema: "exhibition",
                table: "User",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(Guid),
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "ExhibitionId",
                schema: "exhibition",
                table: "User",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(Guid),
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_User_Exhibition_ExhibitionId",
                schema: "exhibition",
                table: "User",
                column: "ExhibitionId",
                principalSchema: "exhibition",
                principalTable: "Exhibition",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_User_Plan_PlanId",
                schema: "exhibition",
                table: "User",
                column: "PlanId",
                principalSchema: "exhibition",
                principalTable: "Plan",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
