using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class addingMissingColumnsInApplicationInbox : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "FkCityId",
                schema: "Services",
                table: "ApplicationInboxRequest",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "FkLocationId",
                schema: "Services",
                table: "ApplicationInboxRequest",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "FkRegionId",
                schema: "Services",
                table: "ApplicationInboxRequest",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationInboxRequest_FkCityId",
                schema: "Services",
                table: "ApplicationInboxRequest",
                column: "FkCityId");

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationInboxRequest_FkLocationId",
                schema: "Services",
                table: "ApplicationInboxRequest",
                column: "FkLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationInboxRequest_FkRegionId",
                schema: "Services",
                table: "ApplicationInboxRequest",
                column: "FkRegionId");

            migrationBuilder.AddForeignKey(
                name: "FK_ApplicationInboxRequest_CapabilitiesHeadquarter_FkLocationId",
                schema: "Services",
                table: "ApplicationInboxRequest",
                column: "FkLocationId",
                principalSchema: "Accounts",
                principalTable: "CapabilitiesHeadquarter",
                principalColumn: "Id");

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ApplicationInboxRequest_CapabilitiesHeadquarter_FkLocationId",
                schema: "Services",
                table: "ApplicationInboxRequest");

            migrationBuilder.DropForeignKey(
                name: "FK_ApplicationInboxRequest_City_FkCityId",
                schema: "Services",
                table: "ApplicationInboxRequest");

            migrationBuilder.DropForeignKey(
                name: "FK_ApplicationInboxRequest_Region_FkRegionId",
                schema: "Services",
                table: "ApplicationInboxRequest");

            migrationBuilder.DropIndex(
                name: "IX_ApplicationInboxRequest_FkCityId",
                schema: "Services",
                table: "ApplicationInboxRequest");

            migrationBuilder.DropIndex(
                name: "IX_ApplicationInboxRequest_FkLocationId",
                schema: "Services",
                table: "ApplicationInboxRequest");

            migrationBuilder.DropIndex(
                name: "IX_ApplicationInboxRequest_FkRegionId",
                schema: "Services",
                table: "ApplicationInboxRequest");

            migrationBuilder.DropColumn(
                name: "FkCityId",
                schema: "Services",
                table: "ApplicationInboxRequest");

            migrationBuilder.DropColumn(
                name: "FkLocationId",
                schema: "Services",
                table: "ApplicationInboxRequest");

            migrationBuilder.DropColumn(
                name: "FkRegionId",
                schema: "Services",
                table: "ApplicationInboxRequest");
        }
    }
}
