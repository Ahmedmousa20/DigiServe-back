using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class add_unique_index_for_applicationnumber : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "LicenceNumber",
                schema: "Services",
                table: "ApplicationInboxRequest",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationInboxRequest_ApplicationNumber",
                schema: "Services",
                table: "ApplicationInboxRequest",
                column: "ApplicationNumber",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ApplicationInboxRequest_ApplicationNumber",
                schema: "Services",
                table: "ApplicationInboxRequest");

            migrationBuilder.DropColumn(
                name: "LicenceNumber",
                schema: "Services",
                table: "ApplicationInboxRequest");
        }
    }
}
