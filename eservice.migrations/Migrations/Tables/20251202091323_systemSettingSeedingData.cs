using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class systemSettingSeedingData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "Setting",
                table: "SystemSetting",
                columns: new[] { "Id", "CreationDate", "CreationUserId", "LastUpdateDate", "LastUpdateUserId", "NameAr", "NameEn", "TypeId", "Value" },
                values: new object[,]
                {
                    { 1, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, "الفترة الزمنية المسموح بها قبل تعديل فعالية ورشه العمل", "The time period allowed before modifying the effectiveness of the workshop", 1, 7 },
                    { 2, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, "الفترة الزمنية المسموح بها قبل تعديل فعالية توعوية ", "The time period allowed before modifying the effectiveness of the informative", 3, 7 },
                    { 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, "الفترة الزمنية المسموح بها قبل إعادة إرسال كود التحقق", "The time period allowed before resend OTP.", 3, 60 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "Setting",
                table: "SystemSetting",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                schema: "Setting",
                table: "SystemSetting",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                schema: "Setting",
                table: "SystemSetting",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
