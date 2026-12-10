using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace infra.Migrations.Tables;

/// <inheritdoc />
public partial class AddMissingLookupTypeAndSystemSettingSeeding : Migration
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
            values: new object[]
            {
                19,
                new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                null,
                true,
                null,
                null,
                "نوع الحضور للإستهلاكي",
                "Human Type For Consumptive",
            }
        );

        migrationBuilder.InsertData(
            schema: "Setting",
            table: "SystemSetting",
            columns: new[]
            {
                "Id",
                "CreationDate",
                "CreationUserId",
                "LastUpdateDate",
                "LastUpdateUserId",
                "NameAr",
                "NameEn",
                "TypeId",
                "Value",
            },
            values: new object[,]
            {
                {
                    7,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    null,
                    null,
                    "عدد أيام استمرار الفعاليه",
                    "Number Days Event Continue",
                    5,
                    7,
                },
                {
                    8,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    null,
                    null,
                    "عدد الايام المسموح بها قبل التقديم",
                    "Number Days Avalibale Before Apply ",
                    5,
                    7,
                },
                {
                    9,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    null,
                    null,
                    "عدد أيام استمرار الفعاليه",
                    "Number Days Event Continue",
                    6,
                    7,
                },
                {
                    10,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    null,
                    null,
                    "عدد الايام المسموح بها قبل التقديم",
                    "Number Days Avalibale Before Apply ",
                    6,
                    7,
                },
            }
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(schema: "Lookup", table: "LookupType", keyColumn: "Id", keyValue: 19);

        migrationBuilder.DeleteData(schema: "Setting", table: "SystemSetting", keyColumn: "Id", keyValue: 7);

        migrationBuilder.DeleteData(schema: "Setting", table: "SystemSetting", keyColumn: "Id", keyValue: 8);

        migrationBuilder.DeleteData(schema: "Setting", table: "SystemSetting", keyColumn: "Id", keyValue: 9);

        migrationBuilder.DeleteData(schema: "Setting", table: "SystemSetting", keyColumn: "Id", keyValue: 10);
    }
}
