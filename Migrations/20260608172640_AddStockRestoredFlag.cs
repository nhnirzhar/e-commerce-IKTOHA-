using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IKTOHA.Web.Migrations
{
    /// <inheritdoc />
    public partial class AddStockRestoredFlag : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "StockRestored",
                table: "Orders",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "StockRestored",
                table: "Orders");
        }
    }
}
