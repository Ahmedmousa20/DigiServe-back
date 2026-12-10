using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace infra.Migrations.Seed;

/// <inheritdoc />
public partial class Add_Process_Seed : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.InsertData(
            schema: "Setting",
            table: "EnumMain",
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
                "Note",
            },
            values: new object[]
            {
                11,
                new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                null,
                true,
                null,
                null,
                "Process type",
                "نوع العملية",
                null,
            }
        );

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
                    44,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    null,
                    11,
                    true,
                    null,
                    null,
                    "New",
                    "طلب جديد",
                },
                {
                    45,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    null,
                    11,
                    true,
                    null,
                    null,
                    "Modification request",
                    "طلب تعديل",
                },
                {
                    46,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    null,
                    11,
                    true,
                    null,
                    null,
                    "Cancellation request",
                    "طلب الغاء",
                },
            }
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(schema: "Setting", table: "EnumValue", keyColumn: "Id", keyValue: 44);

        migrationBuilder.DeleteData(schema: "Setting", table: "EnumValue", keyColumn: "Id", keyValue: 45);

        migrationBuilder.DeleteData(schema: "Setting", table: "EnumValue", keyColumn: "Id", keyValue: 46);

        migrationBuilder.DeleteData(schema: "Setting", table: "EnumMain", keyColumn: "Id", keyValue: 11);
    }
}
