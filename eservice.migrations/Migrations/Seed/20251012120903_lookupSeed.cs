using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace infra.Migrations.Seed;

/// <inheritdoc />
public partial class lookupSeed : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(name: "ConcurrencyUpdateVersion", schema: "Master", table: "TermsAndConditions");

        migrationBuilder.DropColumn(name: "ConcurrencyUpdateVersion", schema: "Setting", table: "SurveyResults");

        migrationBuilder.DropColumn(name: "ConcurrencyUpdateVersion", schema: "Setting", table: "SurveyQuestion");

        migrationBuilder.DropColumn(name: "ConcurrencyUpdateVersion", schema: "Setting", table: "Survey");

        migrationBuilder.DropColumn(name: "ConcurrencyUpdateVersion", schema: "Setting", table: "SocialMediaLinks");

        migrationBuilder.DropColumn(name: "ConcurrencyUpdateVersion", schema: "Lookup", table: "Region");

        migrationBuilder.DropColumn(name: "ConcurrencyUpdateVersion", schema: "Login", table: "Privilege");

        migrationBuilder.DropColumn(name: "ConcurrencyUpdateVersion", schema: "Master", table: "PrivacyPolicy");

        migrationBuilder.DropColumn(name: "ConcurrencyUpdateVersion", schema: "Lookup", table: "Nationality");

        migrationBuilder.DropColumn(name: "ConcurrencyUpdateVersion", schema: "Lookup", table: "MessageType");

        migrationBuilder.DropColumn(name: "ConcurrencyUpdateVersion", schema: "Setting", table: "MailTemplate");

        migrationBuilder.DropColumn(name: "ConcurrencyUpdateVersion", schema: "Lookup", table: "LookupType");

        migrationBuilder.DropColumn(name: "ConcurrencyUpdateVersion", schema: "Lookup", table: "Lookup");

        migrationBuilder.DropColumn(name: "ConcurrencyUpdateVersion", table: "LinkedAccounts");

        migrationBuilder.DropColumn(name: "ConcurrencyUpdateVersion", schema: "Master", table: "Faq");

        migrationBuilder.DropColumn(name: "ConcurrencyUpdateVersion", schema: "Lookup", table: "EventType");

        migrationBuilder.DropColumn(name: "ConcurrencyUpdateVersion", schema: "Setting", table: "EnumValue");

        migrationBuilder.DropColumn(name: "ConcurrencyUpdateVersion", schema: "Setting", table: "EnumMain");

        migrationBuilder.DropColumn(name: "ConcurrencyUpdateVersion", schema: "Lookup", table: "Country");

        migrationBuilder.DropColumn(name: "ConcurrencyUpdateVersion", schema: "Master", table: "ContactUs");

        migrationBuilder.DropColumn(name: "ConcurrencyUpdateVersion", table: "Companies");

        migrationBuilder.DropColumn(name: "ConcurrencyUpdateVersion", schema: "Lookup", table: "City");

        migrationBuilder.DropColumn(name: "ConcurrencyUpdateVersion", table: "AspNetUserProfiles");

        migrationBuilder.DropColumn(name: "ConcurrencyUpdateVersion", schema: "Master", table: "AboutUs");

        migrationBuilder.InsertData(
            schema: "Lookup",
            table: "LookupType",
            columns: new[]
            {
                "Id",
                "CreationDate",
                "CreationUserId",
                "IsActive",
                "LastUpdateDate",
                "LastUpdateUserId",
                "TypeAr",
                "TypeEn",
            },
            values: new object[]
            {
                5,
                new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                null,
                true,
                null,
                null,
                "Contact Type",
                "نوع التواصل",
            }
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(schema: "Lookup", table: "Lookup", keyColumn: "Id", keyValue: 1);

        migrationBuilder.DeleteData(schema: "Lookup", table: "Lookup", keyColumn: "Id", keyValue: 2);

        migrationBuilder.DeleteData(schema: "Lookup", table: "Lookup", keyColumn: "Id", keyValue: 3);

        migrationBuilder.DeleteData(schema: "Lookup", table: "Lookup", keyColumn: "Id", keyValue: 4);

        migrationBuilder.DeleteData(schema: "Lookup", table: "LookupType", keyColumn: "Id", keyValue: 5);

        migrationBuilder.AddColumn<byte[]>(
            name: "ConcurrencyUpdateVersion",
            schema: "Master",
            table: "TermsAndConditions",
            type: "rowversion",
            rowVersion: true,
            nullable: false,
            defaultValue: new byte[0]
        );

        migrationBuilder.AddColumn<byte[]>(
            name: "ConcurrencyUpdateVersion",
            schema: "Setting",
            table: "SurveyResults",
            type: "rowversion",
            rowVersion: true,
            nullable: false,
            defaultValue: new byte[0]
        );

        migrationBuilder.AddColumn<byte[]>(
            name: "ConcurrencyUpdateVersion",
            schema: "Setting",
            table: "SurveyQuestion",
            type: "rowversion",
            rowVersion: true,
            nullable: false,
            defaultValue: new byte[0]
        );

        migrationBuilder.AddColumn<byte[]>(
            name: "ConcurrencyUpdateVersion",
            schema: "Setting",
            table: "Survey",
            type: "rowversion",
            rowVersion: true,
            nullable: false,
            defaultValue: new byte[0]
        );

        migrationBuilder.AddColumn<byte[]>(
            name: "ConcurrencyUpdateVersion",
            schema: "Setting",
            table: "SocialMediaLinks",
            type: "rowversion",
            rowVersion: true,
            nullable: false,
            defaultValue: new byte[0]
        );

        migrationBuilder.AddColumn<byte[]>(
            name: "ConcurrencyUpdateVersion",
            schema: "Lookup",
            table: "Region",
            type: "rowversion",
            rowVersion: true,
            nullable: false,
            defaultValue: new byte[0]
        );

        migrationBuilder.AddColumn<byte[]>(
            name: "ConcurrencyUpdateVersion",
            schema: "Login",
            table: "Privilege",
            type: "rowversion",
            rowVersion: true,
            nullable: false,
            defaultValue: new byte[0]
        );

        migrationBuilder.AddColumn<byte[]>(
            name: "ConcurrencyUpdateVersion",
            schema: "Master",
            table: "PrivacyPolicy",
            type: "rowversion",
            rowVersion: true,
            nullable: false,
            defaultValue: new byte[0]
        );

        migrationBuilder.AddColumn<byte[]>(
            name: "ConcurrencyUpdateVersion",
            schema: "Lookup",
            table: "Nationality",
            type: "rowversion",
            rowVersion: true,
            nullable: false,
            defaultValue: new byte[0]
        );

        migrationBuilder.AddColumn<byte[]>(
            name: "ConcurrencyUpdateVersion",
            schema: "Lookup",
            table: "MessageType",
            type: "rowversion",
            rowVersion: true,
            nullable: false,
            defaultValue: new byte[0]
        );

        migrationBuilder.AddColumn<byte[]>(
            name: "ConcurrencyUpdateVersion",
            schema: "Setting",
            table: "MailTemplate",
            type: "rowversion",
            rowVersion: true,
            nullable: false,
            defaultValue: new byte[0]
        );

        migrationBuilder.AddColumn<byte[]>(
            name: "ConcurrencyUpdateVersion",
            schema: "Lookup",
            table: "LookupType",
            type: "rowversion",
            rowVersion: true,
            nullable: false,
            defaultValue: new byte[0]
        );

        migrationBuilder.AddColumn<byte[]>(
            name: "ConcurrencyUpdateVersion",
            schema: "Lookup",
            table: "Lookup",
            type: "rowversion",
            rowVersion: true,
            nullable: false,
            defaultValue: new byte[0]
        );

        migrationBuilder.AddColumn<byte[]>(
            name: "ConcurrencyUpdateVersion",
            table: "LinkedAccounts",
            type: "rowversion",
            rowVersion: true,
            nullable: false,
            defaultValue: new byte[0]
        );

        migrationBuilder.AddColumn<byte[]>(
            name: "ConcurrencyUpdateVersion",
            schema: "Master",
            table: "Faq",
            type: "rowversion",
            rowVersion: true,
            nullable: false,
            defaultValue: new byte[0]
        );

        migrationBuilder.AddColumn<byte[]>(
            name: "ConcurrencyUpdateVersion",
            schema: "Lookup",
            table: "EventType",
            type: "rowversion",
            rowVersion: true,
            nullable: false,
            defaultValue: new byte[0]
        );

        migrationBuilder.AddColumn<byte[]>(
            name: "ConcurrencyUpdateVersion",
            schema: "Setting",
            table: "EnumValue",
            type: "rowversion",
            rowVersion: true,
            nullable: false,
            defaultValue: new byte[0]
        );

        migrationBuilder.AddColumn<byte[]>(
            name: "ConcurrencyUpdateVersion",
            schema: "Setting",
            table: "EnumMain",
            type: "rowversion",
            rowVersion: true,
            nullable: false,
            defaultValue: new byte[0]
        );

        migrationBuilder.AddColumn<byte[]>(
            name: "ConcurrencyUpdateVersion",
            schema: "Lookup",
            table: "Country",
            type: "rowversion",
            rowVersion: true,
            nullable: false,
            defaultValue: new byte[0]
        );

        migrationBuilder.AddColumn<byte[]>(
            name: "ConcurrencyUpdateVersion",
            schema: "Master",
            table: "ContactUs",
            type: "rowversion",
            rowVersion: true,
            nullable: false,
            defaultValue: new byte[0]
        );

        migrationBuilder.AddColumn<byte[]>(
            name: "ConcurrencyUpdateVersion",
            table: "Companies",
            type: "rowversion",
            rowVersion: true,
            nullable: false,
            defaultValue: new byte[0]
        );

        migrationBuilder.AddColumn<byte[]>(
            name: "ConcurrencyUpdateVersion",
            schema: "Lookup",
            table: "City",
            type: "rowversion",
            rowVersion: true,
            nullable: false,
            defaultValue: new byte[0]
        );

        migrationBuilder.AddColumn<byte[]>(
            name: "ConcurrencyUpdateVersion",
            table: "AspNetUserProfiles",
            type: "rowversion",
            rowVersion: true,
            nullable: false,
            defaultValue: new byte[0]
        );

        migrationBuilder.AddColumn<byte[]>(
            name: "ConcurrencyUpdateVersion",
            schema: "Master",
            table: "AboutUs",
            type: "rowversion",
            rowVersion: true,
            nullable: false,
            defaultValue: new byte[0]
        );
    }
}
