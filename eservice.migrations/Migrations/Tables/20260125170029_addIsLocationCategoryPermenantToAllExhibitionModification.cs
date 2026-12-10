using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class addIsLocationCategoryPermenantToAllExhibitionModification : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsLocationCategoryPermenant",
                schema: "Exhibition",
                table: "InformativeModification",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsLocationCategoryPermenant",
                schema: "Exhibition",
                table: "CommercialModification",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsLocationCategoryPermenant",
                schema: "Exhibition",
                table: "InformativeModification");

            migrationBuilder.DropColumn(
                name: "IsLocationCategoryPermenant",
                schema: "Exhibition",
                table: "CommercialModification");
        }
    }
}
