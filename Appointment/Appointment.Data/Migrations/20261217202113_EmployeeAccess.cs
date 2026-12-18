using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Appointment.Data.Migrations
{
    /// <inheritdoc />
    public partial class EmployeeAccess : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EmployeeId",
                table: "PushDevices",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "InviteCodeHash",
                table: "Employees",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "InviteExpiresAt",
                table: "Employees",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LoginEmail",
                table: "Employees",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PasswordHash",
                table: "Employees",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "AppointmentsManage",
                table: "EmployeePermissions",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_Employees_InviteCodeHash",
                table: "Employees",
                column: "InviteCodeHash",
                unique: true,
                filter: "[InviteCodeHash] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Employees_LoginEmail",
                table: "Employees",
                column: "LoginEmail",
                unique: true,
                filter: "[LoginEmail] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Employees_InviteCodeHash",
                table: "Employees");

            migrationBuilder.DropIndex(
                name: "IX_Employees_LoginEmail",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "EmployeeId",
                table: "PushDevices");

            migrationBuilder.DropColumn(
                name: "InviteCodeHash",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "InviteExpiresAt",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "LoginEmail",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "PasswordHash",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "AppointmentsManage",
                table: "EmployeePermissions");
        }
    }
}
