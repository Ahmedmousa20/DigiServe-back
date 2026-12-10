using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace infra.Migrations.Seed;

/// <inheritdoc />
public partial class addProfessionalScientificHealthAssociationAndCharitableOrganizationsEntityTypeSeed : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.InsertData(
            schema: "Setting",
            table: "EntityTypes",
            columns: new[]
            {
                "Id",
                "CreationDate",
                "CreationUserId",
                "IsActive",
                "LastUpdateDate",
                "LastUpdateUserId",
                "Link",
                "Name",
                "NameAr",
                "ParentEntityTypeId",
            },
            values: new object[,]
            {
                {
                    12,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    true,
                    null,
                    null,
                    "/",
                    "Professional Scientific Health Association",
                    "جمعيات مهنية و علمية و صحية",
                    4,
                },
                {
                    13,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    true,
                    null,
                    null,
                    "/",
                    "Charitable Organizations",
                    "جمعيات خيرية",
                    4,
                },
            }
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(schema: "Setting", table: "EntityTypes", keyColumn: "Id", keyValue: 12);

        migrationBuilder.DeleteData(schema: "Setting", table: "EntityTypes", keyColumn: "Id", keyValue: 13);
    }
}
