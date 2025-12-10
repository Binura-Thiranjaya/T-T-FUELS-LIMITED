using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TandTFuel.Migrations
{
    /// <inheritdoc />
    public partial class DBUpdate7120210 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_EmployeeStations",
                table: "EmployeeStations");

            migrationBuilder.DropIndex(
                name: "IX_Employees_UserName",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "EmployeeStations");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "UserName",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "WeeklyHours",
                table: "Employees");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Stations",
                newName: "StationName");

            migrationBuilder.AddPrimaryKey(
                name: "PK_EmployeeStations",
                table: "EmployeeStations",
                columns: new[] { "EmployeeId", "StationId" });

            migrationBuilder.CreateIndex(
                name: "IX_Employees_Name",
                table: "Employees",
                column: "Name",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_EmployeeStations",
                table: "EmployeeStations");

            migrationBuilder.DropIndex(
                name: "IX_Employees_Name",
                table: "Employees");

            migrationBuilder.RenameColumn(
                name: "StationName",
                table: "Stations",
                newName: "Name");

            migrationBuilder.AddColumn<int>(
                name: "Id",
                table: "EmployeeStations",
                type: "int",
                nullable: false,
                defaultValue: 0)
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "Employees",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UserName",
                table: "Employees",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<double>(
                name: "WeeklyHours",
                table: "Employees",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddPrimaryKey(
                name: "PK_EmployeeStations",
                table: "EmployeeStations",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Employees_UserName",
                table: "Employees",
                column: "UserName",
                unique: true);
        }
    }
}
