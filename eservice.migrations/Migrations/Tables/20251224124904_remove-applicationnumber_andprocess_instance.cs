using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class removeapplicationnumber_andprocess_instance : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(name: "ApplicationNumber", schema: "Meetings", table: "Workshop_New");

            migrationBuilder.DropColumn(name: "ProcessInstanceId", schema: "Meetings", table: "Workshop_New");

            migrationBuilder.DropColumn(name: "ApplicationNumber", schema: "Meetings", table: "Workshop_Modification");

            migrationBuilder.DropColumn(name: "ApplicationNumber", schema: "Meetings", table: "Conference_New");

            migrationBuilder.DropColumn(name: "ProcessInstanceId", schema: "Meetings", table: "Conference_New");

            migrationBuilder.DropColumn(
                name: "ApplicationNumber",
                schema: "Meetings",
                table: "Conference_Modification"
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ApplicationNumber",
                schema: "Meetings",
                table: "Workshop_New",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: ""
            );

            migrationBuilder.AddColumn<string>(
                name: "ProcessInstanceId",
                schema: "Meetings",
                table: "Workshop_New",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: ""
            );

            migrationBuilder.AddColumn<string>(
                name: "ApplicationNumber",
                schema: "Meetings",
                table: "Workshop_Modification",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: ""
            );

            migrationBuilder.AddColumn<string>(
                name: "ApplicationNumber",
                schema: "Meetings",
                table: "Conference_New",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: ""
            );

            migrationBuilder.AddColumn<string>(
                name: "ProcessInstanceId",
                schema: "Meetings",
                table: "Conference_New",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: ""
            );

            migrationBuilder.AddColumn<string>(
                name: "ApplicationNumber",
                schema: "Meetings",
                table: "Conference_Modification",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: ""
            );
        }
    }
}
