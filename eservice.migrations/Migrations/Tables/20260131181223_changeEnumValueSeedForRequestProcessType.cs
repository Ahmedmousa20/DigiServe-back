using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class changeEnumValueSeedForRequestProcessType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "Setting",
                table: "EnumValue",
                keyColumn: "Id",
                keyValue: 44,
                column: "Name",
                value: "New request");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "Setting",
                table: "EnumValue",
                keyColumn: "Id",
                keyValue: 44,
                column: "Name",
                value: "New");
        }
    }
}
