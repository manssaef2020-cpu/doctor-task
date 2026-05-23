using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace doctor_task.Migrations
{
    /// <inheritdoc />
    public partial class senddate2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Doctor",
                keyColumn: "Id",
                keyValue: 1,
                column: "ImageUrl",
                value: "doctor1.jpg");

            migrationBuilder.UpdateData(
                table: "Doctor",
                keyColumn: "Id",
                keyValue: 2,
                column: "ImageUrl",
                value: "doctor2.jpg");

            migrationBuilder.UpdateData(
                table: "Doctor",
                keyColumn: "Id",
                keyValue: 3,
                column: "ImageUrl",
                value: "doctor3.jpg");

            migrationBuilder.UpdateData(
                table: "Doctor",
                keyColumn: "Id",
                keyValue: 4,
                column: "ImageUrl",
                value: "doctor4.jpg");

            migrationBuilder.UpdateData(
                table: "Doctor",
                keyColumn: "Id",
                keyValue: 5,
                column: "ImageUrl",
                value: "doctor5.jpg");

            migrationBuilder.UpdateData(
                table: "Doctor",
                keyColumn: "Id",
                keyValue: 6,
                column: "ImageUrl",
                value: "doctor6.jpg");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Doctor",
                keyColumn: "Id",
                keyValue: 1,
                column: "ImageUrl",
                value: "doctor1");

            migrationBuilder.UpdateData(
                table: "Doctor",
                keyColumn: "Id",
                keyValue: 2,
                column: "ImageUrl",
                value: "doctor2");

            migrationBuilder.UpdateData(
                table: "Doctor",
                keyColumn: "Id",
                keyValue: 3,
                column: "ImageUrl",
                value: "doctor3");

            migrationBuilder.UpdateData(
                table: "Doctor",
                keyColumn: "Id",
                keyValue: 4,
                column: "ImageUrl",
                value: "doctor4");

            migrationBuilder.UpdateData(
                table: "Doctor",
                keyColumn: "Id",
                keyValue: 5,
                column: "ImageUrl",
                value: "doctor5");

            migrationBuilder.UpdateData(
                table: "Doctor",
                keyColumn: "Id",
                keyValue: 6,
                column: "ImageUrl",
                value: "doctor6");
        }
    }
}
