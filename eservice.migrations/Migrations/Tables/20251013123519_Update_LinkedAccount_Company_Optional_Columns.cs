using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables;

/// <inheritdoc />
public partial class Update_LinkedAccount_Company_Optional_Columns : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<string>(
            name: "Street",
            table: "Companies",
            type: "nvarchar(600)",
            maxLength: 600,
            nullable: true,
            oldClrType: typeof(string),
            oldType: "nvarchar(600)",
            oldMaxLength: 600
        );

        migrationBuilder.AlterColumn<string>(
            name: "SourceCommercialName",
            table: "Companies",
            type: "nvarchar(600)",
            maxLength: 600,
            nullable: true,
            oldClrType: typeof(string),
            oldType: "nvarchar(600)",
            oldMaxLength: 600
        );

        migrationBuilder.AlterColumn<string>(
            name: "PublicName",
            table: "Companies",
            type: "nvarchar(600)",
            maxLength: 600,
            nullable: true,
            oldClrType: typeof(string),
            oldType: "nvarchar(600)",
            oldMaxLength: 600
        );

        migrationBuilder.AlterColumn<string>(
            name: "PostNumber",
            table: "Companies",
            type: "nvarchar(600)",
            maxLength: 600,
            nullable: true,
            oldClrType: typeof(string),
            oldType: "nvarchar(600)",
            oldMaxLength: 600
        );

        migrationBuilder.AlterColumn<string>(
            name: "OwnerName",
            table: "Companies",
            type: "nvarchar(600)",
            maxLength: 600,
            nullable: true,
            oldClrType: typeof(string),
            oldType: "nvarchar(600)",
            oldMaxLength: 600
        );

        migrationBuilder.AlterColumn<string>(
            name: "LicanceCountryNumber",
            table: "Companies",
            type: "nvarchar(600)",
            maxLength: 600,
            nullable: true,
            oldClrType: typeof(string),
            oldType: "nvarchar(600)",
            oldMaxLength: 600
        );

        migrationBuilder.AlterColumn<string>(
            name: "BuildingNumber",
            table: "Companies",
            type: "nvarchar(600)",
            maxLength: 600,
            nullable: true,
            oldClrType: typeof(string),
            oldType: "nvarchar(600)",
            oldMaxLength: 600
        );

        migrationBuilder.AlterColumn<string>(
            name: "AdditionalNumber",
            table: "Companies",
            type: "nvarchar(600)",
            maxLength: 600,
            nullable: true,
            oldClrType: typeof(string),
            oldType: "nvarchar(600)",
            oldMaxLength: 600
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<string>(
            name: "Street",
            table: "Companies",
            type: "nvarchar(600)",
            maxLength: 600,
            nullable: false,
            defaultValue: "",
            oldClrType: typeof(string),
            oldType: "nvarchar(600)",
            oldMaxLength: 600,
            oldNullable: true
        );

        migrationBuilder.AlterColumn<string>(
            name: "SourceCommercialName",
            table: "Companies",
            type: "nvarchar(600)",
            maxLength: 600,
            nullable: false,
            defaultValue: "",
            oldClrType: typeof(string),
            oldType: "nvarchar(600)",
            oldMaxLength: 600,
            oldNullable: true
        );

        migrationBuilder.AlterColumn<string>(
            name: "PublicName",
            table: "Companies",
            type: "nvarchar(600)",
            maxLength: 600,
            nullable: false,
            defaultValue: "",
            oldClrType: typeof(string),
            oldType: "nvarchar(600)",
            oldMaxLength: 600,
            oldNullable: true
        );

        migrationBuilder.AlterColumn<string>(
            name: "PostNumber",
            table: "Companies",
            type: "nvarchar(600)",
            maxLength: 600,
            nullable: false,
            defaultValue: "",
            oldClrType: typeof(string),
            oldType: "nvarchar(600)",
            oldMaxLength: 600,
            oldNullable: true
        );

        migrationBuilder.AlterColumn<string>(
            name: "OwnerName",
            table: "Companies",
            type: "nvarchar(600)",
            maxLength: 600,
            nullable: false,
            defaultValue: "",
            oldClrType: typeof(string),
            oldType: "nvarchar(600)",
            oldMaxLength: 600,
            oldNullable: true
        );

        migrationBuilder.AlterColumn<string>(
            name: "LicanceCountryNumber",
            table: "Companies",
            type: "nvarchar(600)",
            maxLength: 600,
            nullable: false,
            defaultValue: "",
            oldClrType: typeof(string),
            oldType: "nvarchar(600)",
            oldMaxLength: 600,
            oldNullable: true
        );

        migrationBuilder.AlterColumn<string>(
            name: "BuildingNumber",
            table: "Companies",
            type: "nvarchar(600)",
            maxLength: 600,
            nullable: false,
            defaultValue: "",
            oldClrType: typeof(string),
            oldType: "nvarchar(600)",
            oldMaxLength: 600,
            oldNullable: true
        );

        migrationBuilder.AlterColumn<string>(
            name: "AdditionalNumber",
            table: "Companies",
            type: "nvarchar(600)",
            maxLength: 600,
            nullable: false,
            defaultValue: "",
            oldClrType: typeof(string),
            oldType: "nvarchar(600)",
            oldMaxLength: 600,
            oldNullable: true
        );
    }
}
