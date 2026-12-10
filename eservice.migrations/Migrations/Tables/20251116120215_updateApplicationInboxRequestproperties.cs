using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class updateApplicationInboxRequestproperties : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "StatusNameAr",
                schema: "Services",
                table: "ApplicationInboxRequest",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "StatusNameEn",
                schema: "Services",
                table: "ApplicationInboxRequest",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "StatusNameAr",
                schema: "Services",
                table: "ApplicationInboxRequest");

            migrationBuilder.DropColumn(
                name: "StatusNameEn",
                schema: "Services",
                table: "ApplicationInboxRequest");
        }
    }
}
