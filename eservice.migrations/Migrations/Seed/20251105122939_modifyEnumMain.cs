using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace infra.Migrations.Seed;

/// <inheritdoc />
public partial class modifyEnumMain : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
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
            values: new object[,]
            {
                {
                    9,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    true,
                    null,
                    null,
                    "Permanent Site",
                    "موقع دائم",
                    null,
                },
                {
                    10,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    true,
                    null,
                    null,
                    "Temporary Site",
                    "موقع مؤقت",
                    null,
                },
            }
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(schema: "Setting", table: "EnumMain", keyColumn: "Id", keyValue: 9);

        migrationBuilder.DeleteData(schema: "Setting", table: "EnumMain", keyColumn: "Id", keyValue: 10);
    }
}
