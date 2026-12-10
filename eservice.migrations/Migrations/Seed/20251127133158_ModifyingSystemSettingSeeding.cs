using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Seed
{
    /// <inheritdoc />
    public partial class ModifyingSystemSettingSeeding : Migration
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
                    "LastUpdateDate",
                    "LastUpdateUserId",
                    "NameAr",
                    "NameEn",
                    "TypeId",
                    "Value",
                },
                values: new object[]
                {
                    3,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    null,
                    null,
                    "الفترة الزمنية المسموح بها قبل إعادة إرسال كود التحقق",
                    "The time period allowed before resend OTP.",
                    3,
                    60,
                }
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(schema: "Setting", table: "SystemSetting", keyColumn: "Id", keyValue: 3);
        }
    }
}
