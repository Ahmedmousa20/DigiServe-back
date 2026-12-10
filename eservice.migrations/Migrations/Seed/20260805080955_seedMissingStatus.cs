using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace infra.Migrations.Seed;

/// <inheritdoc />
public partial class seedMissingStatus : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.UpdateData(
            schema: "Lookup",
            table: "Status",
            keyColumn: "Id",
            keyValue: 26,
            columns: new[] { "Name", "NameAr" },
            values: new object[]
            {
                "إعادة الطلب لمسؤول التراخيص",
                "Returned for modification to the licensing employee",
            }
        );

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
            values: new object[,]
            {
                {
                    29,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    true,
                    null,
                    null,
                    "معاد بعد تصحيح المقدم لاشتراطات الدفاع المدني ",
                    "Returned after applicant correct the civil defense requirements",
                },
                {
                    30,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    true,
                    null,
                    null,
                    "تم التصديق",
                    "Certified",
                },
                {
                    31,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    true,
                    null,
                    null,
                    "إعادة الطلب لمدير التراخيص",
                    "Returned for modification to o the licensing manager",
                },
            }
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(schema: "Lookup", table: "Status", keyColumn: "Id", keyValue: 29);

        migrationBuilder.DeleteData(schema: "Lookup", table: "Status", keyColumn: "Id", keyValue: 30);

        migrationBuilder.DeleteData(schema: "Lookup", table: "Status", keyColumn: "Id", keyValue: 31);

        migrationBuilder.UpdateData(
            schema: "Lookup",
            table: "Status",
            keyColumn: "Id",
            keyValue: 26,
            columns: new[] { "Name", "NameAr" },
            values: new object[] { "إعادة الطلب لمدير التراخيص", "Returned for modification" }
        );
    }
}
