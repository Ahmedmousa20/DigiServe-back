using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Seed
{
    /// <inheritdoc />
    public partial class StatusSeeding : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(schema: "Lookup", table: "Status", keyColumn: "Id", keyValue: 19);

            migrationBuilder.UpdateData(
                schema: "Lookup",
                table: "Status",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "Name", "NameAr" },
                values: new object[] { "Linked Account", "حساب مرتبط" }
            );

            migrationBuilder.UpdateData(
                schema: "Lookup",
                table: "Status",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "Name", "NameAr" },
                values: new object[] { "Canceled Account", "حساب ملغى" }
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "Lookup",
                table: "Status",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "Name", "NameAr" },
                values: new object[] { "Waiting for Invoice Payment ", "بانتظار سداد الفاتورة" }
            );

            migrationBuilder.UpdateData(
                schema: "Lookup",
                table: "Status",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "Name", "NameAr" },
                values: new object[] { "Linked Account", "حساب مرتبط" }
            );

            migrationBuilder.InsertData(
                schema: "Lookup",
                table: "Status",
                columns: new[]
                {
                    "Id",
                    "CreationDate",
                    "CreationUserId",
                    "IsActive",
                    "LastUpdateDate",
                    "LastUpdateUserId",
                    "Name",
                    "NameAr",
                },
                values: new object[]
                {
                    19,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    true,
                    null,
                    null,
                    "Canceled Account",
                    "حساب ملغى",
                }
            );
        }
    }
}
