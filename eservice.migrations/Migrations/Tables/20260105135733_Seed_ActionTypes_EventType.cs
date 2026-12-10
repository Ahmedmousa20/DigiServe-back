using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class Seed_ActionTypes_EventType : Migration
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
                        12,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        true,
                        null,
                        null,
                        "Application inbox Event Type",
                        "نوع حدث الطلب",
                        null,
                    },
                    {
                        13,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        true,
                        null,
                        null,
                        "Application inbox Action Type",
                        "القرار المتخذ",
                        null,
                    },
                }
            );

            migrationBuilder.InsertData(
                schema: "Setting",
                table: "EnumValue",
                columns: new[]
                {
                    "Id",
                    "CreationDate",
                    "CreationUserId",
                    "Email",
                    "FkEnumMainId",
                    "IsActive",
                    "LastUpdateDate",
                    "LastUpdateUserId",
                    "Name",
                    "NameAr",
                },
                values: new object[,]
                {
                    {
                        47,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        null,
                        12,
                        true,
                        null,
                        null,
                        "Your request has been submitted successfully",
                        "تم تقديم الطلب بنجاح",
                    },
                    {
                        48,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        null,
                        12,
                        true,
                        null,
                        null,
                        "Your request is being reviewed",
                        "جارٍ مراجعة الطلب من قبل المختص",
                    },
                    {
                        49,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        null,
                        12,
                        true,
                        null,
                        null,
                        "The request has been returned to you",
                        "تمت إعادة الطلب إليك",
                    },
                    {
                        50,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        null,
                        12,
                        true,
                        null,
                        null,
                        "The request was returned for modifications",
                        "تمت إعادة الطلب لإجراء تعديلات",
                    },
                    {
                        51,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        null,
                        12,
                        true,
                        null,
                        null,
                        "The request has been rejected",
                        "تم رفض الطلب",
                    },
                    {
                        52,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        null,
                        12,
                        true,
                        null,
                        null,
                        "The request has been canceled",
                        "تم إلغاء الطلب",
                    },
                    {
                        53,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        null,
                        12,
                        true,
                        null,
                        null,
                        "Waiting for fee payment",
                        "بانتظار سداد الرسوم",
                    },
                    {
                        54,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        null,
                        12,
                        true,
                        null,
                        null,
                        "The request has been resubmitted",
                        "تم إعادة تقديم الطلب",
                    },
                    {
                        55,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        null,
                        12,
                        true,
                        null,
                        null,
                        "The request has been assigned to a specialist",
                        "تم تحويل الطلب إلى موظف مختص",
                    },
                    {
                        56,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        null,
                        12,
                        true,
                        null,
                        null,
                        "The request has been approved",
                        "تمت الموافقة على الطلب",
                    },
                    {
                        57,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        null,
                        12,
                        true,
                        null,
                        null,
                        "The request is approved and pending invoice payment",
                        "تمت الموافقة على الطلب وبانتظار سداد الفاتورة",
                    },
                    {
                        58,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        null,
                        13,
                        true,
                        null,
                        null,
                        "The request has been resubmitted",
                        "تم إعادة تقديم الطلب مرة أخرى",
                    },
                    {
                        59,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        null,
                        13,
                        true,
                        null,
                        null,
                        "The cancellation request has been approved",
                        "تمت الموافقة على طلب الإلغاء",
                    },
                    {
                        60,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        null,
                        13,
                        true,
                        null,
                        null,
                        "The workshop modification request has been approved",
                        "تمت الموافقة على طلب تعديل الورشة",
                    },
                    {
                        61,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        null,
                        13,
                        true,
                        null,
                        null,
                        "The information modification request has been approved",
                        "تمت الموافقة على طلب التعديل المعلوماتي",
                    },
                    {
                        62,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        null,
                        13,
                        true,
                        null,
                        null,
                        "The request has been approved",
                        "تمت الموافقة على الطلب",
                    },
                    {
                        63,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        null,
                        13,
                        true,
                        null,
                        null,
                        "The request has been rejected",
                        "تم رفض الطلب",
                    },
                    {
                        64,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        null,
                        13,
                        true,
                        null,
                        null,
                        "The request fees have been paid successfully",
                        "تم سداد رسوم الطلب بنجاح",
                    },
                    {
                        65,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        null,
                        13,
                        true,
                        null,
                        null,
                        "The request has been approved successfully",
                        "تم اعتماد الطلب بنجاح",
                    },
                    {
                        66,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        null,
                        13,
                        true,
                        null,
                        null,
                        "The request has been received",
                        "تم استلام الطلب",
                    },
                    {
                        67,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        null,
                        13,
                        true,
                        null,
                        null,
                        "The request is under review",
                        "جارٍ مراجعة الطلب",
                    },
                    {
                        68,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        null,
                        13,
                        true,
                        null,
                        null,
                        "The request has been assigned to a specialist",
                        "تم إسناد الطلب إلى موظف مختص",
                    },
                    {
                        69,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        null,
                        13,
                        true,
                        null,
                        null,
                        "Waiting for invoice payment",
                        "بانتظار سداد فاتورة الطلب",
                    },
                }
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(schema: "Setting", table: "EnumValue", keyColumn: "Id", keyValue: 47);

            migrationBuilder.DeleteData(schema: "Setting", table: "EnumValue", keyColumn: "Id", keyValue: 48);

            migrationBuilder.DeleteData(schema: "Setting", table: "EnumValue", keyColumn: "Id", keyValue: 49);

            migrationBuilder.DeleteData(schema: "Setting", table: "EnumValue", keyColumn: "Id", keyValue: 50);

            migrationBuilder.DeleteData(schema: "Setting", table: "EnumValue", keyColumn: "Id", keyValue: 51);

            migrationBuilder.DeleteData(schema: "Setting", table: "EnumValue", keyColumn: "Id", keyValue: 52);

            migrationBuilder.DeleteData(schema: "Setting", table: "EnumValue", keyColumn: "Id", keyValue: 53);

            migrationBuilder.DeleteData(schema: "Setting", table: "EnumValue", keyColumn: "Id", keyValue: 54);

            migrationBuilder.DeleteData(schema: "Setting", table: "EnumValue", keyColumn: "Id", keyValue: 55);

            migrationBuilder.DeleteData(schema: "Setting", table: "EnumValue", keyColumn: "Id", keyValue: 56);

            migrationBuilder.DeleteData(schema: "Setting", table: "EnumValue", keyColumn: "Id", keyValue: 57);

            migrationBuilder.DeleteData(schema: "Setting", table: "EnumValue", keyColumn: "Id", keyValue: 58);

            migrationBuilder.DeleteData(schema: "Setting", table: "EnumValue", keyColumn: "Id", keyValue: 59);

            migrationBuilder.DeleteData(schema: "Setting", table: "EnumValue", keyColumn: "Id", keyValue: 60);

            migrationBuilder.DeleteData(schema: "Setting", table: "EnumValue", keyColumn: "Id", keyValue: 61);

            migrationBuilder.DeleteData(schema: "Setting", table: "EnumValue", keyColumn: "Id", keyValue: 62);

            migrationBuilder.DeleteData(schema: "Setting", table: "EnumValue", keyColumn: "Id", keyValue: 63);

            migrationBuilder.DeleteData(schema: "Setting", table: "EnumValue", keyColumn: "Id", keyValue: 64);

            migrationBuilder.DeleteData(schema: "Setting", table: "EnumValue", keyColumn: "Id", keyValue: 65);

            migrationBuilder.DeleteData(schema: "Setting", table: "EnumValue", keyColumn: "Id", keyValue: 66);

            migrationBuilder.DeleteData(schema: "Setting", table: "EnumValue", keyColumn: "Id", keyValue: 67);

            migrationBuilder.DeleteData(schema: "Setting", table: "EnumValue", keyColumn: "Id", keyValue: 68);

            migrationBuilder.DeleteData(schema: "Setting", table: "EnumValue", keyColumn: "Id", keyValue: 69);

            migrationBuilder.DeleteData(schema: "Setting", table: "EnumMain", keyColumn: "Id", keyValue: 12);

            migrationBuilder.DeleteData(schema: "Setting", table: "EnumMain", keyColumn: "Id", keyValue: 13);
        }
    }
}
