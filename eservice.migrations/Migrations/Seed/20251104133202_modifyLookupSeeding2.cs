using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace infra.Migrations.Seed;

/// <inheritdoc />
public partial class modifyLookupSeeding2 : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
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
            values: new object[,]
            {
                {
                    11,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    true,
                    null,
                    null,
                    "الفئات المستهدفة",
                    "Target Groups",
                },
                {
                    12,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    true,
                    null,
                    null,
                    "انواع الدفع",
                    "Payment Types",
                },
            }
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(schema: "Lookup", table: "LookupType", keyColumn: "Id", keyValue: 11);

        migrationBuilder.DeleteData(schema: "Lookup", table: "LookupType", keyColumn: "Id", keyValue: 12);
    }
}
