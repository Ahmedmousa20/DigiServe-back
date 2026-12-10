using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace infra.Migrations.Seed;

/// <inheritdoc />
public partial class seedNewStatus : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.UpdateData(
            schema: "Lookup",
            table: "Status",
            keyColumn: "Id",
            keyValue: 10,
            column: "NameAr",
            value: "بانتظار قرار مسؤول التراخيص"
        );

        migrationBuilder.UpdateData(
            schema: "Lookup",
            table: "Status",
            keyColumn: "Id",
            keyValue: 14,
            column: "NameAr",
            value: "اعادة الطلب لمسؤول التراخيص"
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
                    21,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    true,
                    null,
                    null,
                    "Awaiting For Applicant Edit After Return",
                    "بانتظار تعديلات مقدم الطلب",
                },
                {
                    22,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    true,
                    null,
                    null,
                    "بانتظار دفع الفاتورة",
                    "AwaitingForInvoicePayment",
                },
                {
                    23,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    true,
                    null,
                    null,
                    "Approved",
                    "تمت المواقة",
                },
                {
                    24,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    true,
                    null,
                    null,
                    "مرفوض",
                    "Rejected",
                },
                {
                    25,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    true,
                    null,
                    null,
                    "تم الدفع",
                    "Paid",
                },
                {
                    26,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    true,
                    null,
                    null,
                    "إعادة الطلب لمدير التراخيص",
                    "Returned for modification",
                },
                {
                    27,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    true,
                    null,
                    null,
                    "بأنتظار مسؤول التراخيص لمراجعة اشتراطات الدفاع المدني",
                    "Waiting for the licensing official to review the civil defense requirements.",
                },
                {
                    28,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    true,
                    null,
                    null,
                    "معاد للمنظم لتصحيح اشتراطات الدفاع المدني",
                    "Returned to the organizer to correct the civil defense requirements",
                },
            }
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(schema: "Lookup", table: "Status", keyColumn: "Id", keyValue: 21);

        migrationBuilder.DeleteData(schema: "Lookup", table: "Status", keyColumn: "Id", keyValue: 22);

        migrationBuilder.DeleteData(schema: "Lookup", table: "Status", keyColumn: "Id", keyValue: 23);

        migrationBuilder.DeleteData(schema: "Lookup", table: "Status", keyColumn: "Id", keyValue: 24);

        migrationBuilder.DeleteData(schema: "Lookup", table: "Status", keyColumn: "Id", keyValue: 25);

        migrationBuilder.DeleteData(schema: "Lookup", table: "Status", keyColumn: "Id", keyValue: 26);

        migrationBuilder.DeleteData(schema: "Lookup", table: "Status", keyColumn: "Id", keyValue: 27);

        migrationBuilder.DeleteData(schema: "Lookup", table: "Status", keyColumn: "Id", keyValue: 28);

        migrationBuilder.UpdateData(
            schema: "Lookup",
            table: "Status",
            keyColumn: "Id",
            keyValue: 10,
            column: "NameAr",
            value: "بانتظار قرار المسئول"
        );

        migrationBuilder.UpdateData(
            schema: "Lookup",
            table: "Status",
            keyColumn: "Id",
            keyValue: 14,
            column: "NameAr",
            value: "بانتظار التعديل"
        );
    }
}
