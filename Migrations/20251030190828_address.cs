using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApplicationMVC.Migrations
{
    /// <inheritdoc />
    public partial class address : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedOn",
                table: "Addresses",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Addresses_Patients_PatientId",
                table: "Addresses",
                column: "PatientId",
                principalTable: "Patients",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedOn",
                table: "Addresses",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddForeignKey(
                name: "FK_Addresses_Patients_PatientdId",
                table: "Addresses",
                column: "PatientdId",
                principalTable: "Patients",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
