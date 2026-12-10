using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class updateNoteTemplatepropertiesAddFKServiceId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ServiceId",
                schema: "Lookup",
                table: "NoteTemplate",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_NoteTemplate_ServiceId",
                schema: "Lookup",
                table: "NoteTemplate",
                column: "ServiceId");

            migrationBuilder.AddForeignKey(
                name: "FK_NoteTemplate_Service_ServiceId",
                schema: "Lookup",
                table: "NoteTemplate",
                column: "ServiceId",
                principalSchema: "Master",
                principalTable: "Service",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_NoteTemplate_Service_ServiceId",
                schema: "Lookup",
                table: "NoteTemplate");

            migrationBuilder.DropIndex(
                name: "IX_NoteTemplate_ServiceId",
                schema: "Lookup",
                table: "NoteTemplate");

            migrationBuilder.DropColumn(
                name: "ServiceId",
                schema: "Lookup",
                table: "NoteTemplate");
        }
    }
}
