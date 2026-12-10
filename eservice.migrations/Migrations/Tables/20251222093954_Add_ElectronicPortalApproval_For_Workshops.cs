using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class Add_ElectronicPortalApproval_For_Workshops : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "ElectronicPortalApproval",
                schema: "Meetings",
                table: "Workshop_New",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "ElectronicPortalApproval",
                schema: "Meetings",
                table: "Conference_New",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ElectronicPortalApproval",
                schema: "Meetings",
                table: "Workshop_New");

            migrationBuilder.DropColumn(
                name: "ElectronicPortalApproval",
                schema: "Meetings",
                table: "Conference_New");
        }
    }
}
