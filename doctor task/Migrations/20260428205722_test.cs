using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace doctor_task.Migrations
{
    /// <inheritdoc />
    public partial class test : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Appointment_Doctor_DoctorId",
                table: "Appointment");

            migrationBuilder.DropForeignKey(
                name: "FK_Schedule_Doctor_DoctorId",
                table: "Schedule");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Doctor",
                table: "Doctor");

            migrationBuilder.RenameTable(
                name: "Doctor",
                newName: "Doctoras");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Doctoras",
                table: "Doctoras",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Appointment_Doctoras_DoctorId",
                table: "Appointment",
                column: "DoctorId",
                principalTable: "Doctoras",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Schedule_Doctoras_DoctorId",
                table: "Schedule",
                column: "DoctorId",
                principalTable: "Doctoras",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Appointment_Doctoras_DoctorId",
                table: "Appointment");

            migrationBuilder.DropForeignKey(
                name: "FK_Schedule_Doctoras_DoctorId",
                table: "Schedule");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Doctoras",
                table: "Doctoras");

            migrationBuilder.RenameTable(
                name: "Doctoras",
                newName: "Doctor");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Doctor",
                table: "Doctor",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Appointment_Doctor_DoctorId",
                table: "Appointment",
                column: "DoctorId",
                principalTable: "Doctor",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Schedule_Doctor_DoctorId",
                table: "Schedule",
                column: "DoctorId",
                principalTable: "Doctor",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
