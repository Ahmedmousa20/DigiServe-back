using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class fixRelationForAccompanyingConsumptiveProduct : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AccompanyingConsumptiveProduct_AccompanyingCommercial_New_FKAccompanyingConsumptiveId",
                schema: "Exhibition",
                table: "AccompanyingConsumptiveProduct");

            migrationBuilder.DropForeignKey(
                name: "FK_AccompanyingConsumptiveProduct_AccompanyingConsumptive_New_AccompanyingConsumptiveId",
                schema: "Exhibition",
                table: "AccompanyingConsumptiveProduct");

            migrationBuilder.DropIndex(
                name: "IX_AccompanyingConsumptiveProduct_AccompanyingConsumptiveId",
                schema: "Exhibition",
                table: "AccompanyingConsumptiveProduct");

            migrationBuilder.DropColumn(
                name: "AccompanyingConsumptiveId",
                schema: "Exhibition",
                table: "AccompanyingConsumptiveProduct");

            migrationBuilder.AddForeignKey(
                name: "FK_AccompanyingConsumptiveProduct_AccompanyingConsumptive_New_FKAccompanyingConsumptiveId",
                schema: "Exhibition",
                table: "AccompanyingConsumptiveProduct",
                column: "FKAccompanyingConsumptiveId",
                principalSchema: "Summit",
                principalTable: "AccompanyingConsumptive_New",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AccompanyingConsumptiveProduct_AccompanyingConsumptive_New_FKAccompanyingConsumptiveId",
                schema: "Exhibition",
                table: "AccompanyingConsumptiveProduct");

            migrationBuilder.AddColumn<int>(
                name: "AccompanyingConsumptiveId",
                schema: "Exhibition",
                table: "AccompanyingConsumptiveProduct",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_AccompanyingConsumptiveProduct_AccompanyingConsumptiveId",
                schema: "Exhibition",
                table: "AccompanyingConsumptiveProduct",
                column: "AccompanyingConsumptiveId");

            migrationBuilder.AddForeignKey(
                name: "FK_AccompanyingConsumptiveProduct_AccompanyingCommercial_New_FKAccompanyingConsumptiveId",
                schema: "Exhibition",
                table: "AccompanyingConsumptiveProduct",
                column: "FKAccompanyingConsumptiveId",
                principalSchema: "Summit",
                principalTable: "AccompanyingCommercial_New",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AccompanyingConsumptiveProduct_AccompanyingConsumptive_New_AccompanyingConsumptiveId",
                schema: "Exhibition",
                table: "AccompanyingConsumptiveProduct",
                column: "AccompanyingConsumptiveId",
                principalSchema: "Summit",
                principalTable: "AccompanyingConsumptive_New",
                principalColumn: "Id");
        }
    }
}
