using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class seed_enum_main_for_preferred_language : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "Setting",
                table: "EnumMain",
                columns: new[] { "Id", "CreationDate", "CreationUserId", "IsActive", "LastUpdateDate", "LastUpdateUserId", "Name", "NameAr", "Note" },
                values: new object[] { 16, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, true, null, null, "Email and SMS Preferred Language", "اللغة المفضلة للبريد الإلكتروني والرسائل القصيرة", null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "Setting",
                table: "EnumMain",
                keyColumn: "Id",
                keyValue: 16);
        }
    }
}
