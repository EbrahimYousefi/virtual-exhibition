using Microsoft.EntityFrameworkCore.Migrations;

namespace VirtualExhibition.Data.Migrations
{
    public partial class Update_HallOptionTbl3 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DoNotShowMaxX",
                schema: "exhibition",
                table: "HallOption");

            migrationBuilder.DropColumn(
                name: "DoNotShowMaxY",
                schema: "exhibition",
                table: "HallOption");

            migrationBuilder.DropColumn(
                name: "DoNotShowMaxZ",
                schema: "exhibition",
                table: "HallOption");

            migrationBuilder.DropColumn(
                name: "DoNotShowMinX",
                schema: "exhibition",
                table: "HallOption");

            migrationBuilder.DropColumn(
                name: "DoNotShowMinY",
                schema: "exhibition",
                table: "HallOption");

            migrationBuilder.DropColumn(
                name: "DoNotShowMinZ",
                schema: "exhibition",
                table: "HallOption");

            migrationBuilder.AddColumn<float>(
                name: "MaxX",
                schema: "exhibition",
                table: "HallOption",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "MaxY",
                schema: "exhibition",
                table: "HallOption",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "MaxZ",
                schema: "exhibition",
                table: "HallOption",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "MinX",
                schema: "exhibition",
                table: "HallOption",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "MinY",
                schema: "exhibition",
                table: "HallOption",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "MinZ",
                schema: "exhibition",
                table: "HallOption",
                nullable: false,
                defaultValue: 0f);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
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

            migrationBuilder.AddColumn<float>(
                name: "DoNotShowMaxX",
                schema: "exhibition",
                table: "HallOption",
                type: "real",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "DoNotShowMaxY",
                schema: "exhibition",
                table: "HallOption",
                type: "real",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "DoNotShowMaxZ",
                schema: "exhibition",
                table: "HallOption",
                type: "real",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "DoNotShowMinX",
                schema: "exhibition",
                table: "HallOption",
                type: "real",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "DoNotShowMinY",
                schema: "exhibition",
                table: "HallOption",
                type: "real",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "DoNotShowMinZ",
                schema: "exhibition",
                table: "HallOption",
                type: "real",
                nullable: false,
                defaultValue: 0f);
        }
    }
}
