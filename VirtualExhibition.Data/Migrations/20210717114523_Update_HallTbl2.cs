using Microsoft.EntityFrameworkCore.Migrations;

namespace VirtualExhibition.Data.Migrations
{
    public partial class Update_HallTbl2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<float>(
                name: "MaxX",
                schema: "exhibition",
                table: "Hall",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "MaxY",
                schema: "exhibition",
                table: "Hall",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "MaxZ",
                schema: "exhibition",
                table: "Hall",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "MinX",
                schema: "exhibition",
                table: "Hall",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "MinY",
                schema: "exhibition",
                table: "Hall",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "MinZ",
                schema: "exhibition",
                table: "Hall",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "StartX",
                schema: "exhibition",
                table: "Hall",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "StartY",
                schema: "exhibition",
                table: "Hall",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "StartZ",
                schema: "exhibition",
                table: "Hall",
                nullable: false,
                defaultValue: 0f);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MaxX",
                schema: "exhibition",
                table: "Hall");

            migrationBuilder.DropColumn(
                name: "MaxY",
                schema: "exhibition",
                table: "Hall");

            migrationBuilder.DropColumn(
                name: "MaxZ",
                schema: "exhibition",
                table: "Hall");

            migrationBuilder.DropColumn(
                name: "MinX",
                schema: "exhibition",
                table: "Hall");

            migrationBuilder.DropColumn(
                name: "MinY",
                schema: "exhibition",
                table: "Hall");

            migrationBuilder.DropColumn(
                name: "MinZ",
                schema: "exhibition",
                table: "Hall");

            migrationBuilder.DropColumn(
                name: "StartX",
                schema: "exhibition",
                table: "Hall");

            migrationBuilder.DropColumn(
                name: "StartY",
                schema: "exhibition",
                table: "Hall");

            migrationBuilder.DropColumn(
                name: "StartZ",
                schema: "exhibition",
                table: "Hall");
        }
    }
}
