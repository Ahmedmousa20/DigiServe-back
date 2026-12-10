using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class Add_Level_Of_Media_Coverage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_WorkshopLevelOfMediaCoverage_LevelOfMediaCoverage_FKServiceOfMediaCoveragId",
                schema: "Meetings",
                table: "WorkshopLevelOfMediaCoverage");

            migrationBuilder.AddColumn<int>(
                name: "LevelOfMediaCoverageId",
                schema: "Meetings",
                table: "WorkshopLevelOfMediaCoverage",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_WorkshopLevelOfMediaCoverage_LevelOfMediaCoverageId",
                schema: "Meetings",
                table: "WorkshopLevelOfMediaCoverage",
                column: "LevelOfMediaCoverageId");

            migrationBuilder.AddForeignKey(
                name: "FK_WorkshopLevelOfMediaCoverage_LevelOfMediaCoverage_LevelOfMediaCoverageId",
                schema: "Meetings",
                table: "WorkshopLevelOfMediaCoverage",
                column: "LevelOfMediaCoverageId",
                principalSchema: "Services",
                principalTable: "LevelOfMediaCoverage",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_WorkshopLevelOfMediaCoverage_Lookup_FKServiceOfMediaCoveragId",
                schema: "Meetings",
                table: "WorkshopLevelOfMediaCoverage",
                column: "FKServiceOfMediaCoveragId",
                principalSchema: "Lookup",
                principalTable: "Lookup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_WorkshopLevelOfMediaCoverage_LevelOfMediaCoverage_LevelOfMediaCoverageId",
                schema: "Meetings",
                table: "WorkshopLevelOfMediaCoverage");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkshopLevelOfMediaCoverage_Lookup_FKServiceOfMediaCoveragId",
                schema: "Meetings",
                table: "WorkshopLevelOfMediaCoverage");

            migrationBuilder.DropIndex(
                name: "IX_WorkshopLevelOfMediaCoverage_LevelOfMediaCoverageId",
                schema: "Meetings",
                table: "WorkshopLevelOfMediaCoverage");

            migrationBuilder.DropColumn(
                name: "LevelOfMediaCoverageId",
                schema: "Meetings",
                table: "WorkshopLevelOfMediaCoverage");

            migrationBuilder.AddForeignKey(
                name: "FK_WorkshopLevelOfMediaCoverage_LevelOfMediaCoverage_FKServiceOfMediaCoveragId",
                schema: "Meetings",
                table: "WorkshopLevelOfMediaCoverage",
                column: "FKServiceOfMediaCoveragId",
                principalSchema: "Services",
                principalTable: "LevelOfMediaCoverage",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
