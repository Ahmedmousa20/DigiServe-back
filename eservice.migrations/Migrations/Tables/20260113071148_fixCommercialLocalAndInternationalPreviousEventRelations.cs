using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class fixCommercialLocalAndInternationalPreviousEventRelations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CommercialInternationalPreviousEventLocation_SubLookup_FkCountryId",
                schema: "Exhibition",
                table: "CommercialInternationalPreviousEventLocation");

            migrationBuilder.DropForeignKey(
                name: "FK_CommercialLocalPreviousEventLocation_SubLookup_FkCityId",
                schema: "Exhibition",
                table: "CommercialLocalPreviousEventLocation");

            migrationBuilder.AddForeignKey(
                name: "FK_CommercialInternationalPreviousEventLocation_Lookup_FkCountryId",
                schema: "Exhibition",
                table: "CommercialInternationalPreviousEventLocation",
                column: "FkCountryId",
                principalSchema: "Lookup",
                principalTable: "Lookup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CommercialLocalPreviousEventLocation_Lookup_FkCityId",
                schema: "Exhibition",
                table: "CommercialLocalPreviousEventLocation",
                column: "FkCityId",
                principalSchema: "Lookup",
                principalTable: "Lookup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CommercialInternationalPreviousEventLocation_Lookup_FkCountryId",
                schema: "Exhibition",
                table: "CommercialInternationalPreviousEventLocation");

            migrationBuilder.DropForeignKey(
                name: "FK_CommercialLocalPreviousEventLocation_Lookup_FkCityId",
                schema: "Exhibition",
                table: "CommercialLocalPreviousEventLocation");

            migrationBuilder.AddForeignKey(
                name: "FK_CommercialInternationalPreviousEventLocation_SubLookup_FkCountryId",
                schema: "Exhibition",
                table: "CommercialInternationalPreviousEventLocation",
                column: "FkCountryId",
                principalSchema: "Lookup",
                principalTable: "SubLookup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CommercialLocalPreviousEventLocation_SubLookup_FkCityId",
                schema: "Exhibition",
                table: "CommercialLocalPreviousEventLocation",
                column: "FkCityId",
                principalSchema: "Lookup",
                principalTable: "SubLookup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
