using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class addSpeakerNameArAndEnToSummitInternalSpeaker : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SpeakerName",
                schema: "Summit",
                table: "SeminarInternalSpeaker");

            migrationBuilder.DropColumn(
                name: "SpeakerName",
                schema: "Summit",
                table: "ForumInternalSpeaker");

            migrationBuilder.DropColumn(
                name: "SpeakerName",
                schema: "Summit",
                table: "ConferenceInternalSpeaker");

            migrationBuilder.DropColumn(
                name: "SpeakerName",
                schema: "Summit",
                table: "AccompanyingConsumptiveInternalSpeaker");

            migrationBuilder.DropColumn(
                name: "SpeakerName",
                schema: "Summit",
                table: "AccompanyingCommercialInternalSpeaker");

            migrationBuilder.AddColumn<string>(
                name: "Phone",
                schema: "Summit",
                table: "SeminarInternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SpeakerNameAr",
                schema: "Summit",
                table: "SeminarInternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SpeakerNameEn",
                schema: "Summit",
                table: "SeminarInternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Phone",
                schema: "Summit",
                table: "ForumInternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SpeakerNameAr",
                schema: "Summit",
                table: "ForumInternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SpeakerNameEn",
                schema: "Summit",
                table: "ForumInternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Phone",
                schema: "Summit",
                table: "ConferenceInternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SpeakerNameAr",
                schema: "Summit",
                table: "ConferenceInternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SpeakerNameEn",
                schema: "Summit",
                table: "ConferenceInternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Phone",
                schema: "Summit",
                table: "AccompanyingConsumptiveInternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SpeakerNameAr",
                schema: "Summit",
                table: "AccompanyingConsumptiveInternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SpeakerNameEn",
                schema: "Summit",
                table: "AccompanyingConsumptiveInternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Phone",
                schema: "Summit",
                table: "AccompanyingCommercialInternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SpeakerNameAr",
                schema: "Summit",
                table: "AccompanyingCommercialInternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SpeakerNameEn",
                schema: "Summit",
                table: "AccompanyingCommercialInternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Phone",
                schema: "Summit",
                table: "SeminarInternalSpeaker");

            migrationBuilder.DropColumn(
                name: "SpeakerNameAr",
                schema: "Summit",
                table: "SeminarInternalSpeaker");

            migrationBuilder.DropColumn(
                name: "SpeakerNameEn",
                schema: "Summit",
                table: "SeminarInternalSpeaker");

            migrationBuilder.DropColumn(
                name: "Phone",
                schema: "Summit",
                table: "ForumInternalSpeaker");

            migrationBuilder.DropColumn(
                name: "SpeakerNameAr",
                schema: "Summit",
                table: "ForumInternalSpeaker");

            migrationBuilder.DropColumn(
                name: "SpeakerNameEn",
                schema: "Summit",
                table: "ForumInternalSpeaker");

            migrationBuilder.DropColumn(
                name: "Phone",
                schema: "Summit",
                table: "ConferenceInternalSpeaker");

            migrationBuilder.DropColumn(
                name: "SpeakerNameAr",
                schema: "Summit",
                table: "ConferenceInternalSpeaker");

            migrationBuilder.DropColumn(
                name: "SpeakerNameEn",
                schema: "Summit",
                table: "ConferenceInternalSpeaker");

            migrationBuilder.DropColumn(
                name: "Phone",
                schema: "Summit",
                table: "AccompanyingConsumptiveInternalSpeaker");

            migrationBuilder.DropColumn(
                name: "SpeakerNameAr",
                schema: "Summit",
                table: "AccompanyingConsumptiveInternalSpeaker");

            migrationBuilder.DropColumn(
                name: "SpeakerNameEn",
                schema: "Summit",
                table: "AccompanyingConsumptiveInternalSpeaker");

            migrationBuilder.DropColumn(
                name: "Phone",
                schema: "Summit",
                table: "AccompanyingCommercialInternalSpeaker");

            migrationBuilder.DropColumn(
                name: "SpeakerNameAr",
                schema: "Summit",
                table: "AccompanyingCommercialInternalSpeaker");

            migrationBuilder.DropColumn(
                name: "SpeakerNameEn",
                schema: "Summit",
                table: "AccompanyingCommercialInternalSpeaker");

            migrationBuilder.AddColumn<string>(
                name: "SpeakerName",
                schema: "Summit",
                table: "SeminarInternalSpeaker",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "SpeakerName",
                schema: "Summit",
                table: "ForumInternalSpeaker",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "SpeakerName",
                schema: "Summit",
                table: "ConferenceInternalSpeaker",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "SpeakerName",
                schema: "Summit",
                table: "AccompanyingConsumptiveInternalSpeaker",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "SpeakerName",
                schema: "Summit",
                table: "AccompanyingCommercialInternalSpeaker",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
