using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables;

/// <inheritdoc />
public partial class Workshop_Service_Changes : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(name: "ApplicationNumber", schema: "Meetings", table: "Workshop");

        migrationBuilder.RenameColumn(
            name: "ServiceName",
            schema: "Services",
            table: "ApplicationInboxRequest",
            newName: "ServiceNameAr"
        );

        migrationBuilder.AlterColumn<string>(
            name: "UnifiedNumber",
            schema: "Meetings",
            table: "Workshop",
            type: "nvarchar(250)",
            maxLength: 250,
            nullable: true,
            oldClrType: typeof(string),
            oldType: "nvarchar(250)",
            oldMaxLength: 250
        );

        migrationBuilder.AddColumn<string>(
            name: "CommercialActivityName",
            schema: "Meetings",
            table: "Workshop",
            type: "nvarchar(max)",
            nullable: false,
            defaultValue: ""
        );

        migrationBuilder.AddColumn<string>(
            name: "Email",
            schema: "Meetings",
            table: "Workshop",
            type: "nvarchar(max)",
            nullable: false,
            defaultValue: ""
        );

        migrationBuilder.AddColumn<string>(
            name: "OfficialAssigneeName",
            schema: "Meetings",
            table: "Workshop",
            type: "nvarchar(max)",
            nullable: false,
            defaultValue: ""
        );

        migrationBuilder.AddColumn<string>(
            name: "OwnerName",
            schema: "Meetings",
            table: "Workshop",
            type: "nvarchar(max)",
            nullable: false,
            defaultValue: ""
        );

        migrationBuilder.AddColumn<string>(
            name: "PhoneNumber",
            schema: "Meetings",
            table: "Workshop",
            type: "nvarchar(max)",
            nullable: false,
            defaultValue: ""
        );

        migrationBuilder.AddColumn<string>(
            name: "RequestNumber",
            schema: "Meetings",
            table: "Workshop",
            type: "nvarchar(450)",
            nullable: false,
            defaultValue: ""
        );

        migrationBuilder.AddColumn<string>(
            name: "CityAr",
            schema: "Services",
            table: "ApplicationInboxRequest",
            type: "nvarchar(50)",
            maxLength: 50,
            nullable: true
        );

        migrationBuilder.AddColumn<string>(
            name: "CityEn",
            schema: "Services",
            table: "ApplicationInboxRequest",
            type: "nvarchar(50)",
            maxLength: 50,
            nullable: true
        );

        migrationBuilder.AddColumn<DateTime>(
            name: "DueDate",
            schema: "Services",
            table: "ApplicationInboxRequest",
            type: "datetime2",
            nullable: true
        );

        migrationBuilder.AddColumn<string>(
            name: "EntityAr",
            schema: "Services",
            table: "ApplicationInboxRequest",
            type: "nvarchar(50)",
            maxLength: 50,
            nullable: true
        );

        migrationBuilder.AddColumn<string>(
            name: "EntityEn",
            schema: "Services",
            table: "ApplicationInboxRequest",
            type: "nvarchar(50)",
            maxLength: 50,
            nullable: true
        );

        migrationBuilder.AddColumn<string>(
            name: "HostPlaceAr",
            schema: "Services",
            table: "ApplicationInboxRequest",
            type: "nvarchar(50)",
            maxLength: 50,
            nullable: true
        );

        migrationBuilder.AddColumn<string>(
            name: "HostPlaceEn",
            schema: "Services",
            table: "ApplicationInboxRequest",
            type: "nvarchar(50)",
            maxLength: 50,
            nullable: true
        );

        migrationBuilder.AddColumn<DateTime>(
            name: "IssueDate",
            schema: "Services",
            table: "ApplicationInboxRequest",
            type: "datetime2",
            nullable: true
        );

        migrationBuilder.AddColumn<string>(
            name: "ManagerName",
            schema: "Services",
            table: "ApplicationInboxRequest",
            type: "nvarchar(max)",
            nullable: true
        );

        migrationBuilder.AddColumn<string>(
            name: "NameAr",
            schema: "Services",
            table: "ApplicationInboxRequest",
            type: "nvarchar(50)",
            maxLength: 50,
            nullable: true
        );

        migrationBuilder.AddColumn<string>(
            name: "NameEn",
            schema: "Services",
            table: "ApplicationInboxRequest",
            type: "nvarchar(50)",
            maxLength: 50,
            nullable: true
        );

        migrationBuilder.AddColumn<string>(
            name: "RequestAssigneeName",
            schema: "Services",
            table: "ApplicationInboxRequest",
            type: "nvarchar(max)",
            nullable: true
        );

        migrationBuilder.AddColumn<string>(
            name: "ServiceNameEn",
            schema: "Services",
            table: "ApplicationInboxRequest",
            type: "nvarchar(max)",
            nullable: false,
            defaultValue: ""
        );

        migrationBuilder.AddColumn<double>(
            name: "TimeProcessing",
            schema: "Services",
            table: "ApplicationInboxRequest",
            type: "float",
            nullable: false,
            defaultValue: 0.0
        );

        migrationBuilder.AddColumn<string>(
            name: "RequestNumber",
            schema: "Services",
            table: "ApplicantDraft",
            type: "nvarchar(450)",
            nullable: false,
            defaultValue: ""
        );

        migrationBuilder.CreateIndex(
            name: "IX_Workshop_RequestNumber",
            schema: "Meetings",
            table: "Workshop",
            column: "RequestNumber",
            unique: true
        );

        migrationBuilder.CreateIndex(
            name: "IX_ApplicationInboxRequest_RequestNumber",
            schema: "Services",
            table: "ApplicationInboxRequest",
            column: "RequestNumber",
            unique: true
        );

        migrationBuilder.CreateIndex(
            name: "IX_ApplicantDraft_RequestNumber",
            schema: "Services",
            table: "ApplicantDraft",
            column: "RequestNumber",
            unique: true
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(name: "IX_Workshop_RequestNumber", schema: "Meetings", table: "Workshop");

        migrationBuilder.DropIndex(
            name: "IX_ApplicationInboxRequest_RequestNumber",
            schema: "Services",
            table: "ApplicationInboxRequest"
        );

        migrationBuilder.DropIndex(
            name: "IX_ApplicantDraft_RequestNumber",
            schema: "Services",
            table: "ApplicantDraft"
        );

        migrationBuilder.DropColumn(name: "CommercialActivityName", schema: "Meetings", table: "Workshop");

        migrationBuilder.DropColumn(name: "Email", schema: "Meetings", table: "Workshop");

        migrationBuilder.DropColumn(name: "OfficialAssigneeName", schema: "Meetings", table: "Workshop");

        migrationBuilder.DropColumn(name: "OwnerName", schema: "Meetings", table: "Workshop");

        migrationBuilder.DropColumn(name: "PhoneNumber", schema: "Meetings", table: "Workshop");

        migrationBuilder.DropColumn(name: "RequestNumber", schema: "Meetings", table: "Workshop");

        migrationBuilder.DropColumn(name: "CityAr", schema: "Services", table: "ApplicationInboxRequest");

        migrationBuilder.DropColumn(name: "CityEn", schema: "Services", table: "ApplicationInboxRequest");

        migrationBuilder.DropColumn(name: "DueDate", schema: "Services", table: "ApplicationInboxRequest");

        migrationBuilder.DropColumn(name: "EntityAr", schema: "Services", table: "ApplicationInboxRequest");

        migrationBuilder.DropColumn(name: "EntityEn", schema: "Services", table: "ApplicationInboxRequest");

        migrationBuilder.DropColumn(name: "HostPlaceAr", schema: "Services", table: "ApplicationInboxRequest");

        migrationBuilder.DropColumn(name: "HostPlaceEn", schema: "Services", table: "ApplicationInboxRequest");

        migrationBuilder.DropColumn(name: "IssueDate", schema: "Services", table: "ApplicationInboxRequest");

        migrationBuilder.DropColumn(name: "ManagerName", schema: "Services", table: "ApplicationInboxRequest");

        migrationBuilder.DropColumn(name: "NameAr", schema: "Services", table: "ApplicationInboxRequest");

        migrationBuilder.DropColumn(name: "NameEn", schema: "Services", table: "ApplicationInboxRequest");

        migrationBuilder.DropColumn(
            name: "RequestAssigneeName",
            schema: "Services",
            table: "ApplicationInboxRequest"
        );

        migrationBuilder.DropColumn(name: "ServiceNameEn", schema: "Services", table: "ApplicationInboxRequest");

        migrationBuilder.DropColumn(name: "TimeProcessing", schema: "Services", table: "ApplicationInboxRequest");

        migrationBuilder.DropColumn(name: "RequestNumber", schema: "Services", table: "ApplicantDraft");

        migrationBuilder.RenameColumn(
            name: "ServiceNameAr",
            schema: "Services",
            table: "ApplicationInboxRequest",
            newName: "ServiceName"
        );

        migrationBuilder.AlterColumn<string>(
            name: "UnifiedNumber",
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

        migrationBuilder.AddColumn<long>(
            name: "ApplicationNumber",
            schema: "Meetings",
            table: "Workshop",
            type: "bigint",
            nullable: false,
            defaultValue: 0L
        );
    }
}
