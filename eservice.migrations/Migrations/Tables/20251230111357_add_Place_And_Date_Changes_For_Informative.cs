using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class add_Place_And_Date_Changes_For_Informative : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsDateChanged",
                schema: "Exhibition",
                table: "InformativeModification",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsPlaceChanged",
                schema: "Exhibition",
                table: "InformativeModification",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsDateChanged",
                schema: "Exhibition",
                table: "InformativeModification");

            migrationBuilder.DropColumn(
                name: "IsPlaceChanged",
                schema: "Exhibition",
                table: "InformativeModification");
        }
    }
}
