using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class create_seed_system_setting : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "Setting",
                table: "SystemSetting",
                columns: new[]
                {
                    "Id",
                    "CreationDate",
                    "CreationUserId",
                    "Key",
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
                        3,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        "RESEND_OTP_PERIOD",
                        null,
                        null,
                        "الفترة الزمنية المسموح بها قبل إعادة إرسال كود التحقق",
                        "The time period allowed before resend OTP.",
                        null,
                        60,
                    },
                    {
                        4,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        "AVAILABLE_DAYS_BEFORE_APPLY",
                        null,
                        null,
                        "عدد الايام المسموح بها قبل التقديم",
                        "Number Days Available Before Apply",
                        4,
                        7,
                    },
                    {
                        5,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        "EVENT_CONTINUE_DAYS",
                        null,
                        null,
                        "عدد أيام استمرار الفعاليه",
                        "Number Days Event Continue",
                        4,
                        7,
                    },
                    {
                        6,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        "AVAILABLE_DAYS_BEFORE_APPLY",
                        null,
                        null,
                        "عدد الايام المسموح بها قبل التقديم",
                        "Number Days Available Before Apply",
                        5,
                        7,
                    },
                    {
                        7,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        "EVENT_CONTINUE_DAYS",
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
                        "AVAILABLE_DAYS_BEFORE_APPLY",
                        null,
                        null,
                        "عدد الايام المسموح بها قبل التقديم",
                        "Number Days Available Before Apply",
                        6,
                        7,
                    },
                    {
                        9,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        "EVENT_CONTINUE_DAYS",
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
                        "AVAILABLE_DAYS_BEFORE_APPLY",
                        null,
                        null,
                        "عدد الايام المسموح بها قبل التقديم",
                        "Number Days Available Before Apply",
                        7,
                        7,
                    },
                    {
                        11,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        "EVENT_CONTINUE_DAYS",
                        null,
                        null,
                        "عدد أيام استمرار الفعاليه",
                        "Number Days Event Continue",
                        7,
                        7,
                    },
                    {
                        12,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        "AVAILABLE_DAYS_BEFORE_APPLY",
                        null,
                        null,
                        "عدد الايام المسموح بها قبل التقديم",
                        "Number Days Available Before Apply",
                        12,
                        7,
                    },
                    {
                        13,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        "EVENT_CONTINUE_DAYS",
                        null,
                        null,
                        "عدد أيام استمرار الفعاليه",
                        "Number Days Event Continue",
                        12,
                        7,
                    },
                    {
                        14,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        "AVAILABLE_DAYS_BEFORE_APPLY",
                        null,
                        null,
                        "عدد الايام المسموح بها قبل التقديم",
                        "Number Days Available Before Apply",
                        8,
                        7,
                    },
                    {
                        15,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        "EVENT_CONTINUE_DAYS",
                        null,
                        null,
                        "عدد أيام استمرار الفعاليه",
                        "Number Days Event Continue",
                        8,
                        7,
                    },
                    {
                        16,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        "AVAILABLE_DAYS_BEFORE_APPLY",
                        null,
                        null,
                        "عدد الايام المسموح بها قبل التقديم",
                        "Number Days Available Before Apply",
                        9,
                        7,
                    },
                    {
                        17,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        "EVENT_CONTINUE_DAYS",
                        null,
                        null,
                        "عدد أيام استمرار الفعاليه",
                        "Number Days Event Continue",
                        9,
                        7,
                    },
                    {
                        18,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        "AVAILABLE_DAYS_BEFORE_APPLY",
                        null,
                        null,
                        "عدد الايام المسموح بها قبل التقديم",
                        "Number Days Available Before Apply",
                        14,
                        7,
                    },
                    {
                        19,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        "EVENT_CONTINUE_DAYS",
                        null,
                        null,
                        "عدد أيام استمرار الفعاليه",
                        "Number Days Event Continue",
                        14,
                        7,
                    },
                    {
                        20,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        "AVAILABLE_DAYS_BEFORE_APPLY",
                        null,
                        null,
                        "عدد الايام المسموح بها قبل التقديم",
                        "Number Days Available Before Apply",
                        13,
                        7,
                    },
                    {
                        21,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        "EVENT_CONTINUE_DAYS",
                        null,
                        null,
                        "عدد أيام استمرار الفعاليه",
                        "Number Days Event Continue",
                        13,
                        7,
                    },
                    {
                        22,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        "AVAILABLE_DAYS_BEFORE_APPLY",
                        null,
                        null,
                        "عدد الايام المسموح بها قبل التقديم",
                        "Number Days Available Before Apply",
                        16,
                        7,
                    },
                    {
                        23,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        "EVENT_CONTINUE_DAYS",
                        null,
                        null,
                        "عدد أيام استمرار الفعاليه",
                        "Number Days Event Continue",
                        16,
                        7,
                    },
                    {
                        24,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        "AVAILABLE_DAYS_BEFORE_APPLY",
                        null,
                        null,
                        "عدد الايام المسموح بها قبل التقديم",
                        "Number Days Available Before Apply",
                        15,
                        7,
                    },
                    {
                        25,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        "EVENT_CONTINUE_DAYS",
                        null,
                        null,
                        "عدد أيام استمرار الفعاليه",
                        "Number Days Event Continue",
                        15,
                        7,
                    },
                    {
                        26,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        "AVAILABLE_DAYS_BEFORE_APPLY",
                        null,
                        null,
                        "عدد الايام المسموح بها قبل التقديم",
                        "Number Days Available Before Apply",
                        17,
                        7,
                    },
                    {
                        27,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        "EVENT_CONTINUE_DAYS",
                        null,
                        null,
                        "عدد أيام استمرار الفعاليه",
                        "Number Days Event Continue",
                        17,
                        7,
                    },
                    {
                        28,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        "AVAILABLE_DAYS_BEFORE_APPLY",
                        null,
                        null,
                        "عدد الايام المسموح بها قبل التقديم",
                        "Number Days Available Before Apply",
                        18,
                        7,
                    },
                    {
                        29,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        "EVENT_CONTINUE_DAYS",
                        null,
                        null,
                        "عدد أيام استمرار الفعاليه",
                        "Number Days Event Continue",
                        18,
                        7,
                    },
                    {
                        30,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        "AVAILABLE_DAYS_BEFORE_APPLY",
                        null,
                        null,
                        "عدد الايام المسموح بها قبل التقديم",
                        "Number Days Available Before Apply",
                        19,
                        7,
                    },
                    {
                        31,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        "EVENT_CONTINUE_DAYS",
                        null,
                        null,
                        "عدد أيام استمرار الفعاليه",
                        "Number Days Event Continue",
                        19,
                        7,
                    },
                }
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(schema: "Setting", table: "SystemSetting", keyColumn: "Id", keyValue: 3);

            migrationBuilder.DeleteData(schema: "Setting", table: "SystemSetting", keyColumn: "Id", keyValue: 4);

            migrationBuilder.DeleteData(schema: "Setting", table: "SystemSetting", keyColumn: "Id", keyValue: 5);

            migrationBuilder.DeleteData(schema: "Setting", table: "SystemSetting", keyColumn: "Id", keyValue: 6);

            migrationBuilder.DeleteData(schema: "Setting", table: "SystemSetting", keyColumn: "Id", keyValue: 7);

            migrationBuilder.DeleteData(schema: "Setting", table: "SystemSetting", keyColumn: "Id", keyValue: 8);

            migrationBuilder.DeleteData(schema: "Setting", table: "SystemSetting", keyColumn: "Id", keyValue: 9);

            migrationBuilder.DeleteData(schema: "Setting", table: "SystemSetting", keyColumn: "Id", keyValue: 10);

            migrationBuilder.DeleteData(schema: "Setting", table: "SystemSetting", keyColumn: "Id", keyValue: 11);

            migrationBuilder.DeleteData(schema: "Setting", table: "SystemSetting", keyColumn: "Id", keyValue: 12);

            migrationBuilder.DeleteData(schema: "Setting", table: "SystemSetting", keyColumn: "Id", keyValue: 13);

            migrationBuilder.DeleteData(schema: "Setting", table: "SystemSetting", keyColumn: "Id", keyValue: 14);

            migrationBuilder.DeleteData(schema: "Setting", table: "SystemSetting", keyColumn: "Id", keyValue: 15);

            migrationBuilder.DeleteData(schema: "Setting", table: "SystemSetting", keyColumn: "Id", keyValue: 16);

            migrationBuilder.DeleteData(schema: "Setting", table: "SystemSetting", keyColumn: "Id", keyValue: 17);

            migrationBuilder.DeleteData(schema: "Setting", table: "SystemSetting", keyColumn: "Id", keyValue: 18);

            migrationBuilder.DeleteData(schema: "Setting", table: "SystemSetting", keyColumn: "Id", keyValue: 19);

            migrationBuilder.DeleteData(schema: "Setting", table: "SystemSetting", keyColumn: "Id", keyValue: 20);

            migrationBuilder.DeleteData(schema: "Setting", table: "SystemSetting", keyColumn: "Id", keyValue: 21);

            migrationBuilder.DeleteData(schema: "Setting", table: "SystemSetting", keyColumn: "Id", keyValue: 22);

            migrationBuilder.DeleteData(schema: "Setting", table: "SystemSetting", keyColumn: "Id", keyValue: 23);

            migrationBuilder.DeleteData(schema: "Setting", table: "SystemSetting", keyColumn: "Id", keyValue: 24);

            migrationBuilder.DeleteData(schema: "Setting", table: "SystemSetting", keyColumn: "Id", keyValue: 25);

            migrationBuilder.DeleteData(schema: "Setting", table: "SystemSetting", keyColumn: "Id", keyValue: 26);

            migrationBuilder.DeleteData(schema: "Setting", table: "SystemSetting", keyColumn: "Id", keyValue: 27);

            migrationBuilder.DeleteData(schema: "Setting", table: "SystemSetting", keyColumn: "Id", keyValue: 28);

            migrationBuilder.DeleteData(schema: "Setting", table: "SystemSetting", keyColumn: "Id", keyValue: 29);

            migrationBuilder.DeleteData(schema: "Setting", table: "SystemSetting", keyColumn: "Id", keyValue: 30);

            migrationBuilder.DeleteData(schema: "Setting", table: "SystemSetting", keyColumn: "Id", keyValue: 31);
        }
    }
}
