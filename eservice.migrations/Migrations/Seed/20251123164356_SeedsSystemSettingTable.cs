using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Seed
{
    /// <inheritdoc />
    public partial class SeedsSystemSettingTable : Migration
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
                    2,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    null,
                    null,
                    "الفترة الزمنية المسموح بها قبل تعديل فعالية توعوية ",
                    "The time period allowed before modifying the effectiveness of the informative",
                    1,
                    7,
                }
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(schema: "Setting", table: "SystemSetting", keyColumn: "Id", keyValue: 2);
        }
    }
}
