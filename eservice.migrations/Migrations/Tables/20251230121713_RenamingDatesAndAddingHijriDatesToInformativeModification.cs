using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class RenamingDatesAndAddingHijriDatesToInformativeModification : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "IssueDate",
                schema: "Exhibition",
                table: "InformativeModification",
                newName: "IssueDateGregorian");

            migrationBuilder.RenameColumn(
                name: "DueDate",
                schema: "Exhibition",
                table: "InformativeModification",
                newName: "DueDateGregorian");

            migrationBuilder.AddColumn<string>(
                name: "DueDateHijri",
                schema: "Exhibition",
                table: "InformativeModification",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "IssueDateHijri",
                schema: "Exhibition",
                table: "InformativeModification",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DueDateHijri",
                schema: "Exhibition",
                table: "InformativeModification");

            migrationBuilder.DropColumn(
                name: "IssueDateHijri",
                schema: "Exhibition",
                table: "InformativeModification");

            migrationBuilder.RenameColumn(
                name: "IssueDateGregorian",
                schema: "Exhibition",
                table: "InformativeModification",
                newName: "IssueDate");

            migrationBuilder.RenameColumn(
                name: "DueDateGregorian",
                schema: "Exhibition",
                table: "InformativeModification",
                newName: "DueDate");
        }
    }
}
