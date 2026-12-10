using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class changeBusinessActivityAuthorizationLetterAttachmentDocIdToBusinessActivity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "BusinessActivityAuthorizationLetterAttachmentDocId",
                schema: "Exhibition",
                table: "Trade",
                newName: "BusinessActivity");

            migrationBuilder.RenameColumn(
                name: "BusinessActivityAuthorizationLetterAttachmentDocId",
                schema: "Exhibition",
                table: "Informative",
                newName: "BusinessActivity");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "BusinessActivity",
                schema: "Exhibition",
                table: "Trade",
                newName: "BusinessActivityAuthorizationLetterAttachmentDocId");

            migrationBuilder.RenameColumn(
                name: "BusinessActivity",
                schema: "Exhibition",
                table: "Informative",
                newName: "BusinessActivityAuthorizationLetterAttachmentDocId");
        }
    }
}
