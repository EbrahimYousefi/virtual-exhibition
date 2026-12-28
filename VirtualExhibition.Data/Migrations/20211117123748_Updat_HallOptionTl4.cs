using Microsoft.EntityFrameworkCore.Migrations;

namespace VirtualExhibition.Data.Migrations
{
    public partial class Updat_HallOptionTl4 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MaxX",
                schema: "exhibition",
                table: "HallOption");

            migrationBuilder.DropColumn(
                name: "MaxY",
                schema: "exhibition",
                table: "HallOption");

            migrationBuilder.DropColumn(
                name: "MaxZ",
                schema: "exhibition",
                table: "HallOption");

            migrationBuilder.DropColumn(
                name: "MinX",
                schema: "exhibition",
                table: "HallOption");

            migrationBuilder.DropColumn(
                name: "MinY",
                schema: "exhibition",
                table: "HallOption");

            migrationBuilder.DropColumn(
                name: "MinZ",
                schema: "exhibition",
                table: "HallOption");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<float>(
                name: "MaxX",
                schema: "exhibition",
                table: "HallOption",
                type: "real",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "MaxY",
                schema: "exhibition",
                table: "HallOption",
                type: "real",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "MaxZ",
                schema: "exhibition",
                table: "HallOption",
                type: "real",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "MinX",
                schema: "exhibition",
                table: "HallOption",
                type: "real",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "MinY",
                schema: "exhibition",
                table: "HallOption",
                type: "real",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "MinZ",
                schema: "exhibition",
                table: "HallOption",
                type: "real",
                nullable: false,
                defaultValue: 0f);
        }
    }
}
