using Microsoft.EntityFrameworkCore.Migrations;

namespace IranianShop.Infrastructure.Migrations
{
    public partial class addVerificationCodeToUser : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "VerificatoinCode",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "VerificatoinCode",
                table: "AspNetUsers");
        }
    }
}
