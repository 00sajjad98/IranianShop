using Microsoft.EntityFrameworkCore.Migrations;
using System;

namespace IranianShop.Infrastructure.Migrations
{
    public partial class addedFeatureGroup : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Features_Groups_GroupId",
                table: "Features");

            migrationBuilder.DropIndex(
                name: "IX_Features_GroupId",
                table: "Features");

            migrationBuilder.DropColumn(
                name: "GroupId",
                table: "Features");

            migrationBuilder.CreateTable(
                name: "FeatureGroups",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    FeatureId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    GroupId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DateModified = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Hidden = table.Column<bool>(type: "bit", nullable: false),
                    DateOfHiding = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeatureGroups", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FeatureGroups_Features_FeatureId",
                        column: x => x.FeatureId,
                        principalTable: "Features",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FeatureGroups_Groups_GroupId",
                        column: x => x.GroupId,
                        principalTable: "Groups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_FeatureGroups_FeatureId",
                table: "FeatureGroups",
                column: "FeatureId");

            migrationBuilder.CreateIndex(
                name: "IX_FeatureGroups_GroupId",
                table: "FeatureGroups",
                column: "GroupId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FeatureGroups");

            migrationBuilder.AddColumn<string>(
                name: "GroupId",
                table: "Features",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Features_GroupId",
                table: "Features",
                column: "GroupId");

            migrationBuilder.AddForeignKey(
                name: "FK_Features_Groups_GroupId",
                table: "Features",
                column: "GroupId",
                principalTable: "Groups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
