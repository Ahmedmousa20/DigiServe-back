using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class AddDocIdsToInformativeModification : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BokkEventLocationDocId",
                schema: "Exhibition",
                table: "InformativeModification",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GeneralEventPlanDocId",
                schema: "Exhibition",
                table: "InformativeModification",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProductOwnershipDocId",
                schema: "Exhibition",
                table: "InformativeModification",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "WorkplanDocId",
                schema: "Exhibition",
                table: "InformativeModification",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BokkEventLocationDocId",
                schema: "Exhibition",
                table: "InformativeModification");

            migrationBuilder.DropColumn(
                name: "GeneralEventPlanDocId",
                schema: "Exhibition",
                table: "InformativeModification");

            migrationBuilder.DropColumn(
                name: "ProductOwnershipDocId",
                schema: "Exhibition",
                table: "InformativeModification");

            migrationBuilder.DropColumn(
                name: "WorkplanDocId",
                schema: "Exhibition",
                table: "InformativeModification");
        }
    }
}
