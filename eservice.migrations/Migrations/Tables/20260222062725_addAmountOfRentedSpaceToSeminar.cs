using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables;

/// <inheritdoc />
public partial class addAmountOfRentedSpaceToSeminar : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<decimal>(
            name: "AmountOfRentedSpace",
            schema: "Summit",
            table: "Seminar_New",
            type: "decimal(18,2)",
            nullable: true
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
            values: new object[]
            {
                85,
                new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                null,
                null,
                13,
                true,
                null,
                null,
                "The seminar modification request has been approved",
                "تمت الموافقة على طلب التعديل لخدمة ندوة",
            }
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(schema: "Setting", table: "EnumValue", keyColumn: "Id", keyValue: 85);

        migrationBuilder.DropColumn(name: "AmountOfRentedSpace", schema: "Summit", table: "Seminar_New");
    }
}
