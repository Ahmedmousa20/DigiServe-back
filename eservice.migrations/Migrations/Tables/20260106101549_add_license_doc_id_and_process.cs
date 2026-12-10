using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class add_license_doc_id_and_process : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "FkProcessId",
                schema: "Services",
                table: "RequestActionLog",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "LicenseDocId",
                schema: "Services",
                table: "RequestActionLog",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LicenseDocId",
                schema: "Services",
                table: "ApplicationInboxRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_RequestActionLog_FkProcessId",
                schema: "Services",
                table: "RequestActionLog",
                column: "FkProcessId");

            migrationBuilder.AddForeignKey(
                name: "FK_RequestActionLog_EnumValue_FkProcessId",
                schema: "Services",
                table: "RequestActionLog",
                column: "FkProcessId",
                principalSchema: "Setting",
                principalTable: "EnumValue",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RequestActionLog_EnumValue_FkProcessId",
                schema: "Services",
                table: "RequestActionLog");

            migrationBuilder.DropIndex(
                name: "IX_RequestActionLog_FkProcessId",
                schema: "Services",
                table: "RequestActionLog");

            migrationBuilder.DropColumn(
                name: "FkProcessId",
                schema: "Services",
                table: "RequestActionLog");

            migrationBuilder.DropColumn(
                name: "LicenseDocId",
                schema: "Services",
                table: "RequestActionLog");

            migrationBuilder.DropColumn(
                name: "LicenseDocId",
                schema: "Services",
                table: "ApplicationInboxRequest");
        }
    }
}
