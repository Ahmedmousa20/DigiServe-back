using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class make_request_for_invoice_unique : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "FKRequestId",
                schema: "Payment",
                table: "Invoice",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Invoice_FKRequestId",
                schema: "Payment",
                table: "Invoice",
                column: "FKRequestId",
                unique: true
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(name: "IX_Invoice_FKRequestId", schema: "Payment", table: "Invoice");

            migrationBuilder.AlterColumn<string>(
                name: "FKRequestId",
                schema: "Payment",
                table: "Invoice",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)"
            );
        }
    }
}
