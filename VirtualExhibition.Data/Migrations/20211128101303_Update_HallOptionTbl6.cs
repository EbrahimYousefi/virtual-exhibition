using Microsoft.EntityFrameworkCore.Migrations;

namespace VirtualExhibition.Data.Migrations
{
    public partial class Update_HallOptionTbl6 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AllRangePlan",
                schema: "exhibition",
                table: "HallOption");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AllRangePlan",
                schema: "exhibition",
                table: "HallOption",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
