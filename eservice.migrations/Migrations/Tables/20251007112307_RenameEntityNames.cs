using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.tables
{
    /// <inheritdoc />
    public partial class RenameEntityNames : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Type_En",
                schema: "Lookup",
                table: "LookupType",
                newName: "TypeEn");

            migrationBuilder.RenameColumn(
                name: "Type_Ar",
                schema: "Lookup",
                table: "LookupType",
                newName: "TypeAr");

            migrationBuilder.RenameColumn(
                name: "Lookup_En",
                schema: "Lookup",
                table: "Lookup",
                newName: "LookupEn");

            migrationBuilder.RenameColumn(
                name: "Lookup_Ar",
                schema: "Lookup",
                table: "Lookup",
                newName: "LookupAr");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TypeEn",
                schema: "Lookup",
                table: "LookupType",
                newName: "Type_En");

            migrationBuilder.RenameColumn(
                name: "TypeAr",
                schema: "Lookup",
                table: "LookupType",
                newName: "Type_Ar");

            migrationBuilder.RenameColumn(
                name: "LookupEn",
                schema: "Lookup",
                table: "Lookup",
                newName: "Lookup_En");

            migrationBuilder.RenameColumn(
                name: "LookupAr",
                schema: "Lookup",
                table: "Lookup",
                newName: "Lookup_Ar");
        }
    }
}
