using Microsoft.EntityFrameworkCore.Migrations;

namespace VirtualExhibition.Data.Migrations
{
    public partial class Update_HallOptionTbl2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HasNextHall",
                schema: "exhibition",
                table: "HallOption");

            migrationBuilder.DropColumn(
                name: "HasPreviousHall",
                schema: "exhibition",
                table: "HallOption");

            migrationBuilder.DropColumn(
                name: "NextMaxX",
                schema: "exhibition",
                table: "HallOption");

            migrationBuilder.DropColumn(
                name: "NextMaxY",
                schema: "exhibition",
                table: "HallOption");

            migrationBuilder.DropColumn(
                name: "NextMaxZ",
                schema: "exhibition",
                table: "HallOption");

            migrationBuilder.DropColumn(
                name: "NextMinX",
                schema: "exhibition",
                table: "HallOption");

            migrationBuilder.DropColumn(
                name: "NextMinY",
                schema: "exhibition",
                table: "HallOption");

            migrationBuilder.DropColumn(
                name: "NextMinZ",
                schema: "exhibition",
                table: "HallOption");

            migrationBuilder.DropColumn(
                name: "PreviousMaxX",
                schema: "exhibition",
                table: "HallOption");

            migrationBuilder.DropColumn(
                name: "PreviousMaxY",
                schema: "exhibition",
                table: "HallOption");

            migrationBuilder.DropColumn(
                name: "PreviousMaxZ",
                schema: "exhibition",
                table: "HallOption");

            migrationBuilder.DropColumn(
                name: "PreviousMinX",
                schema: "exhibition",
                table: "HallOption");

            migrationBuilder.DropColumn(
                name: "PreviousMinY",
                schema: "exhibition",
                table: "HallOption");

            migrationBuilder.DropColumn(
                name: "PreviousMinZ",
                schema: "exhibition",
                table: "HallOption");

            migrationBuilder.AddColumn<float>(
                name: "DoNotShowMaxX",
                schema: "exhibition",
                table: "HallOption",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "DoNotShowMaxY",
                schema: "exhibition",
                table: "HallOption",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "DoNotShowMaxZ",
                schema: "exhibition",
                table: "HallOption",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "DoNotShowMinX",
                schema: "exhibition",
                table: "HallOption",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "DoNotShowMinY",
                schema: "exhibition",
                table: "HallOption",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "DoNotShowMinZ",
                schema: "exhibition",
                table: "HallOption",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<bool>(
                name: "HasDownHall",
                schema: "exhibition",
                table: "HallOption",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "HasLeftHall",
                schema: "exhibition",
                table: "HallOption",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "HasRightHall",
                schema: "exhibition",
                table: "HallOption",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "HasUpHall",
                schema: "exhibition",
                table: "HallOption",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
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

            migrationBuilder.DropColumn(
                name: "HasDownHall",
                schema: "exhibition",
                table: "HallOption");

            migrationBuilder.DropColumn(
                name: "HasLeftHall",
                schema: "exhibition",
                table: "HallOption");

            migrationBuilder.DropColumn(
                name: "HasRightHall",
                schema: "exhibition",
                table: "HallOption");

            migrationBuilder.DropColumn(
                name: "HasUpHall",
                schema: "exhibition",
                table: "HallOption");

            migrationBuilder.AddColumn<bool>(
                name: "HasNextHall",
                schema: "exhibition",
                table: "HallOption",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "HasPreviousHall",
                schema: "exhibition",
                table: "HallOption",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<float>(
                name: "NextMaxX",
                schema: "exhibition",
                table: "HallOption",
                type: "real",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "NextMaxY",
                schema: "exhibition",
                table: "HallOption",
                type: "real",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "NextMaxZ",
                schema: "exhibition",
                table: "HallOption",
                type: "real",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "NextMinX",
                schema: "exhibition",
                table: "HallOption",
                type: "real",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "NextMinY",
                schema: "exhibition",
                table: "HallOption",
                type: "real",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "NextMinZ",
                schema: "exhibition",
                table: "HallOption",
                type: "real",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "PreviousMaxX",
                schema: "exhibition",
                table: "HallOption",
                type: "real",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "PreviousMaxY",
                schema: "exhibition",
                table: "HallOption",
                type: "real",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "PreviousMaxZ",
                schema: "exhibition",
                table: "HallOption",
                type: "real",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "PreviousMinX",
                schema: "exhibition",
                table: "HallOption",
                type: "real",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "PreviousMinY",
                schema: "exhibition",
                table: "HallOption",
                type: "real",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "PreviousMinZ",
                schema: "exhibition",
                table: "HallOption",
                type: "real",
                nullable: false,
                defaultValue: 0f);
        }
    }
}
