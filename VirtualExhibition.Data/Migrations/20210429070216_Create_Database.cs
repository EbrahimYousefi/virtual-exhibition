using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace VirtualExhibition.Data.Migrations
{
    public partial class Create_Database : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "exhibition");

            migrationBuilder.CreateTable(
                name: "Document",
                schema: "exhibition",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    FileName = table.Column<string>(nullable: true),
                    OriginName = table.Column<string>(nullable: true),
                    EntityName = table.Column<string>(nullable: true),
                    RelatedId = table.Column<Guid>(nullable: false),
                    DocumentType = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Document", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Exhibition",
                schema: "exhibition",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    Title = table.Column<string>(nullable: true),
                    Subject = table.Column<string>(nullable: true),
                    Description = table.Column<string>(nullable: true),
                    Code = table.Column<int>(nullable: false),
                    StartDate = table.Column<DateTime>(nullable: false),
                    EndDate = table.Column<DateTime>(nullable: false),
                    ExhibitionType = table.Column<int>(nullable: false),
                    Price = table.Column<float>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Exhibition", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Plan",
                schema: "exhibition",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    Title = table.Column<string>(nullable: true),
                    Code = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Plan", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "User",
                schema: "exhibition",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    UserName = table.Column<string>(nullable: true),
                    Password = table.Column<string>(nullable: true),
                    CompanyName = table.Column<string>(nullable: true),
                    RegistrationNumber = table.Column<string>(nullable: true),
                    BoardName = table.Column<string>(nullable: true),
                    CEOName = table.Column<string>(nullable: true),
                    Mobile = table.Column<string>(nullable: true),
                    Tell = table.Column<string>(nullable: true),
                    Address = table.Column<string>(nullable: true),
                    Email = table.Column<string>(nullable: true),
                    Code = table.Column<int>(nullable: false),
                    IsConfirmed = table.Column<bool>(nullable: false),
                    IsApproved = table.Column<bool>(nullable: false),
                    UserType = table.Column<int>(nullable: false),
                    PlanId = table.Column<Guid>(nullable: false),
                    ExhibitionId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_User", x => x.Id);
                    table.ForeignKey(
                        name: "FK_User_Exhibition_ExhibitionId",
                        column: x => x.ExhibitionId,
                        principalSchema: "exhibition",
                        principalTable: "Exhibition",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_User_Plan_PlanId",
                        column: x => x.PlanId,
                        principalSchema: "exhibition",
                        principalTable: "Plan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "News",
                schema: "exhibition",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    Title = table.Column<string>(nullable: true),
                    Description = table.Column<string>(nullable: true),
                    Code = table.Column<int>(nullable: false),
                    CreatorId = table.Column<Guid>(nullable: false),
                    ExhibitionId = table.Column<Guid>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_News", x => x.Id);
                    table.ForeignKey(
                        name: "FK_News_User_CreatorId",
                        column: x => x.CreatorId,
                        principalSchema: "exhibition",
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_News_Exhibition_ExhibitionId",
                        column: x => x.ExhibitionId,
                        principalSchema: "exhibition",
                        principalTable: "Exhibition",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Payment",
                schema: "exhibition",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    Amount = table.Column<float>(nullable: false),
                    PaymentStatus = table.Column<int>(nullable: false),
                    UserId = table.Column<Guid>(nullable: false),
                    ExhibitionId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Payment", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Payment_Exhibition_ExhibitionId",
                        column: x => x.ExhibitionId,
                        principalSchema: "exhibition",
                        principalTable: "Exhibition",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Payment_User_UserId",
                        column: x => x.UserId,
                        principalSchema: "exhibition",
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_News_CreatorId",
                schema: "exhibition",
                table: "News",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_News_ExhibitionId",
                schema: "exhibition",
                table: "News",
                column: "ExhibitionId");

            migrationBuilder.CreateIndex(
                name: "IX_Payment_ExhibitionId",
                schema: "exhibition",
                table: "Payment",
                column: "ExhibitionId");

            migrationBuilder.CreateIndex(
                name: "IX_Payment_UserId",
                schema: "exhibition",
                table: "Payment",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_User_ExhibitionId",
                schema: "exhibition",
                table: "User",
                column: "ExhibitionId");

            migrationBuilder.CreateIndex(
                name: "IX_User_PlanId",
                schema: "exhibition",
                table: "User",
                column: "PlanId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Document",
                schema: "exhibition");

            migrationBuilder.DropTable(
                name: "News",
                schema: "exhibition");

            migrationBuilder.DropTable(
                name: "Payment",
                schema: "exhibition");

            migrationBuilder.DropTable(
                name: "User",
                schema: "exhibition");

            migrationBuilder.DropTable(
                name: "Exhibition",
                schema: "exhibition");

            migrationBuilder.DropTable(
                name: "Plan",
                schema: "exhibition");
        }
    }
}
