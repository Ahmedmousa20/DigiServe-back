using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class add_index_for_invoice_add_location_category_for_inbox : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "FkLocationCategoryId",
                schema: "Services",
                table: "ApplicationInboxRequest",
                type: "int",
                nullable: true
            );

            migrationBuilder.CreateIndex(
                name: "IX_Invoice_InvoiceNumber",
                schema: "Payment",
                table: "Invoice",
                column: "InvoiceNumber",
                unique: true
            );

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationInboxRequest_FkLocationCategoryId",
                schema: "Services",
                table: "ApplicationInboxRequest",
                column: "FkLocationCategoryId"
            );

            migrationBuilder.AddForeignKey(
                name: "FK_ApplicationInboxRequest_EnumValue_FkLocationCategoryId",
                schema: "Services",
                table: "ApplicationInboxRequest",
                column: "FkLocationCategoryId",
                principalSchema: "Setting",
                principalTable: "EnumValue",
                principalColumn: "Id"
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ApplicationInboxRequest_EnumValue_FkLocationCategoryId",
                schema: "Services",
                table: "ApplicationInboxRequest"
            );

            migrationBuilder.DropIndex(name: "IX_Invoice_InvoiceNumber", schema: "Payment", table: "Invoice");

            migrationBuilder.DropIndex(
                name: "IX_ApplicationInboxRequest_FkLocationCategoryId",
                schema: "Services",
                table: "ApplicationInboxRequest"
            );

            migrationBuilder.DropColumn(
                name: "FkLocationCategoryId",
                schema: "Services",
                table: "ApplicationInboxRequest"
            );
        }
    }
}
