using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class changeLookupToEnumvalue : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Workshop_New_Lookup_FKLocationCategoryId",
                schema: "Meetings",
                table: "Workshop_New");

            migrationBuilder.AddForeignKey(
                name: "FK_Workshop_New_EnumValue_FKLocationCategoryId",
                schema: "Meetings",
                table: "Workshop_New",
                column: "FKLocationCategoryId",
                principalSchema: "Setting",
                principalTable: "EnumValue",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Workshop_New_EnumValue_FKLocationCategoryId",
                schema: "Meetings",
                table: "Workshop_New");

            migrationBuilder.AddForeignKey(
                name: "FK_Workshop_New_Lookup_FKLocationCategoryId",
                schema: "Meetings",
                table: "Workshop_New",
                column: "FKLocationCategoryId",
                principalSchema: "Lookup",
                principalTable: "Lookup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
