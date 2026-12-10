using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class LookUpChangeFk : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Lookup_LookupType_Fk_LookupType",
                schema: "Lookup",
                table: "Lookup");

            migrationBuilder.RenameColumn(
                name: "Fk_LookupType",
                schema: "Lookup",
                table: "Lookup",
                newName: "FkLookupTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_Lookup_Fk_LookupType",
                schema: "Lookup",
                table: "Lookup",
                newName: "IX_Lookup_FkLookupTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Lookup_LookupType_FkLookupTypeId",
                schema: "Lookup",
                table: "Lookup",
                column: "FkLookupTypeId",
                principalSchema: "Lookup",
                principalTable: "LookupType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Lookup_LookupType_FkLookupTypeId",
                schema: "Lookup",
                table: "Lookup");

            migrationBuilder.RenameColumn(
                name: "FkLookupTypeId",
                schema: "Lookup",
                table: "Lookup",
                newName: "Fk_LookupType");

            migrationBuilder.RenameIndex(
                name: "IX_Lookup_FkLookupTypeId",
                schema: "Lookup",
                table: "Lookup",
                newName: "IX_Lookup_Fk_LookupType");

            migrationBuilder.AddForeignKey(
                name: "FK_Lookup_LookupType_Fk_LookupType",
                schema: "Lookup",
                table: "Lookup",
                column: "Fk_LookupType",
                principalSchema: "Lookup",
                principalTable: "LookupType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
