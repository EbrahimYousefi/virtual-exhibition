using Microsoft.EntityFrameworkCore.Migrations;

namespace VirtualExhibition.Data.Migrations
{
    public partial class Update_HallOptionTbl5 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AllRangePlan",
                schema: "exhibition",
                table: "HallOption",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "HasReversePlan",
                schema: "exhibition",
                table: "HallOption",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "ReversePlanCode",
                schema: "exhibition",
                table: "HallOption",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AllRangePlan",
                schema: "exhibition",
                table: "HallOption");

            migrationBuilder.DropColumn(
                name: "HasReversePlan",
                schema: "exhibition",
                table: "HallOption");

            migrationBuilder.DropColumn(
                name: "ReversePlanCode",
                schema: "exhibition",
                table: "HallOption");
        }
    }
}
