using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class LinkedAccountSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Companies_LinkedAccounts_LinkedAccountId",
                table: "Companies");

            migrationBuilder.DropForeignKey(
                name: "FK_LinkedAccounts_AspNetUserProfiles_CreationUserId",
                table: "LinkedAccounts");

            migrationBuilder.DropForeignKey(
                name: "FK_LinkedAccounts_AspNetUserProfiles_LastUpdateUserId",
                table: "LinkedAccounts");

            migrationBuilder.DropForeignKey(
                name: "FK_LinkedAccounts_AspNetUserProfiles_UserProfileId",
                table: "LinkedAccounts");

            migrationBuilder.DropForeignKey(
                name: "FK_LinkedAccounts_Status_StatusId",
                table: "LinkedAccounts");

            migrationBuilder.DropPrimaryKey(
                name: "PK_LinkedAccounts",
                table: "LinkedAccounts");

            migrationBuilder.EnsureSchema(
                name: "Orders");

            migrationBuilder.RenameTable(
                name: "Companies",
                newName: "Companies",
                newSchema: "Orders");

            migrationBuilder.RenameTable(
                name: "LinkedAccounts",
                newName: "LinkedAccount",
                newSchema: "Orders");

            migrationBuilder.RenameIndex(
                name: "IX_LinkedAccounts_UserProfileId",
                schema: "Orders",
                table: "LinkedAccount",
                newName: "IX_LinkedAccount_UserProfileId");

            migrationBuilder.RenameIndex(
                name: "IX_LinkedAccounts_StatusId",
                schema: "Orders",
                table: "LinkedAccount",
                newName: "IX_LinkedAccount_StatusId");

            migrationBuilder.RenameIndex(
                name: "IX_LinkedAccounts_LastUpdateUserId",
                schema: "Orders",
                table: "LinkedAccount",
                newName: "IX_LinkedAccount_LastUpdateUserId");

            migrationBuilder.RenameIndex(
                name: "IX_LinkedAccounts_CreationUserId",
                schema: "Orders",
                table: "LinkedAccount",
                newName: "IX_LinkedAccount_CreationUserId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_LinkedAccount",
                schema: "Orders",
                table: "LinkedAccount",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Companies_LinkedAccount_LinkedAccountId",
                schema: "Orders",
                table: "Companies",
                column: "LinkedAccountId",
                principalSchema: "Orders",
                principalTable: "LinkedAccount",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_LinkedAccount_AspNetUserProfiles_CreationUserId",
                schema: "Orders",
                table: "LinkedAccount",
                column: "CreationUserId",
                principalTable: "AspNetUserProfiles",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_LinkedAccount_AspNetUserProfiles_LastUpdateUserId",
                schema: "Orders",
                table: "LinkedAccount",
                column: "LastUpdateUserId",
                principalTable: "AspNetUserProfiles",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_LinkedAccount_AspNetUserProfiles_UserProfileId",
                schema: "Orders",
                table: "LinkedAccount",
                column: "UserProfileId",
                principalTable: "AspNetUserProfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_LinkedAccount_Status_StatusId",
                schema: "Orders",
                table: "LinkedAccount",
                column: "StatusId",
                principalSchema: "Lookup",
                principalTable: "Status",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Companies_LinkedAccount_LinkedAccountId",
                schema: "Orders",
                table: "Companies");

            migrationBuilder.DropForeignKey(
                name: "FK_LinkedAccount_AspNetUserProfiles_CreationUserId",
                schema: "Orders",
                table: "LinkedAccount");

            migrationBuilder.DropForeignKey(
                name: "FK_LinkedAccount_AspNetUserProfiles_LastUpdateUserId",
                schema: "Orders",
                table: "LinkedAccount");

            migrationBuilder.DropForeignKey(
                name: "FK_LinkedAccount_AspNetUserProfiles_UserProfileId",
                schema: "Orders",
                table: "LinkedAccount");

            migrationBuilder.DropForeignKey(
                name: "FK_LinkedAccount_Status_StatusId",
                schema: "Orders",
                table: "LinkedAccount");

            migrationBuilder.DropPrimaryKey(
                name: "PK_LinkedAccount",
                schema: "Orders",
                table: "LinkedAccount");

            migrationBuilder.RenameTable(
                name: "Companies",
                schema: "Orders",
                newName: "Companies");

            migrationBuilder.RenameTable(
                name: "LinkedAccount",
                schema: "Orders",
                newName: "LinkedAccounts");

            migrationBuilder.RenameIndex(
                name: "IX_LinkedAccount_UserProfileId",
                table: "LinkedAccounts",
                newName: "IX_LinkedAccounts_UserProfileId");

            migrationBuilder.RenameIndex(
                name: "IX_LinkedAccount_StatusId",
                table: "LinkedAccounts",
                newName: "IX_LinkedAccounts_StatusId");

            migrationBuilder.RenameIndex(
                name: "IX_LinkedAccount_LastUpdateUserId",
                table: "LinkedAccounts",
                newName: "IX_LinkedAccounts_LastUpdateUserId");

            migrationBuilder.RenameIndex(
                name: "IX_LinkedAccount_CreationUserId",
                table: "LinkedAccounts",
                newName: "IX_LinkedAccounts_CreationUserId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_LinkedAccounts",
                table: "LinkedAccounts",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Companies_LinkedAccounts_LinkedAccountId",
                table: "Companies",
                column: "LinkedAccountId",
                principalTable: "LinkedAccounts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_LinkedAccounts_AspNetUserProfiles_CreationUserId",
                table: "LinkedAccounts",
                column: "CreationUserId",
                principalTable: "AspNetUserProfiles",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_LinkedAccounts_AspNetUserProfiles_LastUpdateUserId",
                table: "LinkedAccounts",
                column: "LastUpdateUserId",
                principalTable: "AspNetUserProfiles",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_LinkedAccounts_AspNetUserProfiles_UserProfileId",
                table: "LinkedAccounts",
                column: "UserProfileId",
                principalTable: "AspNetUserProfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_LinkedAccounts_Status_StatusId",
                table: "LinkedAccounts",
                column: "StatusId",
                principalSchema: "Lookup",
                principalTable: "Status",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
