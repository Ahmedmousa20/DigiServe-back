using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class AddingRelationBetweenServiceAndInformativeModificationTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_InformativeModification_FKServiceId",
                schema: "Exhibition",
                table: "InformativeModification",
                column: "FKServiceId");

            migrationBuilder.AddForeignKey(
                name: "FK_InformativeModification_Service_FKServiceId",
                schema: "Exhibition",
                table: "InformativeModification",
                column: "FKServiceId",
                principalSchema: "Master",
                principalTable: "Service",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InformativeModification_Service_FKServiceId",
                schema: "Exhibition",
                table: "InformativeModification");

            migrationBuilder.DropIndex(
                name: "IX_InformativeModification_FKServiceId",
                schema: "Exhibition",
                table: "InformativeModification");
        }
    }
}
