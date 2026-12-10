using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class AddRelationsBetweenLookupsAndUserprofile : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserProfiles_EducationLevelId",
                table: "AspNetUserProfiles",
                column: "EducationLevelId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserProfiles_FkCityId",
                table: "AspNetUserProfiles",
                column: "FkCityId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserProfiles_FkGenderId",
                table: "AspNetUserProfiles",
                column: "FkGenderId");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserProfiles_Lookup_EducationLevelId",
                table: "AspNetUserProfiles",
                column: "EducationLevelId",
                principalSchema: "Lookup",
                principalTable: "Lookup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserProfiles_Lookup_FkCityId",
                table: "AspNetUserProfiles",
                column: "FkCityId",
                principalSchema: "Lookup",
                principalTable: "Lookup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserProfiles_Lookup_FkGenderId",
                table: "AspNetUserProfiles",
                column: "FkGenderId",
                principalSchema: "Lookup",
                principalTable: "Lookup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserProfiles_Lookup_EducationLevelId",
                table: "AspNetUserProfiles");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserProfiles_Lookup_FkCityId",
                table: "AspNetUserProfiles");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserProfiles_Lookup_FkGenderId",
                table: "AspNetUserProfiles");

            migrationBuilder.DropIndex(
                name: "IX_AspNetUserProfiles_EducationLevelId",
                table: "AspNetUserProfiles");

            migrationBuilder.DropIndex(
                name: "IX_AspNetUserProfiles_FkCityId",
                table: "AspNetUserProfiles");

            migrationBuilder.DropIndex(
                name: "IX_AspNetUserProfiles_FkGenderId",
                table: "AspNetUserProfiles");
        }
    }
}
