using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables;

/// <inheritdoc />
public partial class makeDatesNullableForConsumptiveAndAddTotalDays : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<string>(
            name: "IssueDateHijri",
            schema: "Exhibition",
            table: "Consumptive",
            type: "nvarchar(max)",
            nullable: true,
            oldClrType: typeof(string),
            oldType: "nvarchar(max)"
        );

        migrationBuilder.AlterColumn<DateTime>(
            name: "IssueDateGregorian",
            schema: "Exhibition",
            table: "Consumptive",
            type: "datetime2",
            nullable: true,
            oldClrType: typeof(DateTime),
            oldType: "datetime2"
        );

        migrationBuilder.AlterColumn<string>(
            name: "DueDateHijri",
            schema: "Exhibition",
            table: "Consumptive",
            type: "nvarchar(max)",
            nullable: true,
            oldClrType: typeof(string),
            oldType: "nvarchar(max)"
        );

        migrationBuilder.AlterColumn<DateTime>(
            name: "DueDateGregorian",
            schema: "Exhibition",
            table: "Consumptive",
            type: "datetime2",
            nullable: true,
            oldClrType: typeof(DateTime),
            oldType: "datetime2"
        );

        migrationBuilder.AddColumn<int>(
            name: "TotalDays",
            schema: "Exhibition",
            table: "Consumptive",
            type: "int",
            nullable: true
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(name: "TotalDays", schema: "Exhibition", table: "Consumptive");

        migrationBuilder.AlterColumn<string>(
            name: "IssueDateHijri",
            schema: "Exhibition",
            table: "Consumptive",
            type: "nvarchar(max)",
            nullable: false,
            defaultValue: "",
            oldClrType: typeof(string),
            oldType: "nvarchar(max)",
            oldNullable: true
        );

        migrationBuilder.AlterColumn<DateTime>(
            name: "IssueDateGregorian",
            schema: "Exhibition",
            table: "Consumptive",
            type: "datetime2",
            nullable: false,
            defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
            oldClrType: typeof(DateTime),
            oldType: "datetime2",
            oldNullable: true
        );

        migrationBuilder.AlterColumn<string>(
            name: "DueDateHijri",
            schema: "Exhibition",
            table: "Consumptive",
            type: "nvarchar(max)",
            nullable: false,
            defaultValue: "",
            oldClrType: typeof(string),
            oldType: "nvarchar(max)",
            oldNullable: true
        );

        migrationBuilder.AlterColumn<DateTime>(
            name: "DueDateGregorian",
            schema: "Exhibition",
            table: "Consumptive",
            type: "datetime2",
            nullable: false,
            defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
            oldClrType: typeof(DateTime),
            oldType: "datetime2",
            oldNullable: true
        );
    }
}
