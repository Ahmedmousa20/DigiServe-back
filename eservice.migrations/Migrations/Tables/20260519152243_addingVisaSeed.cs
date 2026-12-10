using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class addingVisaSeed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "Master",
                table: "Service",
                columns: new[] { "Id", "CreationDate", "CreationUserId", "Description", "DescriptionAr", "Icon", "IsActive", "LastUpdateDate", "LastUpdateUserId", "Name", "NameAr", "ParentServiceId" },
                values: new object[] { 20, new DateTime(2025, 10, 12, 17, 16, 0, 0, DateTimeKind.Unspecified), 1, "Licensing for conferences to present and discuss topics at scale.", "ترخيص المؤتمرات لعرض ومناقشة الموضوعات على نطاق واسع.", "ODc0M2FjZDYtMmE4Ny00OWIwLTg3ZjctMjE3YjA3MGViZmQ1LnBuZw==", true, new DateTime(2025, 10, 12, 17, 16, 0, 0, DateTimeKind.Unspecified), 1, "Visa Attestation", "طلب تصديق تأشيرة", 3 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "Master",
                table: "Service",
                keyColumn: "Id",
                keyValue: 20);
        }
    }
}
