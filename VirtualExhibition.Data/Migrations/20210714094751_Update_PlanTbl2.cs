using Microsoft.EntityFrameworkCore.Migrations;

namespace VirtualExhibition.Data.Migrations
{
    public partial class Update_PlanTbl2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<float>(
                name: "MaxX",
                schema: "exhibition",
                table: "Plan",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "MaxY",
                schema: "exhibition",
                table: "Plan",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "MaxZ",
                schema: "exhibition",
                table: "Plan",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "MinX",
                schema: "exhibition",
                table: "Plan",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "MinY",
                schema: "exhibition",
                table: "Plan",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "MinZ",
                schema: "exhibition",
                table: "Plan",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "StartX",
                schema: "exhibition",
                table: "Plan",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "StartY",
                schema: "exhibition",
                table: "Plan",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "StartZ",
                schema: "exhibition",
                table: "Plan",
                nullable: false,
                defaultValue: 0f);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MaxX",
                schema: "exhibition",
                table: "Plan");

            migrationBuilder.DropColumn(
                name: "MaxY",
                schema: "exhibition",
                table: "Plan");

            migrationBuilder.DropColumn(
                name: "MaxZ",
                schema: "exhibition",
                table: "Plan");

            migrationBuilder.DropColumn(
                name: "MinX",
                schema: "exhibition",
                table: "Plan");

            migrationBuilder.DropColumn(
                name: "MinY",
                schema: "exhibition",
                table: "Plan");

            migrationBuilder.DropColumn(
                name: "MinZ",
                schema: "exhibition",
                table: "Plan");

            migrationBuilder.DropColumn(
                name: "StartX",
                schema: "exhibition",
                table: "Plan");

            migrationBuilder.DropColumn(
                name: "StartY",
                schema: "exhibition",
                table: "Plan");

            migrationBuilder.DropColumn(
                name: "StartZ",
                schema: "exhibition",
                table: "Plan");
        }
    }
}
