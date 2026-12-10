using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class add_assignee_for_inbox : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FkCurrentAssigneeUserId",
                schema: "Services",
                table: "ApplicationInboxRequest",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationInboxRequest_FkCurrentAssigneeUserId",
                schema: "Services",
                table: "ApplicationInboxRequest",
                column: "FkCurrentAssigneeUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_ApplicationInboxRequest_AspNetUsers_FkCurrentAssigneeUserId",
                schema: "Services",
                table: "ApplicationInboxRequest",
                column: "FkCurrentAssigneeUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ApplicationInboxRequest_AspNetUsers_FkCurrentAssigneeUserId",
                schema: "Services",
                table: "ApplicationInboxRequest");

            migrationBuilder.DropIndex(
                name: "IX_ApplicationInboxRequest_FkCurrentAssigneeUserId",
                schema: "Services",
                table: "ApplicationInboxRequest");

            migrationBuilder.DropColumn(
                name: "FkCurrentAssigneeUserId",
                schema: "Services",
                table: "ApplicationInboxRequest");
        }
    }
}
