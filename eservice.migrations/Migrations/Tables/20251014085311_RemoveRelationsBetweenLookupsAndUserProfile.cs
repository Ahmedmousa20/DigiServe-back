using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class RemoveRelationsBetweenLookupsAndUserProfile : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserProfiles_Nationality_NationalityId",
                table: "AspNetUserProfiles");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserProfiles_Region_RegionId",
                table: "AspNetUserProfiles");

            migrationBuilder.DropIndex(
                name: "IX_AspNetUserProfiles_NationalityId",
                table: "AspNetUserProfiles");

            migrationBuilder.DropIndex(
                name: "IX_AspNetUserProfiles_RegionId",
                table: "AspNetUserProfiles");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserProfiles_NationalityId",
                table: "AspNetUserProfiles",
                column: "NationalityId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserProfiles_RegionId",
                table: "AspNetUserProfiles",
                column: "RegionId");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserProfiles_Nationality_NationalityId",
                table: "AspNetUserProfiles",
                column: "NationalityId",
                principalSchema: "Lookup",
                principalTable: "Nationality",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserProfiles_Region_RegionId",
                table: "AspNetUserProfiles",
                column: "RegionId",
                principalSchema: "Lookup",
                principalTable: "Region",
                principalColumn: "Id");
        }
    }
}
