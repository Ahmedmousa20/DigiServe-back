using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class UpdateSharedModelMeetingRequestModificationProperties : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "DecisionStatus",
                schema: "Meetings",
                table: "Workshop_Modification",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "ExternalNote",
                schema: "Meetings",
                table: "Workshop_Modification",
                type: "nvarchar(4000)",
                maxLength: 4000,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "InternalNote",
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
                name: "DecisionStatus",
                schema: "Meetings",
                table: "Workshop_Modification");

            migrationBuilder.DropColumn(
                name: "ExternalNote",
                schema: "Meetings",
                table: "Workshop_Modification");

            migrationBuilder.DropColumn(
                name: "InternalNote",
                schema: "Meetings",
                table: "Workshop_Modification");
        }
    }
}
