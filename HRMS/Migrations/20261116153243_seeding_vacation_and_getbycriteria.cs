using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace HRMS.Migrations
{
    /// <inheritdoc />
    public partial class seeding_vacation_and_getbycriteria : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Vacations",
                columns: new[] { "Id", "CreationDate", "EmployeeId", "EndDate", "Notes", "StartDate", "TypeId" },
                values: new object[,]
                {
                    { 1L, new DateTime(2026, 11, 16, 10, 0, 0, 0, DateTimeKind.Unspecified), 1L, new DateTime(2026, 12, 17, 23, 59, 59, 0, DateTimeKind.Unspecified), null, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 10L },
                    { 2L, new DateTime(2026, 11, 16, 11, 0, 0, 0, DateTimeKind.Unspecified), 2L, new DateTime(2027, 1, 7, 23, 59, 59, 0, DateTimeKind.Unspecified), "Medical leave", new DateTime(2027, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 11L },
                    { 3L, new DateTime(2026, 11, 16, 12, 0, 0, 0, DateTimeKind.Unspecified), 2L, new DateTime(2027, 2, 5, 23, 59, 59, 0, DateTimeKind.Unspecified), "Personal reasons", new DateTime(2027, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 12L }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Vacations",
                keyColumn: "Id",
                keyValue: 1L);

            migrationBuilder.DeleteData(
                table: "Vacations",
                keyColumn: "Id",
                keyValue: 2L);

            migrationBuilder.DeleteData(
                table: "Vacations",
                keyColumn: "Id",
                keyValue: 3L);
        }
    }
}
