using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class ModifyingInformativeModificationTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "EventLayoutDocId",
                schema: "Exhibition",
                table: "InformativeModification",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MunicipalLicenseDocId",
                schema: "Exhibition",
                table: "InformativeModification",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EventLayoutDocId",
                schema: "Exhibition",
                table: "InformativeModification");

            migrationBuilder.DropColumn(
                name: "MunicipalLicenseDocId",
                schema: "Exhibition",
                table: "InformativeModification");
        }
    }
}
