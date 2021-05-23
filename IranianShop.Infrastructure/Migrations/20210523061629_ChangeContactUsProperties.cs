using Microsoft.EntityFrameworkCore.Migrations;

namespace IranianShop.Infrastructure.Migrations
{
    public partial class ChangeContactUsProperties : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Content",
                table: "ContactUs",
                newName: "Comment");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Comment",
                table: "ContactUs",
                newName: "Content");
        }
    }
}
