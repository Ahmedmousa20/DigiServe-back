using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables;

/// <inheritdoc />
public partial class changeTradeToCommercial : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_CommercialInternationalPreviousEventLocation_Commercial_FKTradeId",
            schema: "Exhibition",
            table: "CommercialInternationalPreviousEventLocation"
        );

        migrationBuilder.DropForeignKey(
            name: "FK_CommercialLocalPreviousEventLocation_Commercial_FKTradeId",
            schema: "Exhibition",
            table: "CommercialLocalPreviousEventLocation"
        );

        migrationBuilder.DropColumn(name: "DueDateGregorian", schema: "Meetings", table: "Lecture_New");

        migrationBuilder.DropColumn(name: "DueDateHijri", schema: "Meetings", table: "Lecture_New");

        migrationBuilder.DropColumn(name: "IssueDateHijri", schema: "Meetings", table: "Lecture_New");

        migrationBuilder.RenameColumn(
            name: "IssueDateGregorian",
            schema: "Meetings",
            table: "Lecture_New",
            newName: "LectureDate"
        );

        migrationBuilder.RenameColumn(
            name: "FKTradeId",
            schema: "Exhibition",
            table: "CommercialLocalPreviousEventLocation",
            newName: "FKCommercialId"
        );

        migrationBuilder.RenameIndex(
            name: "IX_CommercialLocalPreviousEventLocation_FKTradeId",
            schema: "Exhibition",
            table: "CommercialLocalPreviousEventLocation",
            newName: "IX_CommercialLocalPreviousEventLocation_FKCommercialId"
        );

        migrationBuilder.RenameColumn(
            name: "FKTradeId",
            schema: "Exhibition",
            table: "CommercialInternationalPreviousEventLocation",
            newName: "FKCommercialId"
        );

        migrationBuilder.RenameIndex(
            name: "IX_CommercialInternationalPreviousEventLocation_FKTradeId",
            schema: "Exhibition",
            table: "CommercialInternationalPreviousEventLocation",
            newName: "IX_CommercialInternationalPreviousEventLocation_FKCommercialId"
        );

        migrationBuilder.AddForeignKey(
            name: "FK_CommercialInternationalPreviousEventLocation_Commercial_FKCommercialId",
            schema: "Exhibition",
            table: "CommercialInternationalPreviousEventLocation",
            column: "FKCommercialId",
            principalSchema: "Exhibition",
            principalTable: "Commercial",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade
        );

        migrationBuilder.AddForeignKey(
            name: "FK_CommercialLocalPreviousEventLocation_Commercial_FKCommercialId",
            schema: "Exhibition",
            table: "CommercialLocalPreviousEventLocation",
            column: "FKCommercialId",
            principalSchema: "Exhibition",
            principalTable: "Commercial",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_CommercialInternationalPreviousEventLocation_Commercial_FKCommercialId",
            schema: "Exhibition",
            table: "CommercialInternationalPreviousEventLocation"
        );

        migrationBuilder.DropForeignKey(
            name: "FK_CommercialLocalPreviousEventLocation_Commercial_FKCommercialId",
            schema: "Exhibition",
            table: "CommercialLocalPreviousEventLocation"
        );

        migrationBuilder.RenameColumn(
            name: "LectureDate",
            schema: "Meetings",
            table: "Lecture_New",
            newName: "IssueDateGregorian"
        );

        migrationBuilder.RenameColumn(
            name: "FKCommercialId",
            schema: "Exhibition",
            table: "CommercialLocalPreviousEventLocation",
            newName: "FKTradeId"
        );

        migrationBuilder.RenameIndex(
            name: "IX_CommercialLocalPreviousEventLocation_FKCommercialId",
            schema: "Exhibition",
            table: "CommercialLocalPreviousEventLocation",
            newName: "IX_CommercialLocalPreviousEventLocation_FKTradeId"
        );

        migrationBuilder.RenameColumn(
            name: "FKCommercialId",
            schema: "Exhibition",
            table: "CommercialInternationalPreviousEventLocation",
            newName: "FKTradeId"
        );

        migrationBuilder.RenameIndex(
            name: "IX_CommercialInternationalPreviousEventLocation_FKCommercialId",
            schema: "Exhibition",
            table: "CommercialInternationalPreviousEventLocation",
            newName: "IX_CommercialInternationalPreviousEventLocation_FKTradeId"
        );

        migrationBuilder.AddColumn<DateTime>(
            name: "DueDateGregorian",
            schema: "Meetings",
            table: "Lecture_New",
            type: "datetime2",
            nullable: false,
            defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
        );

        migrationBuilder.AddColumn<string>(
            name: "DueDateHijri",
            schema: "Meetings",
            table: "Lecture_New",
            type: "nvarchar(max)",
            nullable: false,
            defaultValue: ""
        );

        migrationBuilder.AddColumn<string>(
            name: "IssueDateHijri",
            schema: "Meetings",
            table: "Lecture_New",
            type: "nvarchar(max)",
            nullable: false,
            defaultValue: ""
        );

        migrationBuilder.AddForeignKey(
            name: "FK_CommercialInternationalPreviousEventLocation_Commercial_FKTradeId",
            schema: "Exhibition",
            table: "CommercialInternationalPreviousEventLocation",
            column: "FKTradeId",
            principalSchema: "Exhibition",
            principalTable: "Commercial",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade
        );

        migrationBuilder.AddForeignKey(
            name: "FK_CommercialLocalPreviousEventLocation_Commercial_FKTradeId",
            schema: "Exhibition",
            table: "CommercialLocalPreviousEventLocation",
            column: "FKTradeId",
            principalSchema: "Exhibition",
            principalTable: "Commercial",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade
        );
    }
}
