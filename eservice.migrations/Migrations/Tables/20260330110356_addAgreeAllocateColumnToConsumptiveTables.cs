using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class addAgreeAllocateColumnToConsumptiveTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "AgreeAllocateSpaceForFamiliesAndArtisans",
                schema: "Exhibition",
                table: "Consumptive",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "AgreeAllocateSpaceForFamiliesAndArtisans",
                schema: "Summit",
                table: "AccompanyingConsumptive_New",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AgreeAllocateSpaceForFamiliesAndArtisans",
                schema: "Exhibition",
                table: "Consumptive");

            migrationBuilder.DropColumn(
                name: "AgreeAllocateSpaceForFamiliesAndArtisans",
                schema: "Summit",
                table: "AccompanyingConsumptive_New");
        }
    }
}
