using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class refactorInformativeModification : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InformativeModification_Informative_InformativeId",
                schema: "Exhibition",
                table: "InformativeModification");

            migrationBuilder.DropForeignKey(
                name: "FK_InformativeModificationHall_Hall_HallId",
                table: "InformativeModificationHall");

            migrationBuilder.RenameColumn(
                name: "HallId",
                table: "InformativeModificationHall",
                newName: "FKHallId");

            migrationBuilder.RenameIndex(
                name: "IX_InformativeModificationHall_HallId",
                table: "InformativeModificationHall",
                newName: "IX_InformativeModificationHall_FKHallId");

            migrationBuilder.RenameColumn(
                name: "InformativeId",
                schema: "Exhibition",
                table: "InformativeModification",
                newName: "FKInformativeId");

            migrationBuilder.RenameIndex(
                name: "IX_InformativeModification_InformativeId",
                schema: "Exhibition",
                table: "InformativeModification",
                newName: "IX_InformativeModification_FKInformativeId");

            migrationBuilder.AddForeignKey(
                name: "FK_InformativeModification_Informative_FKInformativeId",
                schema: "Exhibition",
                table: "InformativeModification",
                column: "FKInformativeId",
                principalSchema: "Exhibition",
                principalTable: "Informative",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_InformativeModificationHall_Hall_FKHallId",
                table: "InformativeModificationHall",
                column: "FKHallId",
                principalSchema: "Accounts",
                principalTable: "Hall",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InformativeModification_Informative_FKInformativeId",
                schema: "Exhibition",
                table: "InformativeModification");

            migrationBuilder.DropForeignKey(
                name: "FK_InformativeModificationHall_Hall_FKHallId",
                table: "InformativeModificationHall");

            migrationBuilder.RenameColumn(
                name: "FKHallId",
                table: "InformativeModificationHall",
                newName: "HallId");

            migrationBuilder.RenameIndex(
                name: "IX_InformativeModificationHall_FKHallId",
                table: "InformativeModificationHall",
                newName: "IX_InformativeModificationHall_HallId");

            migrationBuilder.RenameColumn(
                name: "FKInformativeId",
                schema: "Exhibition",
                table: "InformativeModification",
                newName: "InformativeId");

            migrationBuilder.RenameIndex(
                name: "IX_InformativeModification_FKInformativeId",
                schema: "Exhibition",
                table: "InformativeModification",
                newName: "IX_InformativeModification_InformativeId");

            migrationBuilder.AddForeignKey(
                name: "FK_InformativeModification_Informative_InformativeId",
                schema: "Exhibition",
                table: "InformativeModification",
                column: "InformativeId",
                principalSchema: "Exhibition",
                principalTable: "Informative",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_InformativeModificationHall_Hall_HallId",
                table: "InformativeModificationHall",
                column: "HallId",
                principalSchema: "Accounts",
                principalTable: "Hall",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
