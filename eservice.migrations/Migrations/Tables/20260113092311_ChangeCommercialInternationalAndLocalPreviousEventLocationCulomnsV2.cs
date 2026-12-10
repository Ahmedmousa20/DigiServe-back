using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class ChangeCommercialInternationalAndLocalPreviousEventLocationCulomnsV2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "InternationalVersionNumber",
                schema: "Exhibition",
                table: "CommercialLocalPreviousEventLocation",
                newName: "LocalVersionNumber");

            migrationBuilder.RenameColumn(
                name: "InternationalEventDateHijri",
                schema: "Exhibition",
                table: "CommercialLocalPreviousEventLocation",
                newName: "LocalEventDateHijri");

            migrationBuilder.RenameColumn(
                name: "InternationalEventDateGregorian",
                schema: "Exhibition",
                table: "CommercialLocalPreviousEventLocation",
                newName: "LocalEventDateGregorian");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "LocalVersionNumber",
                schema: "Exhibition",
                table: "CommercialLocalPreviousEventLocation",
                newName: "InternationalVersionNumber");

            migrationBuilder.RenameColumn(
                name: "LocalEventDateHijri",
                schema: "Exhibition",
                table: "CommercialLocalPreviousEventLocation",
                newName: "InternationalEventDateHijri");

            migrationBuilder.RenameColumn(
                name: "LocalEventDateGregorian",
                schema: "Exhibition",
                table: "CommercialLocalPreviousEventLocation",
                newName: "InternationalEventDateGregorian");
        }
    }
}
