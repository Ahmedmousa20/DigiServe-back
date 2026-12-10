using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class UpdateCanceledStatusArabicLabels : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "Lookup",
                table: "Status",
                keyColumn: "Id",
                keyValue: 18,
                column: "NameAr",
                value: "حساب ملغي");

            migrationBuilder.UpdateData(
                schema: "Lookup",
                table: "Status",
                keyColumn: "Id",
                keyValue: 19,
                column: "NameAr",
                value: "طلب ملغي");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "Lookup",
                table: "Status",
                keyColumn: "Id",
                keyValue: 18,
                column: "NameAr",
                value: "حساب ملغى");

            migrationBuilder.UpdateData(
                schema: "Lookup",
                table: "Status",
                keyColumn: "Id",
                keyValue: 19,
                column: "NameAr",
                value: "طلب ملغى");
        }
    }
}
