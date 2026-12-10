using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class Workshop_Updates_Company : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Hall_CapabilitiesHeadquarter_CapabilitiesHeadquarterId",
                schema: "Accounts",
                table: "Hall");

            migrationBuilder.DropForeignKey(
                name: "FK_Workshop_Companies_FKCompanyId",
                schema: "Meetings",
                table: "Workshop");

            migrationBuilder.DropIndex(
                name: "IX_Hall_CapabilitiesHeadquarterId",
                schema: "Accounts",
                table: "Hall");

            migrationBuilder.DropColumn(
                name: "CapabilitiesHeadquarterId",
                schema: "Accounts",
                table: "Hall");

            migrationBuilder.RenameColumn(
                name: "FKCompanyId",
                schema: "Meetings",
                table: "Workshop",
                newName: "FKLinkedAccountId");

            migrationBuilder.RenameIndex(
                name: "IX_Workshop_FKCompanyId",
                schema: "Meetings",
                table: "Workshop",
                newName: "IX_Workshop_FKLinkedAccountId");

            migrationBuilder.AddColumn<int>(
                name: "FKCapabilitiesHeadquarterId",
                schema: "Accounts",
                table: "Hall",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Hall_FKCapabilitiesHeadquarterId",
                schema: "Accounts",
                table: "Hall",
                column: "FKCapabilitiesHeadquarterId");

            migrationBuilder.AddForeignKey(
                name: "FK_Hall_CapabilitiesHeadquarter_FKCapabilitiesHeadquarterId",
                schema: "Accounts",
                table: "Hall",
                column: "FKCapabilitiesHeadquarterId",
                principalSchema: "Accounts",
                principalTable: "CapabilitiesHeadquarter",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Workshop_LinkedAccount_FKLinkedAccountId",
                schema: "Meetings",
                table: "Workshop",
                column: "FKLinkedAccountId",
                principalSchema: "Accounts",
                principalTable: "LinkedAccount",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Hall_CapabilitiesHeadquarter_FKCapabilitiesHeadquarterId",
                schema: "Accounts",
                table: "Hall");

            migrationBuilder.DropForeignKey(
                name: "FK_Workshop_LinkedAccount_FKLinkedAccountId",
                schema: "Meetings",
                table: "Workshop");

            migrationBuilder.DropIndex(
                name: "IX_Hall_FKCapabilitiesHeadquarterId",
                schema: "Accounts",
                table: "Hall");

            migrationBuilder.DropColumn(
                name: "FKCapabilitiesHeadquarterId",
                schema: "Accounts",
                table: "Hall");

            migrationBuilder.RenameColumn(
                name: "FKLinkedAccountId",
                schema: "Meetings",
                table: "Workshop",
                newName: "FKCompanyId");

            migrationBuilder.RenameIndex(
                name: "IX_Workshop_FKLinkedAccountId",
                schema: "Meetings",
                table: "Workshop",
                newName: "IX_Workshop_FKCompanyId");

            migrationBuilder.AddColumn<int>(
                name: "CapabilitiesHeadquarterId",
                schema: "Accounts",
                table: "Hall",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Hall_CapabilitiesHeadquarterId",
                schema: "Accounts",
                table: "Hall",
                column: "CapabilitiesHeadquarterId");

            migrationBuilder.AddForeignKey(
                name: "FK_Hall_CapabilitiesHeadquarter_CapabilitiesHeadquarterId",
                schema: "Accounts",
                table: "Hall",
                column: "CapabilitiesHeadquarterId",
                principalSchema: "Accounts",
                principalTable: "CapabilitiesHeadquarter",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Workshop_Companies_FKCompanyId",
                schema: "Meetings",
                table: "Workshop",
                column: "FKCompanyId",
                principalSchema: "Accounts",
                principalTable: "Companies",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
