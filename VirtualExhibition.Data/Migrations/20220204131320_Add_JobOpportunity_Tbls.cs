using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace VirtualExhibition.Data.Migrations
{
    public partial class Add_JobOpportunity_Tbls : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "JobOpportunity",
                schema: "exhibition",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    Title = table.Column<string>(nullable: true),
                    Field = table.Column<string>(nullable: true),
                    Description = table.Column<string>(nullable: true),
                    Number = table.Column<int>(nullable: false),
                    Gender = table.Column<int>(nullable: false),
                    Degree = table.Column<int>(nullable: false),
                    UserId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobOpportunity", x => x.Id);
                    table.ForeignKey(
                        name: "FK_JobOpportunity_User_UserId",
                        column: x => x.UserId,
                        principalSchema: "exhibition",
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "JobOpportunityRequest",
                schema: "exhibition",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    FirstName = table.Column<string>(nullable: true),
                    LastName = table.Column<string>(nullable: true),
                    Mobile = table.Column<string>(nullable: true),
                    Tell = table.Column<string>(nullable: true),
                    Description = table.Column<string>(nullable: true),
                    Code = table.Column<int>(nullable: false),
                    JobOpportunityId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobOpportunityRequest", x => x.Id);
                    table.ForeignKey(
                        name: "FK_JobOpportunityRequest_JobOpportunity_JobOpportunityId",
                        column: x => x.JobOpportunityId,
                        principalSchema: "exhibition",
                        principalTable: "JobOpportunity",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_JobOpportunity_UserId",
                schema: "exhibition",
                table: "JobOpportunity",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_JobOpportunityRequest_JobOpportunityId",
                schema: "exhibition",
                table: "JobOpportunityRequest",
                column: "JobOpportunityId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "JobOpportunityRequest",
                schema: "exhibition");

            migrationBuilder.DropTable(
                name: "JobOpportunity",
                schema: "exhibition");
        }
    }
}
