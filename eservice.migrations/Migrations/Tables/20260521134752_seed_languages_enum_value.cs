using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class seed_languages_enum_value : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "Setting",
                table: "EnumValue",
                columns: new[] { "Id", "CreationDate", "CreationUserId", "Email", "FkEnumMainId", "IsActive", "LastUpdateDate", "LastUpdateUserId", "Name", "NameAr" },
                values: new object[,]
                {
                    { 95, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 16, true, null, null, "Arabic Language", "اللغة العربية" },
                    { 96, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 16, true, null, null, "English Language", "اللغة الانجليزية" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "Setting",
                table: "EnumValue",
                keyColumn: "Id",
                keyValue: 95);

            migrationBuilder.DeleteData(
                schema: "Setting",
                table: "EnumValue",
                keyColumn: "Id",
                keyValue: 96);
        }
    }
}
