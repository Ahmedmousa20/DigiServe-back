using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class addNewPropirtiesInModification : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsDateChanged",
                schema: "Meetings",
                table: "Workshop_Modification",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsPlaceChanged",
                schema: "Meetings",
                table: "Workshop_Modification",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsDateChanged",
                schema: "Meetings",
                table: "Workshop_Modification");

            migrationBuilder.DropColumn(
                name: "IsPlaceChanged",
                schema: "Meetings",
                table: "Workshop_Modification");
        }
    }
}
