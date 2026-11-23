using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProctoringApp.API.Migrations
{
    /// <inheritdoc />
    public partial class AddExamProctoringConfigAndQuestionImage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImageUrl",
                table: "Questions",
                type: "varchar(500)",
                maxLength: 500,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<int>(
                name: "MaxViolations",
                table: "Exams",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "RequireAiProctoring",
                table: "Exams",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImageUrl",
                table: "Questions");

            migrationBuilder.DropColumn(
                name: "MaxViolations",
                table: "Exams");

            migrationBuilder.DropColumn(
                name: "RequireAiProctoring",
                table: "Exams");
        }
    }
}
