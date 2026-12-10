using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class addFkUserIdToInternalUserProfileTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FkUserId",
                table: "AspNetInternalUserProfile",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetInternalUserProfile_FkUserId",
                table: "AspNetInternalUserProfile",
                column: "FkUserId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetInternalUserProfile_AspNetUsers_FkUserId",
                table: "AspNetInternalUserProfile",
                column: "FkUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetInternalUserProfile_AspNetUsers_FkUserId",
                table: "AspNetInternalUserProfile");

            migrationBuilder.DropIndex(
                name: "IX_AspNetInternalUserProfile_FkUserId",
                table: "AspNetInternalUserProfile");

            migrationBuilder.DropColumn(
                name: "FkUserId",
                table: "AspNetInternalUserProfile");
        }
    }
}
