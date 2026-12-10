using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables;

/// <inheritdoc />
public partial class Workshop_Changes_ : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(name: "FK_Workshop_Lookup_FKLocationId", schema: "Meetings", table: "Workshop");

        migrationBuilder.DropColumn(name: "DueDateHijri", schema: "Meetings", table: "Workshop");

        migrationBuilder.DropColumn(name: "IssueDateHijri", schema: "Meetings", table: "Workshop");

        migrationBuilder.RenameColumn(name: "GroupId", schema: "Meetings", table: "Workshop", newName: "FKGroupId");

        migrationBuilder.AlterColumn<double>(
            name: "NumberRegions",
            schema: "Meetings",
            table: "Workshop",
            type: "float",
            nullable: false,
            oldClrType: typeof(int),
            oldType: "int"
        );

        migrationBuilder.AlterColumn<string>(
            name: "NameEn",
            schema: "Meetings",
            table: "Workshop",
            type: "nvarchar(250)",
            maxLength: 250,
            nullable: false,
            defaultValue: "",
            oldClrType: typeof(string),
            oldType: "nvarchar(250)",
            oldMaxLength: 250,
            oldNullable: true
        );

        migrationBuilder.AlterColumn<string>(
            name: "NameAr",
            schema: "Meetings",
            table: "Workshop",
            type: "nvarchar(250)",
            maxLength: 250,
            nullable: false,
            defaultValue: "",
            oldClrType: typeof(string),
            oldType: "nvarchar(250)",
            oldMaxLength: 250,
            oldNullable: true
        );

        migrationBuilder.AlterColumn<double>(
            name: "AmountOfRentedArea",
            schema: "Meetings",
            table: "Workshop",
            type: "float",
            nullable: false,
            oldClrType: typeof(int),
            oldType: "int"
        );

        migrationBuilder.AddForeignKey(
            name: "FK_Workshop_CapabilitiesHeadquarter_FKLocationId",
            schema: "Meetings",
            table: "Workshop",
            column: "FKLocationId",
            principalSchema: "Accounts",
            principalTable: "CapabilitiesHeadquarter",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Workshop_CapabilitiesHeadquarter_FKLocationId",
            schema: "Meetings",
            table: "Workshop"
        );

        migrationBuilder.RenameColumn(name: "FKGroupId", schema: "Meetings", table: "Workshop", newName: "GroupId");

        migrationBuilder.AlterColumn<int>(
            name: "NumberRegions",
            schema: "Meetings",
            table: "Workshop",
            type: "int",
            nullable: false,
            oldClrType: typeof(double),
            oldType: "float"
        );

        migrationBuilder.AlterColumn<string>(
            name: "NameEn",
            schema: "Meetings",
            table: "Workshop",
            type: "nvarchar(250)",
            maxLength: 250,
            nullable: true,
            oldClrType: typeof(string),
            oldType: "nvarchar(250)",
            oldMaxLength: 250
        );

        migrationBuilder.AlterColumn<string>(
            name: "NameAr",
            schema: "Meetings",
            table: "Workshop",
            type: "nvarchar(250)",
            maxLength: 250,
            nullable: true,
            oldClrType: typeof(string),
            oldType: "nvarchar(250)",
            oldMaxLength: 250
        );

        migrationBuilder.AlterColumn<int>(
            name: "AmountOfRentedArea",
            schema: "Meetings",
            table: "Workshop",
            type: "int",
            nullable: false,
            oldClrType: typeof(double),
            oldType: "float"
        );

        migrationBuilder.AddColumn<DateTime>(
            name: "DueDateHijri",
            schema: "Meetings",
            table: "Workshop",
            type: "datetime2",
            nullable: false,
            defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
        );

        migrationBuilder.AddColumn<DateTime>(
            name: "IssueDateHijri",
            schema: "Meetings",
            table: "Workshop",
            type: "datetime2",
            nullable: false,
            defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
        );

        migrationBuilder.AddForeignKey(
            name: "FK_Workshop_Lookup_FKLocationId",
            schema: "Meetings",
            table: "Workshop",
            column: "FKLocationId",
            principalSchema: "Lookup",
            principalTable: "Lookup",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict
        );
    }
}
