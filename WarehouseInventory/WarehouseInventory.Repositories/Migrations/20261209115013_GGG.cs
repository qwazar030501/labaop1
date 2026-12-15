using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WarehouseInventory.Repositories.Migrations
{
    /// <inheritdoc />
    public partial class GGG : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Materials",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Description",
                table: "Materials");
        }
    }
}
