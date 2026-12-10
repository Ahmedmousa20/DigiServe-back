using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class AssociationTypeToBeStingInProfessionalScientificHealthAssociation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AssociationTypeId",
                schema: "Accounts",
                table: "ProfessionalScientificHealthAssociation");

            migrationBuilder.AddColumn<string>(
                name: "AssociationType",
                schema: "Accounts",
                table: "ProfessionalScientificHealthAssociation",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AssociationType",
                schema: "Accounts",
                table: "ProfessionalScientificHealthAssociation");

            migrationBuilder.AddColumn<int>(
                name: "AssociationTypeId",
                schema: "Accounts",
                table: "ProfessionalScientificHealthAssociation",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
