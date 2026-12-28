using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace VirtualExhibition.Data.Migrations
{
    public partial class Add_HallOptionTbl : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "hallOption",
                schema: "exhibition",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    HallCode = table.Column<int>(nullable: false),
                    HasNextHall = table.Column<bool>(nullable: false),
                    HasPreviousHall = table.Column<bool>(nullable: false),
                    UpHallCode = table.Column<int>(nullable: false),
                    DownHallCode = table.Column<int>(nullable: false),
                    LeftHallCode = table.Column<int>(nullable: false),
                    RightHallCode = table.Column<int>(nullable: false),
                    NextMaxX = table.Column<float>(nullable: false),
                    NextMinX = table.Column<float>(nullable: false),
                    NextMaxY = table.Column<float>(nullable: false),
                    NextMinY = table.Column<float>(nullable: false),
                    NextMaxZ = table.Column<float>(nullable: false),
                    NextMinZ = table.Column<float>(nullable: false),
                    PreviousMaxX = table.Column<float>(nullable: false),
                    PreviousMinX = table.Column<float>(nullable: false),
                    PreviousMaxY = table.Column<float>(nullable: false),
                    PreviousMinY = table.Column<float>(nullable: false),
                    PreviousMaxZ = table.Column<float>(nullable: false),
                    PreviousMinZ = table.Column<float>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_hallOption", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "hallOption",
                schema: "exhibition");
        }
    }
}
