using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class addingColumnFkLinkedAccountIdInApplicationInbox : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ApplicationInboxRequest_CapabilitiesHeadquarter_FkLocationId",
                schema: "Services",
                table: "ApplicationInboxRequest");

            migrationBuilder.AddColumn<int>(
                name: "FkLinkedAccountId",
                schema: "Services",
                table: "ApplicationInboxRequest",
                type: "int",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ApplicationInboxRequest_EnumValue_FkLocationId",
                schema: "Services",
                table: "ApplicationInboxRequest",
                column: "FkLocationId",
                principalSchema: "Setting",
                principalTable: "EnumValue",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ApplicationInboxRequest_EnumValue_FkLocationId",
                schema: "Services",
                table: "ApplicationInboxRequest");

            migrationBuilder.DropColumn(
                name: "FkLinkedAccountId",
                schema: "Services",
                table: "ApplicationInboxRequest");

            migrationBuilder.AddForeignKey(
                name: "FK_ApplicationInboxRequest_CapabilitiesHeadquarter_FkLocationId",
                schema: "Services",
                table: "ApplicationInboxRequest",
                column: "FkLocationId",
                principalSchema: "Accounts",
                principalTable: "CapabilitiesHeadquarter",
                principalColumn: "Id");
        }
    }
}
