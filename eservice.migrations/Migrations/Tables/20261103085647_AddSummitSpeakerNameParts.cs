using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class AddSummitSpeakerNameParts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FirstName",
                schema: "Summit",
                table: "SeminarExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LastName",
                schema: "Summit",
                table: "SeminarExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SecondName",
                schema: "Summit",
                table: "SeminarExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ThirdName",
                schema: "Summit",
                table: "SeminarExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FirstName",
                schema: "Summit",
                table: "ForumExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LastName",
                schema: "Summit",
                table: "ForumExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SecondName",
                schema: "Summit",
                table: "ForumExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ThirdName",
                schema: "Summit",
                table: "ForumExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FirstName",
                schema: "Summit",
                table: "ConferenceExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LastName",
                schema: "Summit",
                table: "ConferenceExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SecondName",
                schema: "Summit",
                table: "ConferenceExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ThirdName",
                schema: "Summit",
                table: "ConferenceExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FirstName",
                schema: "Summit",
                table: "AccompanyingConsumptiveExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LastName",
                schema: "Summit",
                table: "AccompanyingConsumptiveExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SecondName",
                schema: "Summit",
                table: "AccompanyingConsumptiveExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ThirdName",
                schema: "Summit",
                table: "AccompanyingConsumptiveExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FirstName",
                schema: "Summit",
                table: "AccompanyingCommercialExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LastName",
                schema: "Summit",
                table: "AccompanyingCommercialExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SecondName",
                schema: "Summit",
                table: "AccompanyingCommercialExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ThirdName",
                schema: "Summit",
                table: "AccompanyingCommercialExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FirstName",
                schema: "Summit",
                table: "SeminarExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "LastName",
                schema: "Summit",
                table: "SeminarExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "SecondName",
                schema: "Summit",
                table: "SeminarExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "ThirdName",
                schema: "Summit",
                table: "SeminarExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "FirstName",
                schema: "Summit",
                table: "ForumExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "LastName",
                schema: "Summit",
                table: "ForumExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "SecondName",
                schema: "Summit",
                table: "ForumExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "ThirdName",
                schema: "Summit",
                table: "ForumExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "FirstName",
                schema: "Summit",
                table: "ConferenceExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "LastName",
                schema: "Summit",
                table: "ConferenceExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "SecondName",
                schema: "Summit",
                table: "ConferenceExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "ThirdName",
                schema: "Summit",
                table: "ConferenceExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "FirstName",
                schema: "Summit",
                table: "AccompanyingConsumptiveExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "LastName",
                schema: "Summit",
                table: "AccompanyingConsumptiveExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "SecondName",
                schema: "Summit",
                table: "AccompanyingConsumptiveExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "ThirdName",
                schema: "Summit",
                table: "AccompanyingConsumptiveExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "FirstName",
                schema: "Summit",
                table: "AccompanyingCommercialExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "LastName",
                schema: "Summit",
                table: "AccompanyingCommercialExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "SecondName",
                schema: "Summit",
                table: "AccompanyingCommercialExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "ThirdName",
                schema: "Summit",
                table: "AccompanyingCommercialExternalSpeaker");
        }
    }
}
