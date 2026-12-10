using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class addProcessInstanceIdToExhibitionServices : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ProcessInstanceId",
                schema: "Exhibition",
                table: "Trade",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ProcessInstanceId",
                schema: "Exhibition",
                table: "Informative",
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
                schema: "Exhibition",
                table: "Trade");

            migrationBuilder.DropColumn(
                name: "ProcessInstanceId",
                schema: "Exhibition",
                table: "Informative");
        }
    }
}
