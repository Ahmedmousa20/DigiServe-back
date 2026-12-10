using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class addNewColumnsToSpeakersTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AcademicQualifications",
                schema: "Summit",
                table: "SeminarExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AdditionalNumber",
                schema: "Summit",
                table: "SeminarExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BuildingNumber",
                schema: "Summit",
                table: "SeminarExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "City",
                schema: "Summit",
                table: "SeminarExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DateOfBirthHijri",
                schema: "Summit",
                table: "SeminarExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "District",
                schema: "Summit",
                table: "SeminarExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Email",
                schema: "Summit",
                table: "SeminarExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Facebook",
                schema: "Summit",
                table: "SeminarExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "JobTitle",
                schema: "Summit",
                table: "SeminarExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MobileNumber",
                schema: "Summit",
                table: "SeminarExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Notes",
                schema: "Summit",
                table: "SeminarExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OtherSocialMedia",
                schema: "Summit",
                table: "SeminarExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PhoneNumber",
                schema: "Summit",
                table: "SeminarExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PostalCode",
                schema: "Summit",
                table: "SeminarExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Region",
                schema: "Summit",
                table: "SeminarExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Street",
                schema: "Summit",
                table: "SeminarExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Twitter",
                schema: "Summit",
                table: "SeminarExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Workplace",
                schema: "Summit",
                table: "SeminarExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AcademicQualifications",
                schema: "Summit",
                table: "ForumExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AdditionalNumber",
                schema: "Summit",
                table: "ForumExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BuildingNumber",
                schema: "Summit",
                table: "ForumExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "City",
                schema: "Summit",
                table: "ForumExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DateOfBirthHijri",
                schema: "Summit",
                table: "ForumExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "District",
                schema: "Summit",
                table: "ForumExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Email",
                schema: "Summit",
                table: "ForumExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Facebook",
                schema: "Summit",
                table: "ForumExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "JobTitle",
                schema: "Summit",
                table: "ForumExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MobileNumber",
                schema: "Summit",
                table: "ForumExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Notes",
                schema: "Summit",
                table: "ForumExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OtherSocialMedia",
                schema: "Summit",
                table: "ForumExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PhoneNumber",
                schema: "Summit",
                table: "ForumExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PostalCode",
                schema: "Summit",
                table: "ForumExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Region",
                schema: "Summit",
                table: "ForumExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Street",
                schema: "Summit",
                table: "ForumExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Twitter",
                schema: "Summit",
                table: "ForumExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Workplace",
                schema: "Summit",
                table: "ForumExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AcademicQualifications",
                schema: "Summit",
                table: "ConferenceExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AdditionalNumber",
                schema: "Summit",
                table: "ConferenceExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BuildingNumber",
                schema: "Summit",
                table: "ConferenceExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "City",
                schema: "Summit",
                table: "ConferenceExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DateOfBirthHijri",
                schema: "Summit",
                table: "ConferenceExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "District",
                schema: "Summit",
                table: "ConferenceExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Email",
                schema: "Summit",
                table: "ConferenceExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Facebook",
                schema: "Summit",
                table: "ConferenceExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "JobTitle",
                schema: "Summit",
                table: "ConferenceExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MobileNumber",
                schema: "Summit",
                table: "ConferenceExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Notes",
                schema: "Summit",
                table: "ConferenceExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OtherSocialMedia",
                schema: "Summit",
                table: "ConferenceExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PhoneNumber",
                schema: "Summit",
                table: "ConferenceExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PostalCode",
                schema: "Summit",
                table: "ConferenceExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Region",
                schema: "Summit",
                table: "ConferenceExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Street",
                schema: "Summit",
                table: "ConferenceExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Twitter",
                schema: "Summit",
                table: "ConferenceExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Workplace",
                schema: "Summit",
                table: "ConferenceExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AcademicQualifications",
                schema: "Summit",
                table: "AccompanyingConsumptiveExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AdditionalNumber",
                schema: "Summit",
                table: "AccompanyingConsumptiveExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BuildingNumber",
                schema: "Summit",
                table: "AccompanyingConsumptiveExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "City",
                schema: "Summit",
                table: "AccompanyingConsumptiveExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DateOfBirthHijri",
                schema: "Summit",
                table: "AccompanyingConsumptiveExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "District",
                schema: "Summit",
                table: "AccompanyingConsumptiveExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Email",
                schema: "Summit",
                table: "AccompanyingConsumptiveExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Facebook",
                schema: "Summit",
                table: "AccompanyingConsumptiveExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "JobTitle",
                schema: "Summit",
                table: "AccompanyingConsumptiveExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MobileNumber",
                schema: "Summit",
                table: "AccompanyingConsumptiveExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Notes",
                schema: "Summit",
                table: "AccompanyingConsumptiveExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OtherSocialMedia",
                schema: "Summit",
                table: "AccompanyingConsumptiveExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PhoneNumber",
                schema: "Summit",
                table: "AccompanyingConsumptiveExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PostalCode",
                schema: "Summit",
                table: "AccompanyingConsumptiveExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Region",
                schema: "Summit",
                table: "AccompanyingConsumptiveExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Street",
                schema: "Summit",
                table: "AccompanyingConsumptiveExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Twitter",
                schema: "Summit",
                table: "AccompanyingConsumptiveExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Workplace",
                schema: "Summit",
                table: "AccompanyingConsumptiveExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AcademicQualifications",
                schema: "Summit",
                table: "AccompanyingCommercialExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AdditionalNumber",
                schema: "Summit",
                table: "AccompanyingCommercialExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BuildingNumber",
                schema: "Summit",
                table: "AccompanyingCommercialExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "City",
                schema: "Summit",
                table: "AccompanyingCommercialExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DateOfBirthHijri",
                schema: "Summit",
                table: "AccompanyingCommercialExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "District",
                schema: "Summit",
                table: "AccompanyingCommercialExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Email",
                schema: "Summit",
                table: "AccompanyingCommercialExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Facebook",
                schema: "Summit",
                table: "AccompanyingCommercialExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "JobTitle",
                schema: "Summit",
                table: "AccompanyingCommercialExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MobileNumber",
                schema: "Summit",
                table: "AccompanyingCommercialExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Notes",
                schema: "Summit",
                table: "AccompanyingCommercialExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OtherSocialMedia",
                schema: "Summit",
                table: "AccompanyingCommercialExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PhoneNumber",
                schema: "Summit",
                table: "AccompanyingCommercialExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PostalCode",
                schema: "Summit",
                table: "AccompanyingCommercialExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Region",
                schema: "Summit",
                table: "AccompanyingCommercialExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Street",
                schema: "Summit",
                table: "AccompanyingCommercialExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Twitter",
                schema: "Summit",
                table: "AccompanyingCommercialExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Workplace",
                schema: "Summit",
                table: "AccompanyingCommercialExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AcademicQualifications",
                schema: "Summit",
                table: "SeminarExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "AdditionalNumber",
                schema: "Summit",
                table: "SeminarExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "BuildingNumber",
                schema: "Summit",
                table: "SeminarExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "City",
                schema: "Summit",
                table: "SeminarExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "DateOfBirthHijri",
                schema: "Summit",
                table: "SeminarExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "District",
                schema: "Summit",
                table: "SeminarExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "Email",
                schema: "Summit",
                table: "SeminarExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "Facebook",
                schema: "Summit",
                table: "SeminarExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "JobTitle",
                schema: "Summit",
                table: "SeminarExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "MobileNumber",
                schema: "Summit",
                table: "SeminarExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "Notes",
                schema: "Summit",
                table: "SeminarExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "OtherSocialMedia",
                schema: "Summit",
                table: "SeminarExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "PhoneNumber",
                schema: "Summit",
                table: "SeminarExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "PostalCode",
                schema: "Summit",
                table: "SeminarExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "Region",
                schema: "Summit",
                table: "SeminarExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "Street",
                schema: "Summit",
                table: "SeminarExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "Twitter",
                schema: "Summit",
                table: "SeminarExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "Workplace",
                schema: "Summit",
                table: "SeminarExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "AcademicQualifications",
                schema: "Summit",
                table: "ForumExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "AdditionalNumber",
                schema: "Summit",
                table: "ForumExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "BuildingNumber",
                schema: "Summit",
                table: "ForumExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "City",
                schema: "Summit",
                table: "ForumExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "DateOfBirthHijri",
                schema: "Summit",
                table: "ForumExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "District",
                schema: "Summit",
                table: "ForumExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "Email",
                schema: "Summit",
                table: "ForumExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "Facebook",
                schema: "Summit",
                table: "ForumExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "JobTitle",
                schema: "Summit",
                table: "ForumExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "MobileNumber",
                schema: "Summit",
                table: "ForumExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "Notes",
                schema: "Summit",
                table: "ForumExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "OtherSocialMedia",
                schema: "Summit",
                table: "ForumExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "PhoneNumber",
                schema: "Summit",
                table: "ForumExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "PostalCode",
                schema: "Summit",
                table: "ForumExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "Region",
                schema: "Summit",
                table: "ForumExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "Street",
                schema: "Summit",
                table: "ForumExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "Twitter",
                schema: "Summit",
                table: "ForumExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "Workplace",
                schema: "Summit",
                table: "ForumExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "AcademicQualifications",
                schema: "Summit",
                table: "ConferenceExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "AdditionalNumber",
                schema: "Summit",
                table: "ConferenceExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "BuildingNumber",
                schema: "Summit",
                table: "ConferenceExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "City",
                schema: "Summit",
                table: "ConferenceExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "DateOfBirthHijri",
                schema: "Summit",
                table: "ConferenceExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "District",
                schema: "Summit",
                table: "ConferenceExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "Email",
                schema: "Summit",
                table: "ConferenceExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "Facebook",
                schema: "Summit",
                table: "ConferenceExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "JobTitle",
                schema: "Summit",
                table: "ConferenceExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "MobileNumber",
                schema: "Summit",
                table: "ConferenceExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "Notes",
                schema: "Summit",
                table: "ConferenceExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "OtherSocialMedia",
                schema: "Summit",
                table: "ConferenceExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "PhoneNumber",
                schema: "Summit",
                table: "ConferenceExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "PostalCode",
                schema: "Summit",
                table: "ConferenceExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "Region",
                schema: "Summit",
                table: "ConferenceExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "Street",
                schema: "Summit",
                table: "ConferenceExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "Twitter",
                schema: "Summit",
                table: "ConferenceExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "Workplace",
                schema: "Summit",
                table: "ConferenceExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "AcademicQualifications",
                schema: "Summit",
                table: "AccompanyingConsumptiveExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "AdditionalNumber",
                schema: "Summit",
                table: "AccompanyingConsumptiveExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "BuildingNumber",
                schema: "Summit",
                table: "AccompanyingConsumptiveExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "City",
                schema: "Summit",
                table: "AccompanyingConsumptiveExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "DateOfBirthHijri",
                schema: "Summit",
                table: "AccompanyingConsumptiveExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "District",
                schema: "Summit",
                table: "AccompanyingConsumptiveExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "Email",
                schema: "Summit",
                table: "AccompanyingConsumptiveExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "Facebook",
                schema: "Summit",
                table: "AccompanyingConsumptiveExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "JobTitle",
                schema: "Summit",
                table: "AccompanyingConsumptiveExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "MobileNumber",
                schema: "Summit",
                table: "AccompanyingConsumptiveExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "Notes",
                schema: "Summit",
                table: "AccompanyingConsumptiveExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "OtherSocialMedia",
                schema: "Summit",
                table: "AccompanyingConsumptiveExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "PhoneNumber",
                schema: "Summit",
                table: "AccompanyingConsumptiveExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "PostalCode",
                schema: "Summit",
                table: "AccompanyingConsumptiveExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "Region",
                schema: "Summit",
                table: "AccompanyingConsumptiveExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "Street",
                schema: "Summit",
                table: "AccompanyingConsumptiveExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "Twitter",
                schema: "Summit",
                table: "AccompanyingConsumptiveExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "Workplace",
                schema: "Summit",
                table: "AccompanyingConsumptiveExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "AcademicQualifications",
                schema: "Summit",
                table: "AccompanyingCommercialExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "AdditionalNumber",
                schema: "Summit",
                table: "AccompanyingCommercialExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "BuildingNumber",
                schema: "Summit",
                table: "AccompanyingCommercialExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "City",
                schema: "Summit",
                table: "AccompanyingCommercialExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "DateOfBirthHijri",
                schema: "Summit",
                table: "AccompanyingCommercialExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "District",
                schema: "Summit",
                table: "AccompanyingCommercialExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "Email",
                schema: "Summit",
                table: "AccompanyingCommercialExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "Facebook",
                schema: "Summit",
                table: "AccompanyingCommercialExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "JobTitle",
                schema: "Summit",
                table: "AccompanyingCommercialExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "MobileNumber",
                schema: "Summit",
                table: "AccompanyingCommercialExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "Notes",
                schema: "Summit",
                table: "AccompanyingCommercialExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "OtherSocialMedia",
                schema: "Summit",
                table: "AccompanyingCommercialExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "PhoneNumber",
                schema: "Summit",
                table: "AccompanyingCommercialExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "PostalCode",
                schema: "Summit",
                table: "AccompanyingCommercialExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "Region",
                schema: "Summit",
                table: "AccompanyingCommercialExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "Street",
                schema: "Summit",
                table: "AccompanyingCommercialExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "Twitter",
                schema: "Summit",
                table: "AccompanyingCommercialExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "Workplace",
                schema: "Summit",
                table: "AccompanyingCommercialExternalSpeaker");
        }
    }
}
