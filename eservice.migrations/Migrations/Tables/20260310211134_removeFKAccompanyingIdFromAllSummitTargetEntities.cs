using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class removeFKAccompanyingIdFromAllSummitTargetEntities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FKAccompanyingId",
                schema: "Summit",
                table: "SeminarTargetEntities");

            migrationBuilder.DropColumn(
                name: "FKAccompanyingId",
                schema: "Summit",
                table: "ForumTargetEntities");

            migrationBuilder.DropColumn(
                name: "FKAccompanyingId",
                schema: "Summit",
                table: "ConferenceTargetEntities");

            migrationBuilder.DropColumn(
                name: "FKAccompanyingId",
                schema: "Summit",
                table: "AccompanyingConsumptiveTargetEntities");

            migrationBuilder.DropColumn(
                name: "FKAccompanyingId",
                schema: "Summit",
                table: "AccompanyingCommercialTargetEntities");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "FKAccompanyingId",
                schema: "Summit",
                table: "SeminarTargetEntities",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "FKAccompanyingId",
                schema: "Summit",
                table: "ForumTargetEntities",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "FKAccompanyingId",
                schema: "Summit",
                table: "ConferenceTargetEntities",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "FKAccompanyingId",
                schema: "Summit",
                table: "AccompanyingConsumptiveTargetEntities",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "FKAccompanyingId",
                schema: "Summit",
                table: "AccompanyingCommercialTargetEntities",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
