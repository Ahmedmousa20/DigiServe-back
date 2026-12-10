using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class LookupTypeseedingdocumnent : Migration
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
                values: new object[]
                {
                    13,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    true,
                    null,
                    null,
                    "نوع الوثيقه ",
                    "Document Type",
                }
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(schema: "Lookup", table: "LookupType", keyColumn: "Id", keyValue: 13);
        }
    }
}
