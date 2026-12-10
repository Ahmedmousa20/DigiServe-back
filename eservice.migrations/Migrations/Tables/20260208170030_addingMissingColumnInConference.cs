using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class addingMissingColumnInConference : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TopicDescription",
                schema: "Summit",
                table: "Seminar_New",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TopicDescription",
                schema: "Summit",
                table: "Forum_New",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TopicDescription",
                schema: "Summit",
                table: "Conference_New",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TopicDescription",
                schema: "Summit",
                table: "ConcourseConsumptive_New",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TopicDescription",
                schema: "Summit",
                table: "ConcourseCommercial_New",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TopicDescription",
                schema: "Summit",
                table: "Seminar_New");

            migrationBuilder.DropColumn(
                name: "TopicDescription",
                schema: "Summit",
                table: "Forum_New");

            migrationBuilder.DropColumn(
                name: "TopicDescription",
                schema: "Summit",
                table: "Conference_New");

            migrationBuilder.DropColumn(
                name: "TopicDescription",
                schema: "Summit",
                table: "ConcourseConsumptive_New");

            migrationBuilder.DropColumn(
                name: "TopicDescription",
                schema: "Summit",
                table: "ConcourseCommercial_New");
        }
    }
}
