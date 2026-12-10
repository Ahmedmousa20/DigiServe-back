using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class MakingLinkedAccountNullable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LinkedAccount_AspNetUserProfiles_UserProfileId",
                schema: "Accounts",
                table: "LinkedAccount");

            migrationBuilder.AlterColumn<int>(
                name: "UserProfileId",
                schema: "Accounts",
                table: "LinkedAccount",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_LinkedAccount_AspNetUserProfiles_UserProfileId",
                schema: "Accounts",
                table: "LinkedAccount",
                column: "UserProfileId",
                principalTable: "AspNetUserProfiles",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LinkedAccount_AspNetUserProfiles_UserProfileId",
                schema: "Accounts",
                table: "LinkedAccount");

            migrationBuilder.AlterColumn<int>(
                name: "UserProfileId",
                schema: "Accounts",
                table: "LinkedAccount",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_LinkedAccount_AspNetUserProfiles_UserProfileId",
                schema: "Accounts",
                table: "LinkedAccount",
                column: "UserProfileId",
                principalTable: "AspNetUserProfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
