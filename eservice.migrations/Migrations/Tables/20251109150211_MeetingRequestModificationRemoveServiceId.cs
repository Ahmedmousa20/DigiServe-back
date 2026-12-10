using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class MeetingRequestModificationRemoveServiceId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FKServiceId",
                schema: "Meetings",
                table: "Workshop_Modification");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "FKServiceId",
                schema: "Meetings",
                table: "Workshop_Modification",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
