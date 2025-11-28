using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PatientManagementSolution.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Patients",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    patientId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    patientName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    patientAge = table.Column<int>(type: "int", nullable: false),
                    patientGender = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    patientMobileNumber = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Patients", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Patients",
                columns: new[] { "Id", "patientAge", "patientGender", "patientId", "patientMobileNumber", "patientName" },
                values: new object[,]
                {
                    { 1, 35, "Female", "PAT001", "01712345678", "Sheuly Begum" },
                    { 2, 28, "Female", "PAT002", "01898765432", "Afroza Khanom" },
                    { 3, 45, "Male", "PAT003", "01945612378", "arefin Siddique" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Patients");
        }
    }
}
