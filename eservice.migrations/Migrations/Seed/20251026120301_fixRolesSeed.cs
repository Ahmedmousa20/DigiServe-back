using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Seed;

/// <inheritdoc />
public partial class fixRolesSeed : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.UpdateData(
            table: "AspNetRoles",
            keyColumn: "Id",
            keyValue: "92B2CFF8-E441-4AC8-819B-AEBA9A8BF891",
            column: "Name",
            value: "EmpCustServ"
        );

        migrationBuilder.UpdateData(
            table: "AspNetRoles",
            keyColumn: "Id",
            keyValue: "FFBE752B-CEB1-42E8-BAF2-166333203F16",
            column: "Name",
            value: "ManCustServ"
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.UpdateData(
            table: "AspNetRoles",
            keyColumn: "Id",
            keyValue: "92B2CFF8-E441-4AC8-819B-AEBA9A8BF891",
            column: "Name",
            value: "EmpCusServ"
        );

        migrationBuilder.UpdateData(
            table: "AspNetRoles",
            keyColumn: "Id",
            keyValue: "FFBE752B-CEB1-42E8-BAF2-166333203F16",
            column: "Name",
            value: "ManCusServ"
        );
    }
}
