using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class SystemSeedingupdated : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "Setting",
                table: "SystemSetting",
                keyColumn: "Id",
                keyValue: 4,
                column: "TypeId",
                value: 4);

            migrationBuilder.UpdateData(
                schema: "Setting",
                table: "SystemSetting",
                keyColumn: "Id",
                keyValue: 5,
                column: "TypeId",
                value: 4);

            migrationBuilder.UpdateData(
                schema: "Setting",
                table: "SystemSetting",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NameAr", "TypeId" },
                values: new object[] { "عدد أيام استمرار الفعاليه", 4 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "Setting",
                table: "SystemSetting",
                keyColumn: "Id",
                keyValue: 4,
                column: "TypeId",
                value: 3);

            migrationBuilder.UpdateData(
                schema: "Setting",
                table: "SystemSetting",
                keyColumn: "Id",
                keyValue: 5,
                column: "TypeId",
                value: 3);

            migrationBuilder.UpdateData(
                schema: "Setting",
                table: "SystemSetting",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NameAr", "TypeId" },
                values: new object[] { "عدد اليام استمرار الفعاليه", 3 });
        }
    }
}
