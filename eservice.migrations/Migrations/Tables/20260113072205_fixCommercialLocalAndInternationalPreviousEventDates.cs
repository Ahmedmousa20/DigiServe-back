using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables;

/// <inheritdoc />
public partial class fixCommercialLocalAndInternationalPreviousEventDates : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(
            name: "EventDate",
            schema: "Exhibition",
            table: "CommercialLocalPreviousEventLocation",
            newName: "EventDateHijri"
        );

        migrationBuilder.RenameColumn(
            name: "EventDate",
            schema: "Exhibition",
            table: "CommercialInternationalPreviousEventLocation",
            newName: "EventDateHijri"
        );

        migrationBuilder.AddColumn<DateTime>(
            name: "EventDateGregorian",
            schema: "Exhibition",
            table: "CommercialLocalPreviousEventLocation",
            type: "datetime2",
            nullable: false,
            defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
        );

        migrationBuilder.AddColumn<DateTime>(
            name: "EventDateGregorian",
            schema: "Exhibition",
            table: "CommercialInternationalPreviousEventLocation",
            type: "datetime2",
            nullable: false,
            defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "EventDateGregorian",
            schema: "Exhibition",
            table: "CommercialLocalPreviousEventLocation"
        );

        migrationBuilder.DropColumn(
            name: "EventDateGregorian",
            schema: "Exhibition",
            table: "CommercialInternationalPreviousEventLocation"
        );

        migrationBuilder.RenameColumn(
            name: "EventDateHijri",
            schema: "Exhibition",
            table: "CommercialLocalPreviousEventLocation",
            newName: "EventDate"
        );

        migrationBuilder.RenameColumn(
            name: "EventDateHijri",
            schema: "Exhibition",
            table: "CommercialInternationalPreviousEventLocation",
            newName: "EventDate"
        );
    }
}
