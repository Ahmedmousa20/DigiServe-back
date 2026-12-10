using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class addLicenseDocIdEntorequestactionlogandapplicationinboxrequest : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "LicenseDocIdEn",
                schema: "Services",
                table: "RequestActionLog",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LicenseDocIdEn",
                schema: "Services",
                table: "ApplicationInboxRequest",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LicenseDocIdEn",
                schema: "Services",
                table: "RequestActionLog");

            migrationBuilder.DropColumn(
                name: "LicenseDocIdEn",
                schema: "Services",
                table: "ApplicationInboxRequest");
        }
    }
}
