using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class ExternalSpeakr : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ExternalSpeaker_Country_CountryId",
                schema: "Service",
                table: "ExternalSpeaker");

            migrationBuilder.DropForeignKey(
                name: "FK_ExternalSpeaker_Lookup_LookupId",
                schema: "Service",
                table: "ExternalSpeaker");

            migrationBuilder.DropForeignKey(
                name: "FK_ExternalSpeaker_Nationality_NationalityId",
                schema: "Service",
                table: "ExternalSpeaker");

            migrationBuilder.DropIndex(
                name: "IX_ExternalSpeaker_LookupId",
                schema: "Service",
                table: "ExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "HasSpeaker",
                schema: "Service",
                table: "ExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "LookupId",
                schema: "Service",
                table: "ExternalSpeaker");

            migrationBuilder.RenameColumn(
                name: "SpeakerPhoneNumber",
                schema: "Service",
                table: "ExternalSpeaker",
                newName: "PhoneNumber");

            migrationBuilder.RenameColumn(
                name: "SpeakerDocumentNumber",
                schema: "Service",
                table: "ExternalSpeaker",
                newName: "DocumentNumber");

            migrationBuilder.AddColumn<string>(
                name: "ExternalMessage",
                schema: "Services",
                table: "RequestActionLog",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "InternalMessage",
                schema: "Services",
                table: "RequestActionLog",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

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
                name: "FK_ExternalSpeaker_Lookup_NationalityId",
                schema: "Service",
                table: "ExternalSpeaker",
                column: "NationalityId",
                principalSchema: "Lookup",
                principalTable: "Lookup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ExternalSpeaker_Lookup_CountryId",
                schema: "Service",
                table: "ExternalSpeaker");

            migrationBuilder.DropForeignKey(
                name: "FK_ExternalSpeaker_Lookup_NationalityId",
                schema: "Service",
                table: "ExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "ExternalMessage",
                schema: "Services",
                table: "RequestActionLog");

            migrationBuilder.DropColumn(
                name: "InternalMessage",
                schema: "Services",
                table: "RequestActionLog");

            migrationBuilder.RenameColumn(
                name: "PhoneNumber",
                schema: "Service",
                table: "ExternalSpeaker",
                newName: "SpeakerPhoneNumber");

            migrationBuilder.RenameColumn(
                name: "DocumentNumber",
                schema: "Service",
                table: "ExternalSpeaker",
                newName: "SpeakerDocumentNumber");

            migrationBuilder.AddColumn<bool>(
                name: "HasSpeaker",
                schema: "Service",
                table: "ExternalSpeaker",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "LookupId",
                schema: "Service",
                table: "ExternalSpeaker",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_ExternalSpeaker_LookupId",
                schema: "Service",
                table: "ExternalSpeaker",
                column: "LookupId");

            migrationBuilder.AddForeignKey(
                name: "FK_ExternalSpeaker_Country_CountryId",
                schema: "Service",
                table: "ExternalSpeaker",
                column: "CountryId",
                principalSchema: "Lookup",
                principalTable: "Country",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ExternalSpeaker_Lookup_LookupId",
                schema: "Service",
                table: "ExternalSpeaker",
                column: "LookupId",
                principalSchema: "Lookup",
                principalTable: "Lookup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ExternalSpeaker_Nationality_NationalityId",
                schema: "Service",
                table: "ExternalSpeaker",
                column: "NationalityId",
                principalSchema: "Lookup",
                principalTable: "Nationality",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
