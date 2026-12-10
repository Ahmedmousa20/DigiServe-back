using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class addSummitTempLocationFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CivilDefenseDocId",
                schema: "Summit",
                table: "SeminarModification",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SiteOwnerApprovalDocId",
                schema: "Summit",
                table: "SeminarModification",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CivilDefenseDocId",
                schema: "Summit",
                table: "Seminar_New",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EventLayoutDocId",
                schema: "Summit",
                table: "Seminar_New",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LocationDescription",
                schema: "Summit",
                table: "Seminar_New",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LocationLink",
                schema: "Summit",
                table: "Seminar_New",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MunicipalLicenseDocId",
                schema: "Summit",
                table: "Seminar_New",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Neighborhood",
                schema: "Summit",
                table: "Seminar_New",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SiteOwnerApprovalDocId",
                schema: "Summit",
                table: "Seminar_New",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Street",
                schema: "Summit",
                table: "Seminar_New",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CivilDefenseDocId",
                schema: "Summit",
                table: "ForumModification",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SiteOwnerApprovalDocId",
                schema: "Summit",
                table: "ForumModification",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CivilDefenseDocId",
                schema: "Summit",
                table: "Forum_New",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EventLayoutDocId",
                schema: "Summit",
                table: "Forum_New",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LocationDescription",
                schema: "Summit",
                table: "Forum_New",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LocationLink",
                schema: "Summit",
                table: "Forum_New",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MunicipalLicenseDocId",
                schema: "Summit",
                table: "Forum_New",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Neighborhood",
                schema: "Summit",
                table: "Forum_New",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SiteOwnerApprovalDocId",
                schema: "Summit",
                table: "Forum_New",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Street",
                schema: "Summit",
                table: "Forum_New",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CivilDefenseDocId",
                schema: "Summit",
                table: "ConferenceModification",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SiteOwnerApprovalDocId",
                schema: "Summit",
                table: "ConferenceModification",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CivilDefenseDocId",
                schema: "Summit",
                table: "Conference_New",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EventLayoutDocId",
                schema: "Summit",
                table: "Conference_New",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LocationDescription",
                schema: "Summit",
                table: "Conference_New",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LocationLink",
                schema: "Summit",
                table: "Conference_New",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MunicipalLicenseDocId",
                schema: "Summit",
                table: "Conference_New",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Neighborhood",
                schema: "Summit",
                table: "Conference_New",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SiteOwnerApprovalDocId",
                schema: "Summit",
                table: "Conference_New",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Street",
                schema: "Summit",
                table: "Conference_New",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CivilDefenseDocId",
                schema: "Summit",
                table: "AccompanyingConsumptiveModification",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SiteOwnerApprovalDocId",
                schema: "Summit",
                table: "AccompanyingConsumptiveModification",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CivilDefenseDocId",
                schema: "Summit",
                table: "AccompanyingConsumptive_New",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EventLayoutDocId",
                schema: "Summit",
                table: "AccompanyingConsumptive_New",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LocationDescription",
                schema: "Summit",
                table: "AccompanyingConsumptive_New",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LocationLink",
                schema: "Summit",
                table: "AccompanyingConsumptive_New",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MunicipalLicenseDocId",
                schema: "Summit",
                table: "AccompanyingConsumptive_New",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Neighborhood",
                schema: "Summit",
                table: "AccompanyingConsumptive_New",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SiteOwnerApprovalDocId",
                schema: "Summit",
                table: "AccompanyingConsumptive_New",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Street",
                schema: "Summit",
                table: "AccompanyingConsumptive_New",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CivilDefenseDocId",
                schema: "Summit",
                table: "AccompanyingCommercialModification",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SiteOwnerApprovalDocId",
                schema: "Summit",
                table: "AccompanyingCommercialModification",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CivilDefenseDocId",
                schema: "Summit",
                table: "AccompanyingCommercial_New",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EventLayoutDocId",
                schema: "Summit",
                table: "AccompanyingCommercial_New",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LocationDescription",
                schema: "Summit",
                table: "AccompanyingCommercial_New",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LocationLink",
                schema: "Summit",
                table: "AccompanyingCommercial_New",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MunicipalLicenseDocId",
                schema: "Summit",
                table: "AccompanyingCommercial_New",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Neighborhood",
                schema: "Summit",
                table: "AccompanyingCommercial_New",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SiteOwnerApprovalDocId",
                schema: "Summit",
                table: "AccompanyingCommercial_New",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Street",
                schema: "Summit",
                table: "AccompanyingCommercial_New",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CivilDefenseDocId",
                schema: "Summit",
                table: "SeminarModification");

            migrationBuilder.DropColumn(
                name: "SiteOwnerApprovalDocId",
                schema: "Summit",
                table: "SeminarModification");

            migrationBuilder.DropColumn(
                name: "CivilDefenseDocId",
                schema: "Summit",
                table: "Seminar_New");

            migrationBuilder.DropColumn(
                name: "EventLayoutDocId",
                schema: "Summit",
                table: "Seminar_New");

            migrationBuilder.DropColumn(
                name: "LocationDescription",
                schema: "Summit",
                table: "Seminar_New");

            migrationBuilder.DropColumn(
                name: "LocationLink",
                schema: "Summit",
                table: "Seminar_New");

            migrationBuilder.DropColumn(
                name: "MunicipalLicenseDocId",
                schema: "Summit",
                table: "Seminar_New");

            migrationBuilder.DropColumn(
                name: "Neighborhood",
                schema: "Summit",
                table: "Seminar_New");

            migrationBuilder.DropColumn(
                name: "SiteOwnerApprovalDocId",
                schema: "Summit",
                table: "Seminar_New");

            migrationBuilder.DropColumn(
                name: "Street",
                schema: "Summit",
                table: "Seminar_New");

            migrationBuilder.DropColumn(
                name: "CivilDefenseDocId",
                schema: "Summit",
                table: "ForumModification");

            migrationBuilder.DropColumn(
                name: "SiteOwnerApprovalDocId",
                schema: "Summit",
                table: "ForumModification");

            migrationBuilder.DropColumn(
                name: "CivilDefenseDocId",
                schema: "Summit",
                table: "Forum_New");

            migrationBuilder.DropColumn(
                name: "EventLayoutDocId",
                schema: "Summit",
                table: "Forum_New");

            migrationBuilder.DropColumn(
                name: "LocationDescription",
                schema: "Summit",
                table: "Forum_New");

            migrationBuilder.DropColumn(
                name: "LocationLink",
                schema: "Summit",
                table: "Forum_New");

            migrationBuilder.DropColumn(
                name: "MunicipalLicenseDocId",
                schema: "Summit",
                table: "Forum_New");

            migrationBuilder.DropColumn(
                name: "Neighborhood",
                schema: "Summit",
                table: "Forum_New");

            migrationBuilder.DropColumn(
                name: "SiteOwnerApprovalDocId",
                schema: "Summit",
                table: "Forum_New");

            migrationBuilder.DropColumn(
                name: "Street",
                schema: "Summit",
                table: "Forum_New");

            migrationBuilder.DropColumn(
                name: "CivilDefenseDocId",
                schema: "Summit",
                table: "ConferenceModification");

            migrationBuilder.DropColumn(
                name: "SiteOwnerApprovalDocId",
                schema: "Summit",
                table: "ConferenceModification");

            migrationBuilder.DropColumn(
                name: "CivilDefenseDocId",
                schema: "Summit",
                table: "Conference_New");

            migrationBuilder.DropColumn(
                name: "EventLayoutDocId",
                schema: "Summit",
                table: "Conference_New");

            migrationBuilder.DropColumn(
                name: "LocationDescription",
                schema: "Summit",
                table: "Conference_New");

            migrationBuilder.DropColumn(
                name: "LocationLink",
                schema: "Summit",
                table: "Conference_New");

            migrationBuilder.DropColumn(
                name: "MunicipalLicenseDocId",
                schema: "Summit",
                table: "Conference_New");

            migrationBuilder.DropColumn(
                name: "Neighborhood",
                schema: "Summit",
                table: "Conference_New");

            migrationBuilder.DropColumn(
                name: "SiteOwnerApprovalDocId",
                schema: "Summit",
                table: "Conference_New");

            migrationBuilder.DropColumn(
                name: "Street",
                schema: "Summit",
                table: "Conference_New");

            migrationBuilder.DropColumn(
                name: "CivilDefenseDocId",
                schema: "Summit",
                table: "AccompanyingConsumptiveModification");

            migrationBuilder.DropColumn(
                name: "SiteOwnerApprovalDocId",
                schema: "Summit",
                table: "AccompanyingConsumptiveModification");

            migrationBuilder.DropColumn(
                name: "CivilDefenseDocId",
                schema: "Summit",
                table: "AccompanyingConsumptive_New");

            migrationBuilder.DropColumn(
                name: "EventLayoutDocId",
                schema: "Summit",
                table: "AccompanyingConsumptive_New");

            migrationBuilder.DropColumn(
                name: "LocationDescription",
                schema: "Summit",
                table: "AccompanyingConsumptive_New");

            migrationBuilder.DropColumn(
                name: "LocationLink",
                schema: "Summit",
                table: "AccompanyingConsumptive_New");

            migrationBuilder.DropColumn(
                name: "MunicipalLicenseDocId",
                schema: "Summit",
                table: "AccompanyingConsumptive_New");

            migrationBuilder.DropColumn(
                name: "Neighborhood",
                schema: "Summit",
                table: "AccompanyingConsumptive_New");

            migrationBuilder.DropColumn(
                name: "SiteOwnerApprovalDocId",
                schema: "Summit",
                table: "AccompanyingConsumptive_New");

            migrationBuilder.DropColumn(
                name: "Street",
                schema: "Summit",
                table: "AccompanyingConsumptive_New");

            migrationBuilder.DropColumn(
                name: "CivilDefenseDocId",
                schema: "Summit",
                table: "AccompanyingCommercialModification");

            migrationBuilder.DropColumn(
                name: "SiteOwnerApprovalDocId",
                schema: "Summit",
                table: "AccompanyingCommercialModification");

            migrationBuilder.DropColumn(
                name: "CivilDefenseDocId",
                schema: "Summit",
                table: "AccompanyingCommercial_New");

            migrationBuilder.DropColumn(
                name: "EventLayoutDocId",
                schema: "Summit",
                table: "AccompanyingCommercial_New");

            migrationBuilder.DropColumn(
                name: "LocationDescription",
                schema: "Summit",
                table: "AccompanyingCommercial_New");

            migrationBuilder.DropColumn(
                name: "LocationLink",
                schema: "Summit",
                table: "AccompanyingCommercial_New");

            migrationBuilder.DropColumn(
                name: "MunicipalLicenseDocId",
                schema: "Summit",
                table: "AccompanyingCommercial_New");

            migrationBuilder.DropColumn(
                name: "Neighborhood",
                schema: "Summit",
                table: "AccompanyingCommercial_New");

            migrationBuilder.DropColumn(
                name: "SiteOwnerApprovalDocId",
                schema: "Summit",
                table: "AccompanyingCommercial_New");

            migrationBuilder.DropColumn(
                name: "Street",
                schema: "Summit",
                table: "AccompanyingCommercial_New");
        }
    }
}
