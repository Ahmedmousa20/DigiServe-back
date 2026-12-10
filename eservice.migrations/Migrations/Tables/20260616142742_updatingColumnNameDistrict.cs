using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class updatingColumnNameDistrict : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ProfessionalScientificHealthAssociation_FkLinkedAccountId",
                schema: "Accounts",
                table: "ProfessionalScientificHealthAssociation");

            migrationBuilder.DropIndex(
                name: "IX_CharitableOrganization_FkLinkedAccountId",
                schema: "Accounts",
                table: "CharitableOrganization");

            migrationBuilder.RenameColumn(
                name: "Destrict",
                schema: "Accounts",
                table: "CharitableOrganization",
                newName: "District");

            migrationBuilder.CreateIndex(
                name: "IX_ProfessionalScientificHealthAssociation_FkLinkedAccountId",
                schema: "Accounts",
                table: "ProfessionalScientificHealthAssociation",
                column: "FkLinkedAccountId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CharitableOrganization_FkLinkedAccountId",
                schema: "Accounts",
                table: "CharitableOrganization",
                column: "FkLinkedAccountId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ProfessionalScientificHealthAssociation_FkLinkedAccountId",
                schema: "Accounts",
                table: "ProfessionalScientificHealthAssociation");

            migrationBuilder.DropIndex(
                name: "IX_CharitableOrganization_FkLinkedAccountId",
                schema: "Accounts",
                table: "CharitableOrganization");

            migrationBuilder.RenameColumn(
                name: "District",
                schema: "Accounts",
                table: "CharitableOrganization",
                newName: "Destrict");

            migrationBuilder.CreateIndex(
                name: "IX_ProfessionalScientificHealthAssociation_FkLinkedAccountId",
                schema: "Accounts",
                table: "ProfessionalScientificHealthAssociation",
                column: "FkLinkedAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_CharitableOrganization_FkLinkedAccountId",
                schema: "Accounts",
                table: "CharitableOrganization",
                column: "FkLinkedAccountId");
        }
    }
}
