using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class addSiteOwnerApprovalDocIdToCommercialModification : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SiteOwnerApprovalDocId",
                schema: "Exhibition",
                table: "InformativeModification",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SiteOwnerApprovalDocId",
                schema: "Exhibition",
                table: "CommercialModification",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SiteOwnerApprovalDocId",
                schema: "Exhibition",
                table: "InformativeModification");

            migrationBuilder.DropColumn(
                name: "SiteOwnerApprovalDocId",
                schema: "Exhibition",
                table: "CommercialModification");
        }
    }
}
