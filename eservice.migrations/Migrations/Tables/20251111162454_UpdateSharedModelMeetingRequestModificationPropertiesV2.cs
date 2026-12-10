using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class UpdateSharedModelMeetingRequestModificationPropertiesV2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DecisionStatus",
                schema: "Meetings",
                table: "Workshop_Modification");

            migrationBuilder.RenameColumn(
                name: "InternalNote",
                schema: "Meetings",
                table: "Workshop_Modification",
                newName: "ManInternalNote");

            migrationBuilder.AddColumn<string>(
                name: "EmpInternalNote",
                schema: "Meetings",
                table: "Workshop_Modification",
                type: "nvarchar(4000)",
                maxLength: 4000,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "GenManInternalNote",
                schema: "Meetings",
                table: "Workshop_Modification",
                type: "nvarchar(4000)",
                maxLength: 4000,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EmpInternalNote",
                schema: "Meetings",
                table: "Workshop_Modification");

            migrationBuilder.DropColumn(
                name: "GenManInternalNote",
                schema: "Meetings",
                table: "Workshop_Modification");

            migrationBuilder.RenameColumn(
                name: "ManInternalNote",
                schema: "Meetings",
                table: "Workshop_Modification",
                newName: "InternalNote");

            migrationBuilder.AddColumn<bool>(
                name: "DecisionStatus",
                schema: "Meetings",
                table: "Workshop_Modification",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
