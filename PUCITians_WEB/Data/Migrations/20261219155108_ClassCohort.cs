using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PUCITians_WEB.Data.Migrations
{
    /// <inheritdoc />
    public partial class ClassCohort : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Batch",
                table: "CourseClasses",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Program",
                table: "CourseClasses",
                type: "TEXT",
                maxLength: 8,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Section",
                table: "CourseClasses",
                type: "TEXT",
                maxLength: 1,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Batch",
                table: "CourseClasses");

            migrationBuilder.DropColumn(
                name: "Program",
                table: "CourseClasses");

            migrationBuilder.DropColumn(
                name: "Section",
                table: "CourseClasses");
        }
    }
}
