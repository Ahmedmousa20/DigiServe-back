using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class seedInvoiceRole : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP INDEX IF EXISTS [IX_Invoice_FKRequestId] ON [Payment].[Invoice];");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "IsActive", "LastUpdateDate", "LastUpdateUserId", "Name", "NormalizedName", "RoleKey", "RoleName", "RoleNameAr" },
                values: new object[] { "0120F170-3019-4298-9A81-8FAA3D57954F", null, true, null, null, "EXTENDINVOICESUSER", "EXTENDINVOICESUSER", 12, "EXTEND INVOICES USER", "مستخدم تمديد الفواتير" });

            migrationBuilder.CreateIndex(
                name: "IX_Invoice_FKRequestId",
                schema: "Payment",
                table: "Invoice",
                column: "FKRequestId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Invoice_FKRequestId",
                schema: "Payment",
                table: "Invoice");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "0120F170-3019-4298-9A81-8FAA3D57954F");

            migrationBuilder.CreateIndex(
                name: "IX_Invoice_FKRequestId",
                schema: "Payment",
                table: "Invoice",
                column: "FKRequestId");
        }
    }
}
