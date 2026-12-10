using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Seed
{
    /// <inheritdoc />
    public partial class addHostingVenuesLink : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "Setting",
                table: "EntityTypes",
                keyColumn: "Id",
                keyValue: 4,
                column: "Link",
                value: "verify-entity");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "Setting",
                table: "EntityTypes",
                keyColumn: "Id",
                keyValue: 4,
                column: "Link",
                value: "/");
        }
    }
}
