using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.tables
{
    /// <inheritdoc />
    public partial class makeAddedToElectronicPortalCalendarOptionalForAllServices : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<bool>(
                name: "AddedToElectronicPortalCalendar",
                schema: "Summit",
                table: "Seminar_New",
                type: "bit",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<bool>(
                name: "AddedToElectronicPortalCalendar",
                schema: "Exhibition",
                table: "Informative",
                type: "bit",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<bool>(
                name: "AddedToElectronicPortalCalendar",
                schema: "Summit",
                table: "Forum_New",
                type: "bit",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<bool>(
                name: "AddedToElectronicPortalCalendar",
                schema: "Exhibition",
                table: "Consumptive",
                type: "bit",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<bool>(
                name: "AddedToElectronicPortalCalendar",
                schema: "Summit",
                table: "Conference_New",
                type: "bit",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<bool>(
                name: "AddedToElectronicPortalCalendar",
                schema: "Exhibition",
                table: "Commercial",
                type: "bit",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<bool>(
                name: "AddedToElectronicPortalCalendar",
                schema: "Summit",
                table: "AccompanyingConsumptive_New",
                type: "bit",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<bool>(
                name: "AddedToElectronicPortalCalendar",
                schema: "Summit",
                table: "AccompanyingCommercial_New",
                type: "bit",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<bool>(
                name: "AddedToElectronicPortalCalendar",
                schema: "Summit",
                table: "Seminar_New",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "AddedToElectronicPortalCalendar",
                schema: "Exhibition",
                table: "Informative",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "AddedToElectronicPortalCalendar",
                schema: "Summit",
                table: "Forum_New",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "AddedToElectronicPortalCalendar",
                schema: "Exhibition",
                table: "Consumptive",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "AddedToElectronicPortalCalendar",
                schema: "Summit",
                table: "Conference_New",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "AddedToElectronicPortalCalendar",
                schema: "Exhibition",
                table: "Commercial",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "AddedToElectronicPortalCalendar",
                schema: "Summit",
                table: "AccompanyingConsumptive_New",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "AddedToElectronicPortalCalendar",
                schema: "Summit",
                table: "AccompanyingCommercial_New",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldNullable: true);
        }
    }
}
