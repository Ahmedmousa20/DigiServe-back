using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Seed;

/// <inheritdoc />
public partial class makeLookupTypeForTargetGroupsForExhibition : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(schema: "Lookup", table: "LookupType", keyColumn: "Id", keyValue: 23);

        migrationBuilder.UpdateData(
            schema: "Lookup",
            table: "LookupType",
            keyColumn: "Id",
            keyValue: 22,
            columns: new[] { "TypeAr", "TypeEn" },
            values: new object[] { "الفئات المستهدفة للمعرض", "Target Groups For Exhibition" }
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.UpdateData(
            schema: "Lookup",
            table: "LookupType",
            keyColumn: "Id",
            keyValue: 22,
            columns: new[] { "TypeAr", "TypeEn" },
            values: new object[]
            {
                "الفئات المستهدفة للتعريفي والتجاري",
                "Target Groups For Informative And Commercial",
            }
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
                "الفئات المستهدفة للاستهلاكي",
                "Target Groups For Consumptive",
            }
        );
    }
}
