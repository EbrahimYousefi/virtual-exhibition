using Microsoft.EntityFrameworkCore.Migrations;

namespace VirtualExhibition.Data.Migrations
{
    public partial class Update_PaymentTbl1 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Code",
                schema: "exhibition",
                table: "Payment",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Code",
                schema: "exhibition",
                table: "Payment");
        }
    }
}
