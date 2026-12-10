using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables;

/// <inheritdoc />
public partial class Modification_Updates : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Conference_New_Lookup_FKCityId",
            schema: "Meetings",
            table: "Conference_New"
        );

        migrationBuilder.DropForeignKey(
            name: "FK_Workshop_Modification_Lookup_FKCityId",
            schema: "Meetings",
            table: "Workshop_Modification"
        );

        migrationBuilder.DropForeignKey(
            name: "FK_Workshop_New_Lookup_FKCityId",
            schema: "Meetings",
            table: "Workshop_New"
        );

        migrationBuilder.DropColumn(name: "BokkEventLocationDocId", schema: "Meetings", table: "Workshop_Modification");

        migrationBuilder.DropColumn(name: "CityName", schema: "Meetings", table: "Workshop_Modification");

        migrationBuilder.DropColumn(name: "EmpInternalNote", schema: "Meetings", table: "Workshop_Modification");

        migrationBuilder.DropColumn(name: "EventLayoutDocId", schema: "Meetings", table: "Workshop_Modification");

        migrationBuilder.DropColumn(name: "ExternalNote", schema: "Meetings", table: "Workshop_Modification");

        migrationBuilder.DropColumn(name: "GenManInternalNote", schema: "Meetings", table: "Workshop_Modification");

        migrationBuilder.DropColumn(name: "ManInternalNote", schema: "Meetings", table: "Workshop_Modification");

        migrationBuilder.DropColumn(name: "MunicipalLicenseDocId", schema: "Meetings", table: "Workshop_Modification");

        migrationBuilder.DropColumn(name: "ProductOwnershipDocId", schema: "Meetings", table: "Workshop_Modification");

        migrationBuilder.DropColumn(name: "RegionName", schema: "Meetings", table: "Workshop_Modification");

        migrationBuilder.RenameColumn(
            name: "WorkplanDocId",
            schema: "Meetings",
            table: "Workshop_Modification",
            newName: "BookingAttachmentDocId"
        );

        migrationBuilder.RenameColumn(
            name: "IssueDate",
            schema: "Services",
            table: "ApplicationInboxRequest",
            newName: "IssueDateGregorian"
        );

        migrationBuilder.RenameColumn(
            name: "DueDate",
            schema: "Services",
            table: "ApplicationInboxRequest",
            newName: "DueDateGregorian"
        );

        migrationBuilder.AddColumn<string>(
            name: "DueDateHijri",
            schema: "Meetings",
            table: "Workshop_New",
            type: "nvarchar(max)",
            nullable: false,
            defaultValue: ""
        );

        migrationBuilder.AddColumn<string>(
            name: "IssueDateHijri",
            schema: "Meetings",
            table: "Workshop_New",
            type: "nvarchar(max)",
            nullable: false,
            defaultValue: ""
        );

        migrationBuilder.AlterColumn<double>(
            name: "NumberRegions",
            schema: "Meetings",
            table: "Workshop_Modification",
            type: "float",
            nullable: false,
            defaultValue: 0.0,
            oldClrType: typeof(double),
            oldType: "float",
            oldNullable: true
        );

        migrationBuilder.AlterColumn<TimeOnly>(
            name: "IssueAppointment",
            schema: "Meetings",
            table: "Workshop_Modification",
            type: "time",
            nullable: true,
            oldClrType: typeof(DateTime),
            oldType: "datetime2",
            oldNullable: true
        );

        migrationBuilder.AlterColumn<TimeOnly>(
            name: "DueAppointment",
            schema: "Meetings",
            table: "Workshop_Modification",
            type: "time",
            nullable: true,
            oldClrType: typeof(DateTime),
            oldType: "datetime2",
            oldNullable: true
        );

        migrationBuilder.AddColumn<string>(
            name: "DueDateHijri",
            schema: "Meetings",
            table: "Workshop_Modification",
            type: "nvarchar(max)",
            nullable: false,
            defaultValue: ""
        );

        migrationBuilder.AddColumn<string>(
            name: "IssueDateHijri",
            schema: "Meetings",
            table: "Workshop_Modification",
            type: "nvarchar(max)",
            nullable: false,
            defaultValue: ""
        );

        migrationBuilder.AddColumn<string>(
            name: "DueDateHijri",
            schema: "Meetings",
            table: "Conference_New",
            type: "nvarchar(max)",
            nullable: false,
            defaultValue: ""
        );

        migrationBuilder.AddColumn<string>(
            name: "IssueDateHijri",
            schema: "Meetings",
            table: "Conference_New",
            type: "nvarchar(max)",
            nullable: false,
            defaultValue: ""
        );

        migrationBuilder.AddColumn<TimeOnly>(
            name: "DueAppointment",
            schema: "Services",
            table: "ApplicationInboxRequest",
            type: "time",
            nullable: true
        );

        migrationBuilder.AddColumn<string>(
            name: "DueDateHijri",
            schema: "Services",
            table: "ApplicationInboxRequest",
            type: "nvarchar(max)",
            nullable: true
        );

        migrationBuilder.AddColumn<TimeOnly>(
            name: "IssueAppointment",
            schema: "Services",
            table: "ApplicationInboxRequest",
            type: "time",
            nullable: true
        );

        migrationBuilder.AddColumn<string>(
            name: "IssueDateHijri",
            schema: "Services",
            table: "ApplicationInboxRequest",
            type: "nvarchar(max)",
            nullable: true
        );

        migrationBuilder.AddForeignKey(
            name: "FK_Conference_New_SubLookup_FKCityId",
            schema: "Meetings",
            table: "Conference_New",
            column: "FKCityId",
            principalSchema: "Lookup",
            principalTable: "SubLookup",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict
        );

        migrationBuilder.AddForeignKey(
            name: "FK_Workshop_Modification_SubLookup_FKCityId",
            schema: "Meetings",
            table: "Workshop_Modification",
            column: "FKCityId",
            principalSchema: "Lookup",
            principalTable: "SubLookup",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict
        );

        migrationBuilder.AddForeignKey(
            name: "FK_Workshop_New_SubLookup_FKCityId",
            schema: "Meetings",
            table: "Workshop_New",
            column: "FKCityId",
            principalSchema: "Lookup",
            principalTable: "SubLookup",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Conference_New_SubLookup_FKCityId",
            schema: "Meetings",
            table: "Conference_New"
        );

        migrationBuilder.DropForeignKey(
            name: "FK_Workshop_Modification_SubLookup_FKCityId",
            schema: "Meetings",
            table: "Workshop_Modification"
        );

        migrationBuilder.DropForeignKey(
            name: "FK_Workshop_New_SubLookup_FKCityId",
            schema: "Meetings",
            table: "Workshop_New"
        );

        migrationBuilder.DropColumn(name: "DueDateHijri", schema: "Meetings", table: "Workshop_New");

        migrationBuilder.DropColumn(name: "IssueDateHijri", schema: "Meetings", table: "Workshop_New");

        migrationBuilder.DropColumn(name: "DueDateHijri", schema: "Meetings", table: "Workshop_Modification");

        migrationBuilder.DropColumn(name: "IssueDateHijri", schema: "Meetings", table: "Workshop_Modification");

        migrationBuilder.DropColumn(name: "DueDateHijri", schema: "Meetings", table: "Conference_New");

        migrationBuilder.DropColumn(name: "IssueDateHijri", schema: "Meetings", table: "Conference_New");

        migrationBuilder.DropColumn(name: "DueAppointment", schema: "Services", table: "ApplicationInboxRequest");

        migrationBuilder.DropColumn(name: "DueDateHijri", schema: "Services", table: "ApplicationInboxRequest");

        migrationBuilder.DropColumn(name: "IssueAppointment", schema: "Services", table: "ApplicationInboxRequest");

        migrationBuilder.DropColumn(name: "IssueDateHijri", schema: "Services", table: "ApplicationInboxRequest");

        migrationBuilder.RenameColumn(
            name: "BookingAttachmentDocId",
            schema: "Meetings",
            table: "Workshop_Modification",
            newName: "WorkplanDocId"
        );

        migrationBuilder.RenameColumn(
            name: "IssueDateGregorian",
            schema: "Services",
            table: "ApplicationInboxRequest",
            newName: "IssueDate"
        );

        migrationBuilder.RenameColumn(
            name: "DueDateGregorian",
            schema: "Services",
            table: "ApplicationInboxRequest",
            newName: "DueDate"
        );

        migrationBuilder.AlterColumn<double>(
            name: "NumberRegions",
            schema: "Meetings",
            table: "Workshop_Modification",
            type: "float",
            nullable: true,
            oldClrType: typeof(double),
            oldType: "float"
        );

        migrationBuilder.AlterColumn<DateTime>(
            name: "IssueAppointment",
            schema: "Meetings",
            table: "Workshop_Modification",
            type: "datetime2",
            nullable: true,
            oldClrType: typeof(TimeOnly),
            oldType: "time",
            oldNullable: true
        );

        migrationBuilder.AlterColumn<DateTime>(
            name: "DueAppointment",
            schema: "Meetings",
            table: "Workshop_Modification",
            type: "datetime2",
            nullable: true,
            oldClrType: typeof(TimeOnly),
            oldType: "time",
            oldNullable: true
        );

        migrationBuilder.AddColumn<string>(
            name: "BokkEventLocationDocId",
            schema: "Meetings",
            table: "Workshop_Modification",
            type: "nvarchar(max)",
            nullable: true
        );

        migrationBuilder.AddColumn<string>(
            name: "CityName",
            schema: "Meetings",
            table: "Workshop_Modification",
            type: "nvarchar(max)",
            nullable: true
        );

        migrationBuilder.AddColumn<string>(
            name: "EmpInternalNote",
            schema: "Meetings",
            table: "Workshop_Modification",
            type: "nvarchar(4000)",
            maxLength: 4000,
            nullable: true
        );

        migrationBuilder.AddColumn<string>(
            name: "EventLayoutDocId",
            schema: "Meetings",
            table: "Workshop_Modification",
            type: "nvarchar(max)",
            nullable: true
        );

        migrationBuilder.AddColumn<string>(
            name: "ExternalNote",
            schema: "Meetings",
            table: "Workshop_Modification",
            type: "nvarchar(4000)",
            maxLength: 4000,
            nullable: true
        );

        migrationBuilder.AddColumn<string>(
            name: "GenManInternalNote",
            schema: "Meetings",
            table: "Workshop_Modification",
            type: "nvarchar(4000)",
            maxLength: 4000,
            nullable: true
        );

        migrationBuilder.AddColumn<string>(
            name: "ManInternalNote",
            schema: "Meetings",
            table: "Workshop_Modification",
            type: "nvarchar(4000)",
            maxLength: 4000,
            nullable: true
        );

        migrationBuilder.AddColumn<string>(
            name: "MunicipalLicenseDocId",
            schema: "Meetings",
            table: "Workshop_Modification",
            type: "nvarchar(max)",
            nullable: true
        );

        migrationBuilder.AddColumn<string>(
            name: "ProductOwnershipDocId",
            schema: "Meetings",
            table: "Workshop_Modification",
            type: "nvarchar(max)",
            nullable: true
        );

        migrationBuilder.AddColumn<string>(
            name: "RegionName",
            schema: "Meetings",
            table: "Workshop_Modification",
            type: "nvarchar(max)",
            nullable: true
        );

        migrationBuilder.AddForeignKey(
            name: "FK_Conference_New_Lookup_FKCityId",
            schema: "Meetings",
            table: "Conference_New",
            column: "FKCityId",
            principalSchema: "Lookup",
            principalTable: "Lookup",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict
        );

        migrationBuilder.AddForeignKey(
            name: "FK_Workshop_Modification_Lookup_FKCityId",
            schema: "Meetings",
            table: "Workshop_Modification",
            column: "FKCityId",
            principalSchema: "Lookup",
            principalTable: "Lookup",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict
        );

        migrationBuilder.AddForeignKey(
            name: "FK_Workshop_New_Lookup_FKCityId",
            schema: "Meetings",
            table: "Workshop_New",
            column: "FKCityId",
            principalSchema: "Lookup",
            principalTable: "Lookup",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict
        );
    }
}
