using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Tables.Migrations
{
    /// <inheritdoc />
    public partial class add_status_relarions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_RequestActionLog_FkStatusId",
                schema: "Services",
                table: "RequestActionLog",
                column: "FkStatusId");

            migrationBuilder.AddForeignKey(
                name: "FK_RequestActionLog_Status_FkStatusId",
                schema: "Services",
                table: "RequestActionLog",
                column: "FkStatusId",
                principalSchema: "Lookup",
                principalTable: "Status",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RequestActionLog_Status_FkStatusId",
                schema: "Services",
                table: "RequestActionLog");

            migrationBuilder.DropIndex(
                name: "IX_RequestActionLog_FkStatusId",
                schema: "Services",
                table: "RequestActionLog");
        }
    }
}
