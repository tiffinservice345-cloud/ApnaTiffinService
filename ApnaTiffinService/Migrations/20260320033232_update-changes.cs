using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ApnaTiffinService.Migrations
{
    /// <inheritdoc />
    public partial class updatechanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AssignOrders_OrderMasters_OrderMasterId",
                table: "AssignOrders");

            migrationBuilder.AlterColumn<int>(
                name: "OrderMasterId",
                table: "AssignOrders",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "OrderScheduleId",
                table: "AssignOrders",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_AssignOrders_OrderScheduleId",
                table: "AssignOrders",
                column: "OrderScheduleId");

            migrationBuilder.AddForeignKey(
                name: "FK_AssignOrders_OrderMasters_OrderMasterId",
                table: "AssignOrders",
                column: "OrderMasterId",
                principalTable: "OrderMasters",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AssignOrders_OrderSchedules_OrderScheduleId",
                table: "AssignOrders",
                column: "OrderScheduleId",
                principalTable: "OrderSchedules",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AssignOrders_OrderMasters_OrderMasterId",
                table: "AssignOrders");

            migrationBuilder.DropForeignKey(
                name: "FK_AssignOrders_OrderSchedules_OrderScheduleId",
                table: "AssignOrders");

            migrationBuilder.DropIndex(
                name: "IX_AssignOrders_OrderScheduleId",
                table: "AssignOrders");

            migrationBuilder.DropColumn(
                name: "OrderScheduleId",
                table: "AssignOrders");

            migrationBuilder.AlterColumn<int>(
                name: "OrderMasterId",
                table: "AssignOrders",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_AssignOrders_OrderMasters_OrderMasterId",
                table: "AssignOrders",
                column: "OrderMasterId",
                principalTable: "OrderMasters",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
