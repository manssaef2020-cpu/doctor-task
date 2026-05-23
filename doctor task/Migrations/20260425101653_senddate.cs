using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace doctor_task.Migrations
{
    /// <inheritdoc />
    public partial class senddate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Doctor",
                columns: new[] { "Id", "ImageUrl", "Name", "Specialization" },
                values: new object[,]
                {
                    { 1, "doctor1", "Dr. John Smith", "Cardiology" },
                    { 2, "doctor2", "Dr. Emily Johnson", "Dermatology" },
                    { 3, "doctor3", "Dr. Michael Brown", "Pediatrics" },
                    { 4, "doctor4", "Dr. Sarah Davis", "Orthopedics" },
                    { 5, "doctor5", "Dr. David Wilson", "Neurology" },
                    { 6, "doctor6", "Dr. Lisa Taylor", "Gastroenterology" }
                });

            migrationBuilder.InsertData(
                table: "Schedule",
                columns: new[] { "Id", "DoctorId", "EndTime", "StartTime" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2024, 6, 1, 17, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 6, 1, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, 2, new DateTime(2024, 6, 2, 17, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 6, 2, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, 3, new DateTime(2024, 6, 3, 17, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 6, 3, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 4, 4, new DateTime(2024, 6, 4, 17, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 6, 4, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 5, 1, new DateTime(2024, 6, 5, 17, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 6, 5, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 6, 2, new DateTime(2024, 6, 6, 17, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 6, 6, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 7, 3, new DateTime(2024, 6, 7, 17, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 6, 7, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 8, 4, new DateTime(2024, 6, 8, 17, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 6, 8, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 9, 5, new DateTime(2024, 6, 9, 17, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 6, 9, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 10, 6, new DateTime(2024, 6, 10, 17, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 6, 10, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 11, 1, new DateTime(2024, 6, 11, 17, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 6, 11, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 12, 2, new DateTime(2024, 6, 12, 17, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 6, 12, 9, 0, 0, 0, DateTimeKind.Unspecified) }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Schedule",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Schedule",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Schedule",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Schedule",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Schedule",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Schedule",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Schedule",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Schedule",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Schedule",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Schedule",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Schedule",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Schedule",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Doctor",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Doctor",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Doctor",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Doctor",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Doctor",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Doctor",
                keyColumn: "Id",
                keyValue: 6);
        }
    }
}
