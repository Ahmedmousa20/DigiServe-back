using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class change_name_col_in_governmental : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "AcceptanceAnd",
                schema: "Accounts",
                table: "Governmental",
                newName: "RulesAndTermsAcceptance"
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "RulesAndTermsAcceptance",
                schema: "Accounts",
                table: "Governmental",
                newName: "AcceptanceAnd"
            );
        }
    }
}
