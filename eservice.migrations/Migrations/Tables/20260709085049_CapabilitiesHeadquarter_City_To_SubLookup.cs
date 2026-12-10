using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class CapabilitiesHeadquarter_City_To_SubLookup : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CapabilitiesHeadquarter_Lookup_FKCityId",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter");

            // Legacy rows stored top-level CITY Lookup ids; the column now holds region->city SubLookup
            // ids. Remap every row to the SubLookup city with the same Arabic/English name so
            // previously-registered venues keep resolving in the location DDLs.
            migrationBuilder.Sql(
                @"UPDATE hq
                  SET hq.FKCityId = m.NewCityId
                  FROM [Accounts].[CapabilitiesHeadquarter] hq
                  JOIN [Lookup].[Lookup] l ON l.Id = hq.FKCityId
                  CROSS APPLY (
                      SELECT MIN(s.Id) AS NewCityId
                      FROM [Lookup].[SubLookup] s
                      WHERE s.SubLookupAr = l.LookupAr OR s.SubLookupEn = l.LookupEn
                  ) m
                  WHERE m.NewCityId IS NOT NULL");

            // Rows whose old id has no name match (or no Lookup row at all) cannot be resolved to a
            // real city; park them on an existing SubLookup so the FK can be created. These venues
            // must have their city re-selected once via the edit flow.
            migrationBuilder.Sql(
                @"UPDATE hq
                  SET hq.FKCityId = (SELECT MIN(Id) FROM [Lookup].[SubLookup])
                  FROM [Accounts].[CapabilitiesHeadquarter] hq
                  WHERE NOT EXISTS (SELECT 1 FROM [Lookup].[SubLookup] s WHERE s.Id = hq.FKCityId)");

            migrationBuilder.AddForeignKey(
                name: "FK_CapabilitiesHeadquarter_SubLookup_FKCityId",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                column: "FKCityId",
                principalSchema: "Lookup",
                principalTable: "SubLookup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CapabilitiesHeadquarter_SubLookup_FKCityId",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter");

            migrationBuilder.AddForeignKey(
                name: "FK_CapabilitiesHeadquarter_Lookup_FKCityId",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                column: "FKCityId",
                principalSchema: "Lookup",
                principalTable: "Lookup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
