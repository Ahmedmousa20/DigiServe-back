using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace infra.Migrations.Seed
{
    /// <inheritdoc />
    public partial class seedEstablishmentOwnership : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "Setting",
                table: "EnumMain",
                columns: new[] { "Id", "CreationDate", "CreationUserId", "IsActive", "LastUpdateDate", "LastUpdateUserId", "Name", "NameAr", "Note" },
                values: new object[] { 17, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, true, null, null, "Establishment Ownership", "ملكية المنشأة", null });

            migrationBuilder.InsertData(
                schema: "Setting",
                table: "EnumValue",
                columns: new[] { "Id", "CreationDate", "CreationUserId", "Email", "FkEnumMainId", "IsActive", "LastUpdateDate", "LastUpdateUserId", "Name", "NameAr" },
                values: new object[,]
                {
                    { 97, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 17, true, null, null, "Private Sector", "القطاع الخاص" },
                    { 98, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 17, true, null, null, "Governmental Sector", "القطاع الحكومي" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "Setting",
                table: "EnumValue",
                keyColumn: "Id",
                keyValue: 97);

            migrationBuilder.DeleteData(
                schema: "Setting",
                table: "EnumValue",
                keyColumn: "Id",
                keyValue: 98);

            migrationBuilder.DeleteData(
                schema: "Setting",
                table: "EnumMain",
                keyColumn: "Id",
                keyValue: 17);
        }
    }
}
