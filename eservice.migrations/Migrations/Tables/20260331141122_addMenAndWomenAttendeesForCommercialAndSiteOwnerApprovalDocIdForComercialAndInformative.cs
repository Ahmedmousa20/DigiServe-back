using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables;

/// <inheritdoc />
public partial class addMenAndWomenAttendeesForCommercialAndSiteOwnerApprovalDocIdForComercialAndInformative : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "SiteOwnerApprovalDocId",
            schema: "Exhibition",
            table: "Informative",
            type: "nvarchar(max)",
            nullable: false,
            defaultValue: ""
        );

        migrationBuilder.AddColumn<int>(
            name: "InternationalMenAttendeesNumber",
            schema: "Exhibition",
            table: "Commercial",
            type: "int",
            nullable: false,
            defaultValue: 0
        );

        migrationBuilder.AddColumn<int>(
            name: "InternationalWomenAttendeesNumber",
            schema: "Exhibition",
            table: "Commercial",
            type: "int",
            nullable: false,
            defaultValue: 0
        );

        migrationBuilder.AddColumn<int>(
            name: "LocalMenAttendeesNumber",
            schema: "Exhibition",
            table: "Commercial",
            type: "int",
            nullable: false,
            defaultValue: 0
        );

        migrationBuilder.AddColumn<int>(
            name: "LocalWomenAttendeesNumber",
            schema: "Exhibition",
            table: "Commercial",
            type: "int",
            nullable: false,
            defaultValue: 0
        );

        migrationBuilder.AddColumn<string>(
            name: "SiteOwnerApprovalDocId",
            schema: "Exhibition",
            table: "Commercial",
            type: "nvarchar(max)",
            nullable: false,
            defaultValue: ""
        );

        migrationBuilder.InsertData(
            schema: "Setting",
            table: "EnumMain",
            columns: new[]
            {
                "Id",
                "CreationDate",
                "CreationUserId",
                "IsActive",
                "LastUpdateDate",
                "LastUpdateUserId",
                "Name",
                "NameAr",
                "Note",
            },
            values: new object[]
            {
                15,
                new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                null,
                true,
                null,
                null,
                "Temporary Site For Commercial",
                "موقع مؤقت للتجارى",
                null,
            }
        );

        migrationBuilder.InsertData(
            schema: "Setting",
            table: "EnumValue",
            columns: new[]
            {
                "Id",
                "CreationDate",
                "CreationUserId",
                "Email",
                "FkEnumMainId",
                "IsActive",
                "LastUpdateDate",
                "LastUpdateUserId",
                "Name",
                "NameAr",
            },
            values: new object[]
            {
                87,
                new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                null,
                null,
                14,
                true,
                null,
                null,
                "Temporary facility",
                "منشأه مؤقتة",
            }
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(schema: "Setting", table: "EnumMain", keyColumn: "Id", keyValue: 15);

        migrationBuilder.DeleteData(schema: "Setting", table: "EnumValue", keyColumn: "Id", keyValue: 87);

        migrationBuilder.DropColumn(name: "SiteOwnerApprovalDocId", schema: "Exhibition", table: "Informative");

        migrationBuilder.DropColumn(name: "InternationalMenAttendeesNumber", schema: "Exhibition", table: "Commercial");

        migrationBuilder.DropColumn(
            name: "InternationalWomenAttendeesNumber",
            schema: "Exhibition",
            table: "Commercial"
        );

        migrationBuilder.DropColumn(name: "LocalMenAttendeesNumber", schema: "Exhibition", table: "Commercial");

        migrationBuilder.DropColumn(name: "LocalWomenAttendeesNumber", schema: "Exhibition", table: "Commercial");

        migrationBuilder.DropColumn(name: "SiteOwnerApprovalDocId", schema: "Exhibition", table: "Commercial");
    }
}
