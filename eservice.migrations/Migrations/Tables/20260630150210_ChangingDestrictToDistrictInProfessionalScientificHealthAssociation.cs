using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class ChangingDestrictToDistrictInProfessionalScientificHealthAssociation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Destrict",
                schema: "Accounts",
                table: "ProfessionalScientificHealthAssociation",
                newName: "District");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "District",
                schema: "Accounts",
                table: "ProfessionalScientificHealthAssociation",
                newName: "Destrict");
        }
    }
}
