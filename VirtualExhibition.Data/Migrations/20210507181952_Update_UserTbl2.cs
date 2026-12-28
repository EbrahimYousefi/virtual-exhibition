using Microsoft.EntityFrameworkCore.Migrations;

namespace VirtualExhibition.Data.Migrations
{
    public partial class Update_UserTbl2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CEONationalCode",
                schema: "exhibition",
                table: "User",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OperationNumber",
                schema: "exhibition",
                table: "User",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CEONationalCode",
                schema: "exhibition",
                table: "User");

            migrationBuilder.DropColumn(
                name: "OperationNumber",
                schema: "exhibition",
                table: "User");
        }
    }
}
