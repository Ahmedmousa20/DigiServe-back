using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class add_service_id_service_price : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "FkServiceId",
                table: "ServicePrices",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_ServicePrices_FkServiceId",
                table: "ServicePrices",
                column: "FkServiceId");

            migrationBuilder.AddForeignKey(
                name: "FK_ServicePrices_Service_FkServiceId",
                table: "ServicePrices",
                column: "FkServiceId",
                principalSchema: "Master",
                principalTable: "Service",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ServicePrices_Service_FkServiceId",
                table: "ServicePrices");

            migrationBuilder.DropIndex(
                name: "IX_ServicePrices_FkServiceId",
                table: "ServicePrices");

            migrationBuilder.DropColumn(
                name: "FkServiceId",
                table: "ServicePrices");
        }
    }
}
