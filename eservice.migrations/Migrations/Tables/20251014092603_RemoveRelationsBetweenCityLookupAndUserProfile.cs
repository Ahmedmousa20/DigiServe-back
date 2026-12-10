using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class RemoveRelationsBetweenCityLookupAndUserProfile : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserProfiles_City_FkCityId",
                table: "AspNetUserProfiles");

            migrationBuilder.DropIndex(
                name: "IX_AspNetUserProfiles_FkCityId",
                table: "AspNetUserProfiles");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserProfiles_FkCityId",
                table: "AspNetUserProfiles",
                column: "FkCityId");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserProfiles_City_FkCityId",
                table: "AspNetUserProfiles",
                column: "FkCityId",
                principalSchema: "Lookup",
                principalTable: "City",
                principalColumn: "Id");
        }
    }
}
