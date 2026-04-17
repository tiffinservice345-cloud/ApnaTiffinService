using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ApnaTiffinService.Migrations
{
    /// <inheritdoc />
    public partial class update_table_OrderSchedule : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "AssignOrders",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Status",
                table: "AssignOrders");
        }
    }
}
