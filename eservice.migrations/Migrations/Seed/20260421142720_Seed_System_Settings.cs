using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Seed
{
    /// <inheritdoc />
    public partial class Seed_System_Settings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "Setting",
                table: "SystemSetting",
                keyColumn: "Id",
                keyValue: 11);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "Setting",
                table: "SystemSetting",
                columns: new[] { "Id", "CreationDate", "CreationUserId", "Key", "LastUpdateDate", "LastUpdateUserId", "NameAr", "NameEn", "TypeId", "Value" },
                values: new object[] { 11, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "EVENT_CONTINUE_DAYS", null, null, "عدد أيام استمرار الفعاليه", "Number Days Event Continue", 7, 7 });
        }
    }
}
