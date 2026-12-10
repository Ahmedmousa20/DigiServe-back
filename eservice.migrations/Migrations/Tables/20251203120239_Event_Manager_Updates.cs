using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables;

/// <inheritdoc />
public partial class Event_Manager_Updates : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(
            name: "NameAr",
            schema: "Services",
            table: "EventManager",
            newName: "FullNameEn"
        );

        migrationBuilder.AddColumn<string>(
            name: "FullNameAr",
            schema: "Services",
            table: "EventManager",
            type: "nvarchar(250)",
            maxLength: 250,
            nullable: false,
            defaultValue: ""
        );

        migrationBuilder.AddColumn<int>(
            name: "EntityTypeId",
            schema: "Services",
            table: "ApplicationInboxRequest",
            type: "int",
            nullable: false,
            defaultValue: 0
        );

        migrationBuilder.AddColumn<bool>(
            name: "Visible",
            schema: "Services",
            table: "ApplicationInboxRequest",
            type: "bit",
            nullable: false,
            defaultValue: false
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(name: "FullNameAr", schema: "Services", table: "EventManager");

        migrationBuilder.DropColumn(name: "EntityTypeId", schema: "Services", table: "ApplicationInboxRequest");

        migrationBuilder.DropColumn(name: "Visible", schema: "Services", table: "ApplicationInboxRequest");

        migrationBuilder.RenameColumn(
            name: "FullNameEn",
            schema: "Services",
            table: "EventManager",
            newName: "NameAr"
        );
    }
}
