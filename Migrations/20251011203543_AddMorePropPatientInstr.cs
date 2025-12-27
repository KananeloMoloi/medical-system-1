using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApplicationMVC.Migrations
{
    /// <inheritdoc />
    public partial class AddMorePropPatientInstr : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PatientInstruction_Users_ApplicationUserId",
                table: "PatientInstruction");

            migrationBuilder.DropIndex(
                name: "IX_PatientInstruction_ApplicationUserId",
                table: "PatientInstruction");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId",
                table: "PatientInstruction");

            migrationBuilder.AlterColumn<string>(
                name: "Reason",
                table: "VisitSchedule",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "InstructionText",
                table: "PatientInstruction",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "CancellationReason",
                table: "PatientInstruction",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "PatientInstruction",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "DoctorId",
                table: "PatientInstruction",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "PatientInstruction",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "OtherDetails",
                table: "PatientInstruction",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "PatientInstruction",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_PatientInstruction_DoctorId",
                table: "PatientInstruction",
                column: "DoctorId");

            migrationBuilder.AddForeignKey(
                name: "FK_PatientInstruction_Users_DoctorId",
                table: "PatientInstruction",
                column: "DoctorId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PatientInstruction_Users_DoctorId",
                table: "PatientInstruction");

            migrationBuilder.DropIndex(
                name: "IX_PatientInstruction_DoctorId",
                table: "PatientInstruction");

            migrationBuilder.DropColumn(
                name: "CancellationReason",
                table: "PatientInstruction");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "PatientInstruction");

            migrationBuilder.DropColumn(
                name: "DoctorId",
                table: "PatientInstruction");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "PatientInstruction");

            migrationBuilder.DropColumn(
                name: "OtherDetails",
                table: "PatientInstruction");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "PatientInstruction");

            migrationBuilder.AlterColumn<string>(
                name: "Reason",
                table: "VisitSchedule",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(300)",
                oldMaxLength: 300,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "InstructionText",
                table: "PatientInstruction",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(300)",
                oldMaxLength: 300);

            migrationBuilder.AddColumn<Guid>(
                name: "ApplicationUserId",
                table: "PatientInstruction",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PatientInstruction_ApplicationUserId",
                table: "PatientInstruction",
                column: "ApplicationUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_PatientInstruction_Users_ApplicationUserId",
                table: "PatientInstruction",
                column: "ApplicationUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
