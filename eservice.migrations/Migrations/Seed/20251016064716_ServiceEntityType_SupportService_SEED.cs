using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace infra.Migrations.Seed;

/// <inheritdoc />
public partial class ServiceEntityType_SupportService_SEED : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.InsertData(
            schema: "Master",
            table: "ServiceEntityType",
            columns: new[]
            {
                "Id",
                "CreationDate",
                "CreationUserId",
                "FkEntityTypeId",
                "FkServiceId",
                "LastUpdateDate",
                "LastUpdateUserId",
            },
            values: new object[,]
            {
                {
                    3,
                    new DateTime(2005, 8, 8, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    1,
                    1,
                    14,
                    new DateTime(2009, 8, 9, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    1,
                },
                {
                    8,
                    new DateTime(2005, 8, 8, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    1,
                    2,
                    21,
                    new DateTime(2005, 8, 8, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    1,
                },
                {
                    9,
                    new DateTime(2005, 8, 8, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    1,
                    1,
                    16,
                    new DateTime(2005, 8, 8, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    1,
                },
                {
                    10,
                    new DateTime(2005, 8, 8, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    1,
                    1,
                    15,
                    new DateTime(2005, 8, 8, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    1,
                },
                {
                    12,
                    new DateTime(2005, 9, 9, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    1,
                    3,
                    22,
                    new DateTime(2005, 9, 9, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    1,
                },
                {
                    15,
                    new DateTime(1999, 9, 9, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    1,
                    7,
                    17,
                    new DateTime(2005, 5, 9, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    1,
                },
                {
                    16,
                    new DateTime(2005, 9, 9, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    1,
                    1,
                    19,
                    new DateTime(2005, 9, 9, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    1,
                },
                {
                    17,
                    new DateTime(2005, 9, 9, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    1,
                    1,
                    20,
                    new DateTime(2005, 9, 9, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    1,
                },
                {
                    26,
                    new DateTime(2005, 9, 9, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    1,
                    1,
                    22,
                    new DateTime(2005, 9, 9, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    1,
                },
            }
        );

        migrationBuilder.InsertData(
            schema: "Master",
            table: "SupportService",
            columns: new[]
            {
                "Id",
                "CreationDate",
                "CreationUserId",
                "FkEntityTypeId",
                "Icon",
                "LastUpdateDate",
                "LastUpdateUserId",
                "Name",
                "NameAr",
            },
            values: new object[,]
            {
                {
                    1,
                    new DateTime(2005, 1, 9, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    1,
                    1,
                    "NjQxZTQwY2QtNmJkNy00NTVlLTg5Y2MtMWQyYmYyZmI1MGJhLnBuZw==",
                    new DateTime(2005, 5, 9, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    1,
                    "Visa Authentication Request",
                    "طلب تصديق تأشيرة",
                },
                {
                    3,
                    new DateTime(2005, 9, 9, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    1,
                    1,
                    "NjQxZTQwY2QtNmJkNy00NTVlLTg5Y2MtMWQyYmYyZmI1MGJhLnBuZw==",
                    new DateTime(2005, 9, 9, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    1,
                    "Public Figures Participation Notification",
                    "اشعار مشاركة شخصيات عامة",
                },
                {
                    4,
                    new DateTime(2005, 6, 9, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    1,
                    1,
                    "NjQxZTQwY2QtNmJkNy00NTVlLTg5Y2MtMWQyYmYyZmI1MGJhLnBuZw==",
                    new DateTime(2005, 6, 9, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    1,
                    "Speaker Approval Request",
                    "طلب الموافقة على المتحدثين",
                },
                {
                    5,
                    new DateTime(2005, 9, 9, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    1,
                    1,
                    "NjQxZTQwY2QtNmJkNy00NTVlLTg5Y2MtMWQyYmYyZmI1MGJhLnBuZw==",
                    new DateTime(2005, 6, 9, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    "Contact Customer Service",
                    "التواصل مع خدمة العملاء",
                },
                {
                    6,
                    new DateTime(2025, 10, 15, 8, 34, 25, 0, DateTimeKind.Unspecified),
                    1,
                    9,
                    "NjQxZTQwY2QtNmJkNy00NTVlLTg5Y2MtMWQyYmYyZmI1MGJhLnBuZw==",
                    null,
                    null,
                    "Digital Service",
                    "خدمة رقمية",
                },
                {
                    15,
                    new DateTime(2025, 10, 15, 8, 46, 4, 0, DateTimeKind.Unspecified),
                    1,
                    8,
                    "NjQxZTQwY2QtNmJkNy00NTVlLTg5Y2MtMWQyYmYyZmI1MGJhLnBuZw==",
                    null,
                    null,
                    "Service ",
                    "خدمة رقمية ",
                },
            }
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(schema: "Master", table: "ServiceEntityType", keyColumn: "Id", keyValue: 3);

        migrationBuilder.DeleteData(schema: "Master", table: "ServiceEntityType", keyColumn: "Id", keyValue: 8);

        migrationBuilder.DeleteData(schema: "Master", table: "ServiceEntityType", keyColumn: "Id", keyValue: 9);

        migrationBuilder.DeleteData(schema: "Master", table: "ServiceEntityType", keyColumn: "Id", keyValue: 10);

        migrationBuilder.DeleteData(schema: "Master", table: "ServiceEntityType", keyColumn: "Id", keyValue: 12);

        migrationBuilder.DeleteData(schema: "Master", table: "ServiceEntityType", keyColumn: "Id", keyValue: 15);

        migrationBuilder.DeleteData(schema: "Master", table: "ServiceEntityType", keyColumn: "Id", keyValue: 16);

        migrationBuilder.DeleteData(schema: "Master", table: "ServiceEntityType", keyColumn: "Id", keyValue: 17);

        migrationBuilder.DeleteData(schema: "Master", table: "ServiceEntityType", keyColumn: "Id", keyValue: 26);

        migrationBuilder.DeleteData(schema: "Master", table: "SupportService", keyColumn: "Id", keyValue: 1);

        migrationBuilder.DeleteData(schema: "Master", table: "SupportService", keyColumn: "Id", keyValue: 3);

        migrationBuilder.DeleteData(schema: "Master", table: "SupportService", keyColumn: "Id", keyValue: 4);

        migrationBuilder.DeleteData(schema: "Master", table: "SupportService", keyColumn: "Id", keyValue: 5);

        migrationBuilder.DeleteData(schema: "Master", table: "SupportService", keyColumn: "Id", keyValue: 6);

        migrationBuilder.DeleteData(schema: "Master", table: "SupportService", keyColumn: "Id", keyValue: 15);
    }
}
