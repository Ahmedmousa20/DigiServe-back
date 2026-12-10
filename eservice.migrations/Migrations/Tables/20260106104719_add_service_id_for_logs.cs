using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class add_service_id_for_logs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "FKServiceId",
                schema: "Services",
                table: "RequestActionLog",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_RequestActionLog_FKServiceId",
                schema: "Services",
                table: "RequestActionLog",
                column: "FKServiceId");

            migrationBuilder.AddForeignKey(
                name: "FK_RequestActionLog_Service_FKServiceId",
                schema: "Services",
                table: "RequestActionLog",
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
                name: "FK_RequestActionLog_Service_FKServiceId",
                schema: "Services",
                table: "RequestActionLog");

            migrationBuilder.DropIndex(
                name: "IX_RequestActionLog_FKServiceId",
                schema: "Services",
                table: "RequestActionLog");

            migrationBuilder.DropColumn(
                name: "FKServiceId",
                schema: "Services",
                table: "RequestActionLog");
        }
    }
}
