using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class changeMunicipalLicenseToMunicipalLicenseDocIdForInformative : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "MunicipalLicense",
                schema: "Exhibition",
                table: "Informative",
                newName: "MunicipalLicenseDocId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "MunicipalLicenseDocId",
                schema: "Exhibition",
                table: "Informative",
                newName: "MunicipalLicense");
        }
    }
}
