using Microsoft.EntityFrameworkCore.Migrations;

namespace IranianShop.Infrastructure.Migrations
{
    public partial class ChangedsubgroupModel : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SubgroupId",
                table: "Products",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Products_SubgroupId",
                table: "Products",
                column: "SubgroupId");

            migrationBuilder.AddForeignKey(
                name: "FK_Products_Subgroups_SubgroupId",
                table: "Products",
                column: "SubgroupId",
                principalTable: "Subgroups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Products_Subgroups_SubgroupId",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "IX_Products_SubgroupId",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "SubgroupId",
                table: "Products");
        }
    }
}
