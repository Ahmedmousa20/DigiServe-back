using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables;

/// <inheritdoc />
public partial class FixContactUsTableColumns : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_ContactUs_MessageType_MessageTypeId",
            schema: "Master",
            table: "ContactUs"
        );

        migrationBuilder.DropForeignKey(name: "FK_ContactUs_Status_StatusId", schema: "Master", table: "ContactUs");

        migrationBuilder.DropIndex(name: "IX_ContactUs_StatusId", schema: "Master", table: "ContactUs");

        migrationBuilder.DropColumn(name: "CommercialRegistrationNumber", schema: "Master", table: "ContactUs");

        migrationBuilder.DropColumn(name: "Email", schema: "Master", table: "ContactUs");

        migrationBuilder.DropColumn(name: "EstablishmentName", schema: "Master", table: "ContactUs");

        migrationBuilder.DropColumn(name: "MessageContent", schema: "Master", table: "ContactUs");

        migrationBuilder.DropColumn(name: "MessageTitle", schema: "Master", table: "ContactUs");

        migrationBuilder.DropColumn(name: "Name", schema: "Master", table: "ContactUs");

        migrationBuilder.DropColumn(name: "NationalId", schema: "Master", table: "ContactUs");

        migrationBuilder.DropColumn(name: "StatusId", schema: "Master", table: "ContactUs");

        migrationBuilder.DropColumn(name: "SubmittedAt", schema: "Master", table: "ContactUs");

        migrationBuilder.RenameColumn(
            name: "PhoneNumber",
            schema: "Master",
            table: "ContactUs",
            newName: "ContactReason"
        );

        migrationBuilder.RenameColumn(
            name: "MessageTypeId",
            schema: "Master",
            table: "ContactUs",
            newName: "FkLookupId"
        );

        migrationBuilder.RenameIndex(
            name: "IX_ContactUs_MessageTypeId",
            schema: "Master",
            table: "ContactUs",
            newName: "IX_ContactUs_FkLookupId"
        );

        migrationBuilder.AddForeignKey(
            name: "FK_ContactUs_Lookup_FkLookupId",
            schema: "Master",
            table: "ContactUs",
            column: "FkLookupId",
            principalSchema: "Lookup",
            principalTable: "Lookup",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(name: "FK_ContactUs_Lookup_FkLookupId", schema: "Master", table: "ContactUs");

        migrationBuilder.RenameColumn(
            name: "FkLookupId",
            schema: "Master",
            table: "ContactUs",
            newName: "MessageTypeId"
        );

        migrationBuilder.RenameColumn(
            name: "ContactReason",
            schema: "Master",
            table: "ContactUs",
            newName: "PhoneNumber"
        );

        migrationBuilder.RenameIndex(
            name: "IX_ContactUs_FkLookupId",
            schema: "Master",
            table: "ContactUs",
            newName: "IX_ContactUs_MessageTypeId"
        );

        migrationBuilder.AddColumn<string>(
            name: "CommercialRegistrationNumber",
            schema: "Master",
            table: "ContactUs",
            type: "nvarchar(20)",
            maxLength: 20,
            nullable: false,
            defaultValue: ""
        );

        migrationBuilder.AddColumn<string>(
            name: "Email",
            schema: "Master",
            table: "ContactUs",
            type: "nvarchar(50)",
            maxLength: 50,
            nullable: false,
            defaultValue: ""
        );

        migrationBuilder.AddColumn<string>(
            name: "EstablishmentName",
            schema: "Master",
            table: "ContactUs",
            type: "nvarchar(250)",
            maxLength: 250,
            nullable: false,
            defaultValue: ""
        );

        migrationBuilder.AddColumn<string>(
            name: "MessageContent",
            schema: "Master",
            table: "ContactUs",
            type: "nvarchar(max)",
            nullable: false,
            defaultValue: ""
        );

        migrationBuilder.AddColumn<string>(
            name: "MessageTitle",
            schema: "Master",
            table: "ContactUs",
            type: "nvarchar(500)",
            maxLength: 500,
            nullable: false,
            defaultValue: ""
        );

        migrationBuilder.AddColumn<string>(
            name: "Name",
            schema: "Master",
            table: "ContactUs",
            type: "nvarchar(250)",
            maxLength: 250,
            nullable: false,
            defaultValue: ""
        );

        migrationBuilder.AddColumn<string>(
            name: "NationalId",
            schema: "Master",
            table: "ContactUs",
            type: "nvarchar(20)",
            maxLength: 20,
            nullable: false,
            defaultValue: ""
        );

        migrationBuilder.AddColumn<int>(
            name: "StatusId",
            schema: "Master",
            table: "ContactUs",
            type: "int",
            nullable: true
        );

        migrationBuilder.AddColumn<DateTime>(
            name: "SubmittedAt",
            schema: "Master",
            table: "ContactUs",
            type: "datetime2",
            nullable: false,
            defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
        );

        migrationBuilder.CreateIndex(
            name: "IX_ContactUs_StatusId",
            schema: "Master",
            table: "ContactUs",
            column: "StatusId"
        );

        migrationBuilder.AddForeignKey(
            name: "FK_ContactUs_MessageType_MessageTypeId",
            schema: "Master",
            table: "ContactUs",
            column: "MessageTypeId",
            principalSchema: "Lookup",
            principalTable: "MessageType",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade
        );

        migrationBuilder.AddForeignKey(
            name: "FK_ContactUs_Status_StatusId",
            schema: "Master",
            table: "ContactUs",
            column: "StatusId",
            principalSchema: "Lookup",
            principalTable: "Status",
            principalColumn: "Id"
        );
    }
}
