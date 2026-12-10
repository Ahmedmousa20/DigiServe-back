using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class updateEnumValueTemporaryFacilityFkEnumMainId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "Setting",
                table: "EnumValue",
                keyColumn: "Id",
                keyValue: 87,
                column: "FkEnumMainId",
                value: 15);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "Setting",
                table: "EnumValue",
                keyColumn: "Id",
                keyValue: 87,
                column: "FkEnumMainId",
                value: 14);
        }
    }
}
