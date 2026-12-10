using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class ChangeLinkOfPrivateSectorEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "Setting",
                table: "EntityTypes",
                keyColumn: "Id",
                keyValue: 2,
                column: "Link",
                value: "private-sector-company");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "Setting",
                table: "EntityTypes",
                keyColumn: "Id",
                keyValue: 2,
                column: "Link",
                value: "/");
        }
    }
}
