using Microsoft.EntityFrameworkCore.Migrations;

namespace VirtualExhibition.Data.Migrations
{
    public partial class Update_HallOptionTbl : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_hallOption",
                schema: "exhibition",
                table: "hallOption");

            migrationBuilder.RenameTable(
                name: "hallOption",
                schema: "exhibition",
                newName: "HallOption",
                newSchema: "exhibition");

            migrationBuilder.AddPrimaryKey(
                name: "PK_HallOption",
                schema: "exhibition",
                table: "HallOption",
                column: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_HallOption",
                schema: "exhibition",
                table: "HallOption");

            migrationBuilder.RenameTable(
                name: "HallOption",
                schema: "exhibition",
                newName: "hallOption",
                newSchema: "exhibition");

            migrationBuilder.AddPrimaryKey(
                name: "PK_hallOption",
                schema: "exhibition",
                table: "hallOption",
                column: "Id");
        }
    }
}
