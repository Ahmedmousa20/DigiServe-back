using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class ModifyingEconomicSectionTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Key",
                schema: "EconomicClassification",
                table: "EconomicSections",
                newName: "Terms");

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                schema: "EconomicClassification",
                table: "EconomicSections",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsActive",
                schema: "EconomicClassification",
                table: "EconomicSections");

            migrationBuilder.RenameColumn(
                name: "Terms",
                schema: "EconomicClassification",
                table: "EconomicSections",
                newName: "Key");
        }
    }
}
