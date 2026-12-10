using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class LinkedAccount_Refactor_Relation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_LinkedAccount_UserProfileId",
                schema: "Orders",
                table: "LinkedAccount");

            migrationBuilder.CreateIndex(
                name: "IX_LinkedAccount_UserProfileId",
                schema: "Orders",
                table: "LinkedAccount",
                column: "UserProfileId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_LinkedAccount_UserProfileId",
                schema: "Orders",
                table: "LinkedAccount");

            migrationBuilder.CreateIndex(
                name: "IX_LinkedAccount_UserProfileId",
                schema: "Orders",
                table: "LinkedAccount",
                column: "UserProfileId",
                unique: true);
        }
    }
}
