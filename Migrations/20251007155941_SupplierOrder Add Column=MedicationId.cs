using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApplicationMVC.Migrations
{
    /// <inheritdoc />
    public partial class SupplierOrderAddColumnMedicationId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "ConsumableId",
                table: "SupplierOrderItem",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "MedicationId",
                table: "SupplierOrderItem",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SupplierOrderItem_MedicationId",
                table: "SupplierOrderItem",
                column: "MedicationId");

            migrationBuilder.AddForeignKey(
                name: "FK_SupplierOrderItem_Medication_MedicationId",
                table: "SupplierOrderItem",
                column: "MedicationId",
                principalTable: "Medication",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SupplierOrderItem_Medication_MedicationId",
                table: "SupplierOrderItem");

            migrationBuilder.DropIndex(
                name: "IX_SupplierOrderItem_MedicationId",
                table: "SupplierOrderItem");

            migrationBuilder.DropColumn(
                name: "MedicationId",
                table: "SupplierOrderItem");

            migrationBuilder.AlterColumn<int>(
                name: "ConsumableId",
                table: "SupplierOrderItem",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);
        }
    }
}
