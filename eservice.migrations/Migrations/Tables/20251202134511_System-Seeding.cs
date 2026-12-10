using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class SystemSeeding : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "Setting",
                table: "SystemSetting",
                columns: new[]
                {
                    "Id",
                    "CreationDate",
                    "CreationUserId",
                    "LastUpdateDate",
                    "LastUpdateUserId",
                    "NameAr",
                    "NameEn",
                    "TypeId",
                    "Value",
                },
                values: new object[,]
                {
                    {
                        4,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        null,
                        null,
                        "اجمالي عدد الحضور ",
                        "All Attendence Number",
                        3,
                        60,
                    },
                    {
                        5,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        null,
                        null,
                        "عدد الايام المسموح بها قبل التقديم",
                        "Number Days Avalibale Before Apply ",
                        3,
                        7,
                    },
                    {
                        6,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        null,
                        null,
                        "عدد اليام استمرار الفعاليه",
                        "Number Days Event Continue",
                        3,
                        7,
                    },
                }
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(schema: "Setting", table: "SystemSetting", keyColumn: "Id", keyValue: 4);

            migrationBuilder.DeleteData(schema: "Setting", table: "SystemSetting", keyColumn: "Id", keyValue: 5);

            migrationBuilder.DeleteData(schema: "Setting", table: "SystemSetting", keyColumn: "Id", keyValue: 6);
        }
    }
}
