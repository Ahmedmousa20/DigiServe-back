using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class AddRelationsBetweenRegionLookupAndUserprofile : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserProfiles_RegionId",
                table: "AspNetUserProfiles",
                column: "RegionId");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserProfiles_Lookup_RegionId",
                table: "AspNetUserProfiles",
                column: "RegionId",
                principalSchema: "Lookup",
                principalTable: "Lookup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserProfiles_Lookup_RegionId",
                table: "AspNetUserProfiles");

            migrationBuilder.DropIndex(
                name: "IX_AspNetUserProfiles_RegionId",
                table: "AspNetUserProfiles");
        }
    }
}
