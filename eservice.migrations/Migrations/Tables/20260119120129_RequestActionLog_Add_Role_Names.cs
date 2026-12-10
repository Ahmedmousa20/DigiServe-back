using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class RequestActionLog_Add_Role_Names : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "RoleNameAr",
                schema: "Services",
                table: "RequestActionLog",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "RoleNameEn",
                schema: "Services",
                table: "RequestActionLog",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RoleNameAr",
                schema: "Services",
                table: "RequestActionLog");

            migrationBuilder.DropColumn(
                name: "RoleNameEn",
                schema: "Services",
                table: "RequestActionLog");
        }
    }
}
