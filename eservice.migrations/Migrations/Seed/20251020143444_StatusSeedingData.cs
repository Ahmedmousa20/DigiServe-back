using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace infra.Migrations.Seed
{
    /// <inheritdoc />
    public partial class StatusSeedingData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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
                values: new object[,]
                {
                    {
                        16,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        true,
                        null,
                        null,
                        "Waiting for linked",
                        "بانتظار الاعتماد",
                    },
                    {
                        17,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        true,
                        null,
                        null,
                        "Waiting for Invoice Payment ",
                        "بانتظار سداد الفاتورة",
                    },
                    {
                        18,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        true,
                        null,
                        null,
                        "Linked Account",
                        "حساب مرتبط",
                    },
                    {
                        19,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        true,
                        null,
                        null,
                        "Canceled Account",
                        "حساب ملغى",
                    },
                }
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(schema: "Lookup", table: "Status", keyColumn: "Id", keyValue: 16);

            migrationBuilder.DeleteData(schema: "Lookup", table: "Status", keyColumn: "Id", keyValue: 17);

            migrationBuilder.DeleteData(schema: "Lookup", table: "Status", keyColumn: "Id", keyValue: 18);

            migrationBuilder.DeleteData(schema: "Lookup", table: "Status", keyColumn: "Id", keyValue: 19);
        }
    }
}
