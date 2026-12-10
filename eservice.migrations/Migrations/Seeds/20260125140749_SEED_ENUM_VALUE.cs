using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace infra.Migrations.Seeds
{
    /// <inheritdoc />
    public partial class SEED_ENUM_VALUE : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "Setting",
                table: "EnumValue",
                columns: new[]
                {
                    "Id",
                    "CreationDate",
                    "CreationUserId",
                    "Email",
                    "FkEnumMainId",
                    "IsActive",
                    "LastUpdateDate",
                    "LastUpdateUserId",
                    "Name",
                    "NameAr",
                },
                values: new object[,]
                {
                    {
                        71,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        null,
                        14,
                        true,
                        null,
                        null,
                        "Passport Number",
                        "رقم جواز",
                    },
                    {
                        72,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        null,
                        14,
                        true,
                        null,
                        null,
                        "Residence Permit Number",
                        "هوية وطنية",
                    },
                    {
                        73,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        null,
                        14,
                        true,
                        null,
                        null,
                        "National ID",
                        "رقم اقامة",
                    },
                    {
                        74,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        null,
                        13,
                        true,
                        null,
                        null,
                        "The gathering modification request has been approved",
                        "تمت الموافقة على طلب التعديل لخدمة الاجتماعات",
                    },
                    {
                        75,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        null,
                        13,
                        true,
                        null,
                        null,
                        "The internship modification request has been approved",
                        "تمت الموافقة على طلب التعديل لخدمة الدورة التدريبية",
                    },
                }
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(schema: "Setting", table: "EnumValue", keyColumn: "Id", keyValue: 71);

            migrationBuilder.DeleteData(schema: "Setting", table: "EnumValue", keyColumn: "Id", keyValue: 72);

            migrationBuilder.DeleteData(schema: "Setting", table: "EnumValue", keyColumn: "Id", keyValue: 73);

            migrationBuilder.DeleteData(schema: "Setting", table: "EnumValue", keyColumn: "Id", keyValue: 74);

            migrationBuilder.DeleteData(schema: "Setting", table: "EnumValue", keyColumn: "Id", keyValue: 75);
        }
    }
}
