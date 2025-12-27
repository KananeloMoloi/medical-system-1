using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApplicationMVC.Migrations
{
    /// <inheritdoc />
    public partial class AdministerMedication : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AdministerMedications_WardMedication_WardMedicationId",
                table: "AdministerMedications");

            migrationBuilder.RenameColumn(
                name: "WardMedicationId",
                table: "AdministerMedications",
                newName: "MedicationId");

            migrationBuilder.RenameIndex(
                name: "IX_AdministerMedications_WardMedicationId",
                table: "AdministerMedications",
                newName: "IX_AdministerMedications_MedicationId");

            migrationBuilder.AddForeignKey(
                name: "FK_AdministerMedications_Medication_MedicationId",
                table: "AdministerMedications",
                column: "MedicationId",
                principalTable: "Medication",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AdministerMedications_Medication_MedicationId",
                table: "AdministerMedications");

            migrationBuilder.RenameColumn(
                name: "MedicationId",
                table: "AdministerMedications",
                newName: "WardMedicationId");

            migrationBuilder.RenameIndex(
                name: "IX_AdministerMedications_MedicationId",
                table: "AdministerMedications",
                newName: "IX_AdministerMedications_WardMedicationId");

            migrationBuilder.AddForeignKey(
                name: "FK_AdministerMedications_WardMedication_WardMedicationId",
                table: "AdministerMedications",
                column: "WardMedicationId",
                principalTable: "WardMedication",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
