using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class fixingRelationsInApplicationInbox : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ApplicationInboxRequest_City_FkCityId",
                schema: "Services",
                table: "ApplicationInboxRequest");

            migrationBuilder.DropForeignKey(
                name: "FK_ApplicationInboxRequest_Region_FkRegionId",
                schema: "Services",
                table: "ApplicationInboxRequest");

            migrationBuilder.AddForeignKey(
                name: "FK_ApplicationInboxRequest_Lookup_FkRegionId",
                schema: "Services",
                table: "ApplicationInboxRequest",
                column: "FkRegionId",
                principalSchema: "Lookup",
                principalTable: "Lookup",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ApplicationInboxRequest_SubLookup_FkCityId",
                schema: "Services",
                table: "ApplicationInboxRequest",
                column: "FkCityId",
                principalSchema: "Lookup",
                principalTable: "SubLookup",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ApplicationInboxRequest_Lookup_FkRegionId",
                schema: "Services",
                table: "ApplicationInboxRequest");

            migrationBuilder.DropForeignKey(
                name: "FK_ApplicationInboxRequest_SubLookup_FkCityId",
                schema: "Services",
                table: "ApplicationInboxRequest");

            migrationBuilder.AddForeignKey(
                name: "FK_ApplicationInboxRequest_City_FkCityId",
                schema: "Services",
                table: "ApplicationInboxRequest",
                column: "FkCityId",
                principalSchema: "Lookup",
                principalTable: "City",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ApplicationInboxRequest_Region_FkRegionId",
                schema: "Services",
                table: "ApplicationInboxRequest",
                column: "FkRegionId",
                principalSchema: "Lookup",
                principalTable: "Region",
                principalColumn: "Id");
        }
    }
}
