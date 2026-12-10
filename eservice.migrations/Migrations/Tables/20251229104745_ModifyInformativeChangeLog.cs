using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class ModifyInformativeChangeLog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "RequestID",
                schema: "Log",
                table: "InformativeChangeLog",
                newName: "RequestNumber");

            migrationBuilder.AddColumn<string>(
                name: "FieldNameAr",
                schema: "Log",
                table: "InformativeChangeLog",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FieldNameEn",
                schema: "Log",
                table: "InformativeChangeLog",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FieldNameAr",
                schema: "Log",
                table: "InformativeChangeLog");

            migrationBuilder.DropColumn(
                name: "FieldNameEn",
                schema: "Log",
                table: "InformativeChangeLog");

            migrationBuilder.RenameColumn(
                name: "RequestNumber",
                schema: "Log",
                table: "InformativeChangeLog",
                newName: "RequestID");
        }
    }
}
