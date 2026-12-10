using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class informativeModificationDeleteEventManagerRelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InformativeModification_EventManager_EventManagerId",
                schema: "Exhibition",
                table: "InformativeModification");

            migrationBuilder.DropIndex(
                name: "IX_InformativeModification_EventManagerId",
                schema: "Exhibition",
                table: "InformativeModification");

            migrationBuilder.DropColumn(
                name: "EventManagerId",
                schema: "Exhibition",
                table: "InformativeModification");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EventManagerId",
                schema: "Exhibition",
                table: "InformativeModification",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_InformativeModification_EventManagerId",
                schema: "Exhibition",
                table: "InformativeModification",
                column: "EventManagerId");

            migrationBuilder.AddForeignKey(
                name: "FK_InformativeModification_EventManager_EventManagerId",
                schema: "Exhibition",
                table: "InformativeModification",
                column: "EventManagerId",
                principalSchema: "Services",
                principalTable: "EventManager",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
