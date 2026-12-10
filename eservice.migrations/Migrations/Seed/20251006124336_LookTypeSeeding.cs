using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace infra.Migrations.Seed
{
    /// <inheritdoc />
    public partial class LookTypeSeeding : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "Lookup",
                table: "LookupType",
                columns: new[]
                {
                    "Id",
                    "CreationDate",
                    "CreationUserId",
                    "IsActive",
                    "LastUpdateDate",
                    "LastUpdateUserId",
                    "TypeAr",
                    "TypeEn",
                },
                values: new object[,]
                {
                    {
                        1,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        true,
                        null,
                        null,
                        "النوع",
                        "Gender",
                    },
                    {
                        2,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        true,
                        null,
                        null,
                        "الحالة الاجتماعية",
                        "Marital Status",
                    },
                    {
                        3,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        true,
                        null,
                        null,
                        "الدولة",
                        "Country",
                    },
                    {
                        4,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        true,
                        null,
                        null,
                        "المدينة",
                        "City",
                    },
                }
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "Lookup",
                table: "LookupType",
                keyColumn: "Id",
                keyValue: 1
            );

            migrationBuilder.DeleteData(
                schema: "Lookup",
                table: "LookupType",
                keyColumn: "Id",
                keyValue: 2
            );

            migrationBuilder.DeleteData(
                schema: "Lookup",
                table: "LookupType",
                keyColumn: "Id",
                keyValue: 3
            );

            migrationBuilder.DeleteData(
                schema: "Lookup",
                table: "LookupType",
                keyColumn: "Id",
                keyValue: 4
            );
        }
    }
}
