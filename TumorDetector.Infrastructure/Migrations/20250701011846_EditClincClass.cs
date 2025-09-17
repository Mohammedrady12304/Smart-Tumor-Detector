using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TumorDetector.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class EditClincClass : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Schedules_Clinics_ClinicId",
                table: "Schedules");

            migrationBuilder.DropForeignKey(
                name: "FK_Schedules_Users_ApplicationUserId",
                table: "Schedules");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Schedules",
                table: "Schedules");

            migrationBuilder.DropColumn(
                name: "SessionId",
                table: "Schedules");

            migrationBuilder.DropColumn(
                name: "PublishKey",
                table: "Schedules");

            migrationBuilder.DropColumn(
                name: "Url",
                table: "Schedules");

            migrationBuilder.RenameColumn(
                name: "ApplicationUserId",
                table: "Schedules",
                newName: "PatientId");

            migrationBuilder.RenameIndex(
                name: "IX_Schedules_ApplicationUserId",
                table: "Schedules",
                newName: "IX_Schedules_PatientId");

            migrationBuilder.AlterColumn<int>(
                name: "ClinicId",
                table: "Schedules",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Id",
                table: "Schedules",
                type: "int",
                nullable: false,
                defaultValue: 0)
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddColumn<DateTime>(
                name: "Date",
                table: "Schedules",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "IsBooked",
                table: "Schedules",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Schedules",
                table: "Schedules",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Schedules_Clinics_ClinicId",
                table: "Schedules",
                column: "ClinicId",
                principalTable: "Clinics",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Schedules_Users_PatientId",
                table: "Schedules",
                column: "PatientId",
                principalSchema: "security",
                principalTable: "Users",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Schedules_Clinics_ClinicId",
                table: "Schedules");

            migrationBuilder.DropForeignKey(
                name: "FK_Schedules_Users_PatientId",
                table: "Schedules");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Schedules",
                table: "Schedules");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "Schedules");

            migrationBuilder.DropColumn(
                name: "Date",
                table: "Schedules");

            migrationBuilder.DropColumn(
                name: "IsBooked",
                table: "Schedules");

            migrationBuilder.RenameColumn(
                name: "PatientId",
                table: "Schedules",
                newName: "ApplicationUserId");

            migrationBuilder.RenameIndex(
                name: "IX_Schedules_PatientId",
                table: "Schedules",
                newName: "IX_Schedules_ApplicationUserId");

            migrationBuilder.AlterColumn<int>(
                name: "ClinicId",
                table: "Schedules",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "SessionId",
                table: "Schedules",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PublishKey",
                table: "Schedules",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Url",
                table: "Schedules",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Schedules",
                table: "Schedules",
                column: "SessionId");

            migrationBuilder.AddForeignKey(
                name: "FK_Schedules_Clinics_ClinicId",
                table: "Schedules",
                column: "ClinicId",
                principalTable: "Clinics",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Schedules_Users_ApplicationUserId",
                table: "Schedules",
                column: "ApplicationUserId",
                principalSchema: "security",
                principalTable: "Users",
                principalColumn: "Id");
        }
    }
}
