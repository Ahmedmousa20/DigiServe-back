using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class addingConferenceIdValueToApplicationInboxEventType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "Setting",
                table: "EnumValue",
                columns: new[] { "Id", "CreationDate", "CreationUserId", "Email", "FkEnumMainId", "IsActive", "LastUpdateDate", "LastUpdateUserId", "Name", "NameAr" },
                values: new object[] { 82, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 13, true, null, null, "The Conference modification request has been approved", "تمت الموافقة على طلب التعديل لخدمة المؤتمر" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "Setting",
                table: "EnumValue",
                keyColumn: "Id",
                keyValue: 82);
        }
    }
}
