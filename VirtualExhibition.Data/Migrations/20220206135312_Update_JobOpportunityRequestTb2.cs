using Microsoft.EntityFrameworkCore.Migrations;

namespace VirtualExhibition.Data.Migrations
{
    public partial class Update_JobOpportunityRequestTb2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Tell",
                schema: "exhibition",
                table: "JobOpportunityRequest");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Tell",
                schema: "exhibition",
                table: "JobOpportunityRequest",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
