using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Seed
{
    /// <inheritdoc />
    public partial class seedInServiceSetting : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "Setting",
                table: "SystemSetting",
                columns: new[] { "Id", "CreationDate", "CreationUserId", "LastUpdateDate", "LastUpdateUserId", "NameAr", "NameEn", "TypeId", "Value" },
                values: new object[] { 1, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, "الفترة الزمنية المسموح بها قبل تعديل فعالية ورشه العمل", "The time period allowed before modifying the effectiveness of the workshop", 1, 7 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "Setting",
                table: "SystemSetting",
                keyColumn: "Id",
                keyValue: 1);
        }
    }
}
