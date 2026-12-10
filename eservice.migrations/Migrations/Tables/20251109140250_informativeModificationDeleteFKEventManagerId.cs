using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class informativeModificationDeleteFKEventManagerId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InformativeModification_EventManager_FKEventManagerId",
                schema: "Exhibition",
                table: "InformativeModification");

            migrationBuilder.RenameColumn(
                name: "FKEventManagerId",
                schema: "Exhibition",
                table: "InformativeModification",
                newName: "EventManagerId");

            migrationBuilder.RenameIndex(
                name: "IX_InformativeModification_FKEventManagerId",
                schema: "Exhibition",
                table: "InformativeModification",
                newName: "IX_InformativeModification_EventManagerId");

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InformativeModification_EventManager_EventManagerId",
                schema: "Exhibition",
                table: "InformativeModification");

            migrationBuilder.RenameColumn(
                name: "EventManagerId",
                schema: "Exhibition",
                table: "InformativeModification",
                newName: "FKEventManagerId");

            migrationBuilder.RenameIndex(
                name: "IX_InformativeModification_EventManagerId",
                schema: "Exhibition",
                table: "InformativeModification",
                newName: "IX_InformativeModification_FKEventManagerId");

            migrationBuilder.AddForeignKey(
                name: "FK_InformativeModification_EventManager_FKEventManagerId",
                schema: "Exhibition",
                table: "InformativeModification",
                column: "FKEventManagerId",
                principalSchema: "Services",
                principalTable: "EventManager",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
