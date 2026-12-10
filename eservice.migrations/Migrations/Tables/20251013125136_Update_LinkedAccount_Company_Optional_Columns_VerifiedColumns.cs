using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables;

/// <inheritdoc />
public partial class Update_LinkedAccount_Company_Optional_Columns_VerifiedColumns : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(name: "ManagerPhoneNumber", table: "LinkedAccounts", newName: "PhoneNumber");

        migrationBuilder.AddColumn<bool>(
            name: "IsPhoneNumberVerified",
            table: "Companies",
            type: "bit",
            nullable: false,
            defaultValue: false
        );

        migrationBuilder.AddColumn<string>(
            name: "PhoneNumber",
            table: "Companies",
            type: "nvarchar(max)",
            nullable: false,
            defaultValue: ""
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(name: "IsPhoneNumberVerified", table: "Companies");

        migrationBuilder.DropColumn(name: "PhoneNumber", table: "Companies");

        migrationBuilder.RenameColumn(name: "PhoneNumber", table: "LinkedAccounts", newName: "ManagerPhoneNumber");
    }
}
