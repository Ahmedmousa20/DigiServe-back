using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables;

/// <inheritdoc />
public partial class Update_LinkedAccount_Company : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(name: "ExpirationDate", table: "Companies");

        migrationBuilder.DropColumn(name: "ExpirationLicanceDate", table: "Companies");

        migrationBuilder.AlterColumn<int>(
            name: "Number",
            table: "LinkedAccounts",
            type: "int",
            maxLength: 600,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(600)",
            oldMaxLength: 600
        );

        migrationBuilder.AddColumn<bool>(
            name: "IsPhoneNumberVerified",
            table: "LinkedAccounts",
            type: "bit",
            nullable: false,
            defaultValue: false
        );

        migrationBuilder.AddColumn<string>(
            name: "NameAr",
            table: "LinkedAccounts",
            type: "nvarchar(600)",
            maxLength: 600,
            nullable: false,
            defaultValue: ""
        );

        migrationBuilder.AddColumn<string>(
            name: "ActivityCommercialTypeAr",
            table: "Companies",
            type: "nvarchar(600)",
            maxLength: 600,
            nullable: false,
            defaultValue: ""
        );

        migrationBuilder.AddColumn<string>(
            name: "CityAr",
            table: "Companies",
            type: "nvarchar(600)",
            maxLength: 600,
            nullable: false,
            defaultValue: ""
        );

        migrationBuilder.AddColumn<string>(
            name: "CompanyTypeAr",
            table: "Companies",
            type: "nvarchar(600)",
            maxLength: 600,
            nullable: false,
            defaultValue: ""
        );

        migrationBuilder.AddColumn<string>(
            name: "LicanceStatusAr",
            table: "Companies",
            type: "nvarchar(600)",
            maxLength: 600,
            nullable: false,
            defaultValue: ""
        );

        migrationBuilder.AddColumn<string>(
            name: "NameAr",
            table: "Companies",
            type: "nvarchar(600)",
            maxLength: 600,
            nullable: false,
            defaultValue: ""
        );

        migrationBuilder.AddColumn<string>(
            name: "RegionNameAr",
            table: "Companies",
            type: "nvarchar(600)",
            maxLength: 600,
            nullable: false,
            defaultValue: ""
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(name: "IsPhoneNumberVerified", table: "LinkedAccounts");

        migrationBuilder.DropColumn(name: "NameAr", table: "LinkedAccounts");

        migrationBuilder.DropColumn(name: "ActivityCommercialTypeAr", table: "Companies");

        migrationBuilder.DropColumn(name: "CityAr", table: "Companies");

        migrationBuilder.DropColumn(name: "CompanyTypeAr", table: "Companies");

        migrationBuilder.DropColumn(name: "LicanceStatusAr", table: "Companies");

        migrationBuilder.DropColumn(name: "NameAr", table: "Companies");

        migrationBuilder.DropColumn(name: "RegionNameAr", table: "Companies");

        migrationBuilder.AlterColumn<string>(
            name: "Number",
            table: "LinkedAccounts",
            type: "nvarchar(600)",
            maxLength: 600,
            nullable: false,
            oldClrType: typeof(int),
            oldType: "int",
            oldMaxLength: 600
        );

        migrationBuilder.AddColumn<DateTime>(
            name: "ExpirationDate",
            table: "Companies",
            type: "datetime2",
            nullable: false,
            defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
        );

        migrationBuilder.AddColumn<DateTime>(
            name: "ExpirationLicanceDate",
            table: "Companies",
            type: "datetime2",
            maxLength: 600,
            nullable: false,
            defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
        );
    }
}
