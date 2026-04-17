using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ApnaTiffinService.Migrations
{
    /// <inheritdoc />
    public partial class update_changes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CustomerMasters_AreaMaster_AreaMasterid",
                table: "CustomerMasters");

            migrationBuilder.DropColumn(
                name: "AreaId",
                table: "CustomerMasters");

            migrationBuilder.RenameColumn(
                name: "AreaMasterid",
                table: "CustomerMasters",
                newName: "AreaMasterId");

            migrationBuilder.RenameIndex(
                name: "IX_CustomerMasters_AreaMasterid",
                table: "CustomerMasters",
                newName: "IX_CustomerMasters_AreaMasterId");

            migrationBuilder.AlterColumn<int>(
                name: "AreaMasterId",
                table: "CustomerMasters",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_CustomerMasters_AreaMaster_AreaMasterId",
                table: "CustomerMasters",
                column: "AreaMasterId",
                principalTable: "AreaMaster",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CustomerMasters_AreaMaster_AreaMasterId",
                table: "CustomerMasters");

            migrationBuilder.RenameColumn(
                name: "AreaMasterId",
                table: "CustomerMasters",
                newName: "AreaMasterid");

            migrationBuilder.RenameIndex(
                name: "IX_CustomerMasters_AreaMasterId",
                table: "CustomerMasters",
                newName: "IX_CustomerMasters_AreaMasterid");

            migrationBuilder.AlterColumn<int>(
                name: "AreaMasterid",
                table: "CustomerMasters",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "AreaId",
                table: "CustomerMasters",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddForeignKey(
                name: "FK_CustomerMasters_AreaMaster_AreaMasterid",
                table: "CustomerMasters",
                column: "AreaMasterid",
                principalTable: "AreaMaster",
                principalColumn: "id");
        }
    }
}
