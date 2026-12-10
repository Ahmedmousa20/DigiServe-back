using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.tables
{
    /// <inheritdoc />
    public partial class fkExternalSpeaker : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ExternalSpeaker_Lookup_CountryId",
                schema: "Service",
                table: "ExternalSpeaker");

            migrationBuilder.DropForeignKey(
                name: "FK_ExternalSpeaker_Lookup_DocumentTypeId",
                schema: "Service",
                table: "ExternalSpeaker");

            migrationBuilder.DropForeignKey(
                name: "FK_ExternalSpeaker_Lookup_NationalityId",
                schema: "Service",
                table: "ExternalSpeaker");

            migrationBuilder.RenameColumn(
                name: "NationalityId",
                schema: "Service",
                table: "ExternalSpeaker",
                newName: "FkNationalityId");

            migrationBuilder.RenameColumn(
                name: "DocumentTypeId",
                schema: "Service",
                table: "ExternalSpeaker",
                newName: "FkDocumentTypeId");

            migrationBuilder.RenameColumn(
                name: "CountryId",
                schema: "Service",
                table: "ExternalSpeaker",
                newName: "FkCountryId");

            migrationBuilder.RenameIndex(
                name: "IX_ExternalSpeaker_NationalityId",
                schema: "Service",
                table: "ExternalSpeaker",
                newName: "IX_ExternalSpeaker_FkNationalityId");

            migrationBuilder.RenameIndex(
                name: "IX_ExternalSpeaker_DocumentTypeId",
                schema: "Service",
                table: "ExternalSpeaker",
                newName: "IX_ExternalSpeaker_FkDocumentTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_ExternalSpeaker_CountryId",
                schema: "Service",
                table: "ExternalSpeaker",
                newName: "IX_ExternalSpeaker_FkCountryId");

            migrationBuilder.AddForeignKey(
                name: "FK_ExternalSpeaker_Lookup_FkCountryId",
                schema: "Service",
                table: "ExternalSpeaker",
                column: "FkCountryId",
                principalSchema: "Lookup",
                principalTable: "Lookup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ExternalSpeaker_Lookup_FkDocumentTypeId",
                schema: "Service",
                table: "ExternalSpeaker",
                column: "FkDocumentTypeId",
                principalSchema: "Lookup",
                principalTable: "Lookup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ExternalSpeaker_Lookup_FkNationalityId",
                schema: "Service",
                table: "ExternalSpeaker",
                column: "FkNationalityId",
                principalSchema: "Lookup",
                principalTable: "Lookup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ExternalSpeaker_Lookup_FkCountryId",
                schema: "Service",
                table: "ExternalSpeaker");

            migrationBuilder.DropForeignKey(
                name: "FK_ExternalSpeaker_Lookup_FkDocumentTypeId",
                schema: "Service",
                table: "ExternalSpeaker");

            migrationBuilder.DropForeignKey(
                name: "FK_ExternalSpeaker_Lookup_FkNationalityId",
                schema: "Service",
                table: "ExternalSpeaker");

            migrationBuilder.RenameColumn(
                name: "FkNationalityId",
                schema: "Service",
                table: "ExternalSpeaker",
                newName: "NationalityId");

            migrationBuilder.RenameColumn(
                name: "FkDocumentTypeId",
                schema: "Service",
                table: "ExternalSpeaker",
                newName: "DocumentTypeId");

            migrationBuilder.RenameColumn(
                name: "FkCountryId",
                schema: "Service",
                table: "ExternalSpeaker",
                newName: "CountryId");

            migrationBuilder.RenameIndex(
                name: "IX_ExternalSpeaker_FkNationalityId",
                schema: "Service",
                table: "ExternalSpeaker",
                newName: "IX_ExternalSpeaker_NationalityId");

            migrationBuilder.RenameIndex(
                name: "IX_ExternalSpeaker_FkDocumentTypeId",
                schema: "Service",
                table: "ExternalSpeaker",
                newName: "IX_ExternalSpeaker_DocumentTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_ExternalSpeaker_FkCountryId",
                schema: "Service",
                table: "ExternalSpeaker",
                newName: "IX_ExternalSpeaker_CountryId");

            migrationBuilder.AddForeignKey(
                name: "FK_ExternalSpeaker_Lookup_CountryId",
                schema: "Service",
                table: "ExternalSpeaker",
                column: "CountryId",
                principalSchema: "Lookup",
                principalTable: "Lookup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ExternalSpeaker_Lookup_DocumentTypeId",
                schema: "Service",
                table: "ExternalSpeaker",
                column: "DocumentTypeId",
                principalSchema: "Lookup",
                principalTable: "Lookup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ExternalSpeaker_Lookup_NationalityId",
                schema: "Service",
                table: "ExternalSpeaker",
                column: "NationalityId",
                principalSchema: "Lookup",
                principalTable: "Lookup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
