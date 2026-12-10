using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Seed;

/// <inheritdoc />
public partial class makeLookupTypeForTargetEntitiesForExhibitionAndAddOtherProductForAccompanyingConsumptive
    : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "OtherProduct",
            schema: "Summit",
            table: "AccompanyingConsumptive_New",
            type: "nvarchar(max)",
            nullable: true
        );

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
            values: new object[]
            {
                23,
                new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                null,
                true,
                null,
                null,
                "الجهات المستهدفة للمعرض",
                "Target Entities For Exhibition",
            }
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(schema: "Lookup", table: "LookupType", keyColumn: "Id", keyValue: 23);

        migrationBuilder.DropColumn(name: "OtherProduct", schema: "Summit", table: "AccompanyingConsumptive_New");
    }
}
