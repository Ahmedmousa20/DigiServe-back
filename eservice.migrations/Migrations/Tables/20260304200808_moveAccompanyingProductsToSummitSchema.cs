using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class moveAccompanyingProductsToSummitSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(
                name: "AccompanyingConsumptiveProduct",
                schema: "Exhibition",
                newName: "AccompanyingConsumptiveProduct",
                newSchema: "Summit");

            migrationBuilder.RenameTable(
                name: "AccompanyingCommercialProduct",
                schema: "Exhibition",
                newName: "AccompanyingCommercialProduct",
                newSchema: "Summit");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(
                name: "AccompanyingConsumptiveProduct",
                schema: "Summit",
                newName: "AccompanyingConsumptiveProduct",
                newSchema: "Exhibition");

            migrationBuilder.RenameTable(
                name: "AccompanyingCommercialProduct",
                schema: "Summit",
                newName: "AccompanyingCommercialProduct",
                newSchema: "Exhibition");
        }
    }
}
