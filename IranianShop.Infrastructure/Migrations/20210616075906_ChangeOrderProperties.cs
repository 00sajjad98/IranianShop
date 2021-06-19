using Microsoft.EntityFrameworkCore.Migrations;

namespace IranianShop.Infrastructure.Migrations
{
    public partial class ChangeOrderProperties : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "UseDiscountCode",
                table: "Orders",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UseDiscountCode",
                table: "Orders");
        }
    }
}
