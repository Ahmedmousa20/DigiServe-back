using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace infra.Migrations.Tables;

/// <inheritdoc />
public partial class updateEnumValueSeedWith : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<DateTime>(
            name: "IssueDateGregorian",
            schema: "Summit",
            table: "AccompanyingConsumptiveModification",
            type: "datetime2",
            nullable: false,
            defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
            oldClrType: typeof(DateTime),
            oldType: "datetime2",
            oldNullable: true
        );

        migrationBuilder.AlterColumn<DateTime>(
            name: "DueDateGregorian",
            schema: "Summit",
            table: "AccompanyingConsumptiveModification",
            type: "datetime2",
            nullable: false,
            defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
            oldClrType: typeof(DateTime),
            oldType: "datetime2",
            oldNullable: true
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
                    83,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    null,
                    13,
                    true,
                    null,
                    null,
                    "The accompanying commercial request has been approved",
                    "تمت الموافقة على طلب التعديل لخدمة ملتقي تجاري",
                },
                {
                    84,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    null,
                    13,
                    true,
                    null,
                    null,
                    "The accompanying consumptive modification request has been approved",
                    "تمت الموافقة على طلب التعديل لخدمة ملتقي إستهلاكي",
                },
            }
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(schema: "Setting", table: "EnumValue", keyColumn: "Id", keyValue: 83);

        migrationBuilder.DeleteData(schema: "Setting", table: "EnumValue", keyColumn: "Id", keyValue: 84);

        migrationBuilder.AlterColumn<DateTime>(
            name: "IssueDateGregorian",
            schema: "Summit",
            table: "AccompanyingConsumptiveModification",
            type: "datetime2",
            nullable: true,
            oldClrType: typeof(DateTime),
            oldType: "datetime2"
        );

        migrationBuilder.AlterColumn<DateTime>(
            name: "DueDateGregorian",
            schema: "Summit",
            table: "AccompanyingConsumptiveModification",
            type: "datetime2",
            nullable: true,
            oldClrType: typeof(DateTime),
            oldType: "datetime2"
        );
    }
}
