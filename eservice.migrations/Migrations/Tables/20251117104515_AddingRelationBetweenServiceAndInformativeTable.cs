using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class AddingRelationBetweenServiceAndInformativeTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Informative_FKServiceId",
                schema: "Exhibition",
                table: "Informative",
                column: "FKServiceId");

            migrationBuilder.AddForeignKey(
                name: "FK_Informative_Service_FKServiceId",
                schema: "Exhibition",
                table: "Informative",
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
                name: "FK_Informative_Service_FKServiceId",
                schema: "Exhibition",
                table: "Informative");

            migrationBuilder.DropIndex(
                name: "IX_Informative_FKServiceId",
                schema: "Exhibition",
                table: "Informative");
        }
    }
}
