using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ApnaTiffinService.Migrations
{
    /// <inheritdoc />
    public partial class mansur_panda : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AssignOrders_OrderMasters_OrderMasterId",
                table: "AssignOrders");

            migrationBuilder.DropIndex(
                name: "IX_AssignOrders_OrderMasterId",
                table: "AssignOrders");

            migrationBuilder.DropColumn(
                name: "OrderMasterId",
                table: "AssignOrders");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "OrderMasterId",
                table: "AssignOrders",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_AssignOrders_OrderMasterId",
                table: "AssignOrders",
                column: "OrderMasterId");

            migrationBuilder.AddForeignKey(
                name: "FK_AssignOrders_OrderMasters_OrderMasterId",
                table: "AssignOrders",
                column: "OrderMasterId",
                principalTable: "OrderMasters",
                principalColumn: "Id");
        }
    }
}
