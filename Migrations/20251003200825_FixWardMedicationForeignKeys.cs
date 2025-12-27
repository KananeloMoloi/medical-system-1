using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApplicationMVC.Migrations
{
    /// <inheritdoc />
    public partial class FixWardMedicationForeignKeys : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StockAlerts_WardMedication_WardMedicationId1",
                table: "StockAlerts");

            migrationBuilder.DropForeignKey(
                name: "FK_StockRequestItem_WardMedication_WardMedicationId1",
                table: "StockRequestItem");

            migrationBuilder.DropIndex(
                name: "IX_StockRequestItem_WardMedicationId1",
                table: "StockRequestItem");

            migrationBuilder.DropIndex(
                name: "IX_StockAlerts_WardMedicationId1",
                table: "StockAlerts");

            migrationBuilder.DropColumn(
                name: "WardMedicationId1",
                table: "StockRequestItem");

            migrationBuilder.DropColumn(
                name: "WardMedicationId1",
                table: "StockAlerts");

            migrationBuilder.AlterColumn<int>(
                name: "WardConsumableId",
                table: "StockItem",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "WardMedicationId1",
                table: "StockRequestItem",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "WardConsumableId",
                table: "StockItem",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "WardMedicationId1",
                table: "StockAlerts",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_StockRequestItem_WardMedicationId1",
                table: "StockRequestItem",
                column: "WardMedicationId1");

            migrationBuilder.CreateIndex(
                name: "IX_StockAlerts_WardMedicationId1",
                table: "StockAlerts",
                column: "WardMedicationId1");

            migrationBuilder.AddForeignKey(
                name: "FK_StockAlerts_WardMedication_WardMedicationId1",
                table: "StockAlerts",
                column: "WardMedicationId1",
                principalTable: "WardMedication",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_StockRequestItem_WardMedication_WardMedicationId1",
                table: "StockRequestItem",
                column: "WardMedicationId1",
                principalTable: "WardMedication",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
