using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Lab0.Migrations
{
    /// <inheritdoc />
    public partial class AddEmployees : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Employees",
                columns: new[] { "Id", "Department", "FirstName", "HireDate", "LastName", "PESEL", "Position", "TerminationDate" },
                values: new object[,]
                {
                    { 2, "Administracja", "Jan", new DateTime(2015, 4, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Kowalski", "90010112345", "Kierownik", null },
                    { 3, "Zasoby Ludzkie", "Anna", new DateTime(2019, 8, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nowak", "92031554321", "Specjalista ds. HR", null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
