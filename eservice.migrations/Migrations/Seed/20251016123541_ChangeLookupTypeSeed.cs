using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace infra.Migrations.Seed
{
    /// <inheritdoc />
    public partial class ChangeLookupTypeSeed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.UpdateData(
                schema: "Lookup",
                table: "LookupType",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "TypeAr", "TypeEn" },
                values: new object[] { "نوع التواصل", "Contact Type" });

            migrationBuilder.InsertData(
                schema: "Lookup",
                table: "LookupType",
                columns: new[] { "Id", "CreationDate", "CreationUserId", "IsActive", "LastUpdateDate", "LastUpdateUserId", "TypeAr", "TypeEn" },
                values: new object[,]
                {
                    { 8, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, true, null, null, "المستوى التعليمي", "Educational Level" },
                    { 9, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, true, null, null, "الجنسية", "Nationality" },
                    { 10, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, true, null, null, "المنطقة", "Region" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "Lookup",
                table: "LookupType",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                schema: "Lookup",
                table: "LookupType",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                schema: "Lookup",
                table: "LookupType",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.UpdateData(
                schema: "Lookup",
                table: "LookupType",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "TypeAr", "TypeEn" },
                values: new object[] { "Contact Type", "نوع التواصل" });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserProfiles_FkCityId",
                table: "AspNetUserProfiles",
                column: "FkCityId");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserProfiles_City_FkCityId",
                table: "AspNetUserProfiles",
                column: "FkCityId",
                principalSchema: "Lookup",
                principalTable: "City",
                principalColumn: "Id");
        }
    }
}
