using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ApnaTiffinService.Migrations
{
    /// <inheritdoc />
    public partial class altertable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AssignOrderPhotos");

            migrationBuilder.CreateTable(
                name: "OrderDelivered",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AssignOrderId = table.Column<int>(type: "int", nullable: false),
                    deliveredDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderDelivered", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrderDelivered_AssignOrders_AssignOrderId",
                        column: x => x.AssignOrderId,
                        principalTable: "AssignOrders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OrderDelivered_AssignOrderId",
                table: "OrderDelivered",
                column: "AssignOrderId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OrderDelivered");

            migrationBuilder.CreateTable(
                name: "AssignOrderPhotos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AssignOrderId = table.Column<int>(type: "int", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UploadedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssignOrderPhotos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AssignOrderPhotos_AssignOrders_AssignOrderId",
                        column: x => x.AssignOrderId,
                        principalTable: "AssignOrders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AssignOrderPhotos_AssignOrderId",
                table: "AssignOrderPhotos",
                column: "AssignOrderId");
        }
    }
}
