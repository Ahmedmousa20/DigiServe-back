using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class EnumValue : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ExternalSpeaker_Lookup_FkDocumentTypeId",
                schema: "Service",
                table: "ExternalSpeaker");

            migrationBuilder.AddForeignKey(
                name: "FK_ExternalSpeaker_EnumValue_FkDocumentTypeId",
                schema: "Service",
                table: "ExternalSpeaker",
                column: "FkDocumentTypeId",
                principalSchema: "Setting",
                principalTable: "EnumValue",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ExternalSpeaker_EnumValue_FkDocumentTypeId",
                schema: "Service",
                table: "ExternalSpeaker");

            migrationBuilder.AddForeignKey(
                name: "FK_ExternalSpeaker_Lookup_FkDocumentTypeId",
                schema: "Service",
                table: "ExternalSpeaker",
                column: "FkDocumentTypeId",
                principalSchema: "Lookup",
                principalTable: "Lookup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
