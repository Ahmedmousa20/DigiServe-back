using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Seed;

/// <inheritdoc />
public partial class Ststus_Missing_Status_Values : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.InsertData(
            schema: "Lookup",
            table: "Status",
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
            },
            values: new object[]
            {
                20,
                new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                null,
                true,
                null,
                null,
                "Draft",
                "مسودة",
            }
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(schema: "Lookup", table: "Status", keyColumn: "Id", keyValue: 20);
    }
}
