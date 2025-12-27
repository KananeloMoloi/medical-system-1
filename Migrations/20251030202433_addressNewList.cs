using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApplicationMVC.Migrations
{
    /// <inheritdoc />
    public partial class addressNewList : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Addresses_Patients_PatientId",
                table: "Addresses");

            migrationBuilder.RenameColumn(
                name: "PatientId",
                table: "Addresses",
                newName: "PatientdId");

            migrationBuilder.RenameIndex(
                name: "IX_Addresses_PatientId",
                table: "Addresses",
                newName: "IX_Addresses_PatientdId");

            migrationBuilder.AddForeignKey(
                name: "FK_Addresses_Patients_PatientdId",
                table: "Addresses",
                column: "PatientdId",
                principalTable: "Patients",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Addresses_Patients_PatientdId",
                table: "Addresses");

            migrationBuilder.RenameColumn(
                name: "PatientdId",
                table: "Addresses",
                newName: "PatientId");

            migrationBuilder.RenameIndex(
                name: "IX_Addresses_PatientdId",
                table: "Addresses",
                newName: "IX_Addresses_PatientId");

            migrationBuilder.AddForeignKey(
                name: "FK_Addresses_Patients_PatientId",
                table: "Addresses",
                column: "PatientId",
                principalTable: "Patients",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
