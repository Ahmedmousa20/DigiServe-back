using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class EntityTypeAddLinkToSeed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "Setting",
                table: "EntityTypes",
                keyColumn: "Id",
                keyValue: 1,
                column: "Link",
                value: "comercial-register-verification");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "Setting",
                table: "EntityTypes",
                keyColumn: "Id",
                keyValue: 1,
                column: "Link",
                value: "/");
        }
    }
}
