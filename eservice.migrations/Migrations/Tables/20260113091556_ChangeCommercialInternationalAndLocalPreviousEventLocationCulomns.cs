using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class ChangeCommercialInternationalAndLocalPreviousEventLocationCulomns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "VersionNumber",
                schema: "Exhibition",
                table: "CommercialLocalPreviousEventLocation",
                newName: "InternationalVersionNumber");

            migrationBuilder.RenameColumn(
                name: "EventDateHijri",
                schema: "Exhibition",
                table: "CommercialLocalPreviousEventLocation",
                newName: "InternationalEventDateHijri");

            migrationBuilder.RenameColumn(
                name: "EventDateGregorian",
                schema: "Exhibition",
                table: "CommercialLocalPreviousEventLocation",
                newName: "InternationalEventDateGregorian");

            migrationBuilder.RenameColumn(
                name: "VersionNumber",
                schema: "Exhibition",
                table: "CommercialInternationalPreviousEventLocation",
                newName: "InternationalVersionNumber");

            migrationBuilder.RenameColumn(
                name: "EventDateHijri",
                schema: "Exhibition",
                table: "CommercialInternationalPreviousEventLocation",
                newName: "InternationalEventDateHijri");

            migrationBuilder.RenameColumn(
                name: "EventDateGregorian",
                schema: "Exhibition",
                table: "CommercialInternationalPreviousEventLocation",
                newName: "InternationalEventDateGregorian");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "InternationalVersionNumber",
                schema: "Exhibition",
                table: "CommercialLocalPreviousEventLocation",
                newName: "VersionNumber");

            migrationBuilder.RenameColumn(
                name: "InternationalEventDateHijri",
                schema: "Exhibition",
                table: "CommercialLocalPreviousEventLocation",
                newName: "EventDateHijri");

            migrationBuilder.RenameColumn(
                name: "InternationalEventDateGregorian",
                schema: "Exhibition",
                table: "CommercialLocalPreviousEventLocation",
                newName: "EventDateGregorian");

            migrationBuilder.RenameColumn(
                name: "InternationalVersionNumber",
                schema: "Exhibition",
                table: "CommercialInternationalPreviousEventLocation",
                newName: "VersionNumber");

            migrationBuilder.RenameColumn(
                name: "InternationalEventDateHijri",
                schema: "Exhibition",
                table: "CommercialInternationalPreviousEventLocation",
                newName: "EventDateHijri");

            migrationBuilder.RenameColumn(
                name: "InternationalEventDateGregorian",
                schema: "Exhibition",
                table: "CommercialInternationalPreviousEventLocation",
                newName: "EventDateGregorian");
        }
    }
}
