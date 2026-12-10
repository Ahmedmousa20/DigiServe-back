using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class Add_Process_Instance_Id_To_ApplicationInbox : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ProcessInstanceId",
                schema: "Meetings",
                table: "Workshop_New",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ProcessInstanceId",
                schema: "Services",
                table: "ApplicationInboxRequest",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ProcessInstanceId",
                schema: "Meetings",
                table: "Workshop_New");

            migrationBuilder.DropColumn(
                name: "ProcessInstanceId",
                schema: "Services",
                table: "ApplicationInboxRequest");
        }
    }
}
