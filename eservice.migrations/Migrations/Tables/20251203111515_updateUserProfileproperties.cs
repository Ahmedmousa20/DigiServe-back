using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class updateUserProfileproperties : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserProfiles_NationalityId",
                table: "AspNetUserProfiles",
                column: "NationalityId");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserProfiles_Lookup_NationalityId",
                table: "AspNetUserProfiles",
                column: "NationalityId",
                principalSchema: "Lookup",
                principalTable: "Lookup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserProfiles_Lookup_NationalityId",
                table: "AspNetUserProfiles");

            migrationBuilder.DropIndex(
                name: "IX_AspNetUserProfiles_NationalityId",
                table: "AspNetUserProfiles");
        }
    }
}
