using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApplicationMVC.Migrations
{
    /// <inheritdoc />
    public partial class Medicationintoinvetory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "ConsumableId",
                table: "Inventory",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "MedicationId",
                table: "Inventory",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Inventory_MedicationId",
                table: "Inventory",
                column: "MedicationId");

            migrationBuilder.AddForeignKey(
                name: "FK_Inventory_Medication_MedicationId",
                table: "Inventory",
                column: "MedicationId",
                principalTable: "Medication",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Inventory_Medication_MedicationId",
                table: "Inventory");

            migrationBuilder.DropIndex(
                name: "IX_Inventory_MedicationId",
                table: "Inventory");

            migrationBuilder.DropColumn(
                name: "MedicationId",
                table: "Inventory");

            migrationBuilder.AlterColumn<int>(
                name: "ConsumableId",
                table: "Inventory",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);
        }
    }
}
