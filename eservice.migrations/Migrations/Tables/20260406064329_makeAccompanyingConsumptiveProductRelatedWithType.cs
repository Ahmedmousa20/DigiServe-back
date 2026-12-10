using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class makeAccompanyingConsumptiveProductRelatedWithType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ParticipationRate",
                schema: "Summit",
                table: "AccompanyingConsumptiveProduct");

            migrationBuilder.DropColumn(
                name: "ProductType",
                schema: "Summit",
                table: "AccompanyingConsumptiveProduct");

            migrationBuilder.AddColumn<int>(
                name: "FkProductType",
                schema: "Summit",
                table: "AccompanyingConsumptiveProduct",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_AccompanyingConsumptiveProduct_FkProductType",
                schema: "Summit",
                table: "AccompanyingConsumptiveProduct",
                column: "FkProductType");

            migrationBuilder.AddForeignKey(
                name: "FK_AccompanyingConsumptiveProduct_Lookup_FkProductType",
                schema: "Summit",
                table: "AccompanyingConsumptiveProduct",
                column: "FkProductType",
                principalSchema: "Lookup",
                principalTable: "Lookup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AccompanyingConsumptiveProduct_Lookup_FkProductType",
                schema: "Summit",
                table: "AccompanyingConsumptiveProduct");

            migrationBuilder.DropIndex(
                name: "IX_AccompanyingConsumptiveProduct_FkProductType",
                schema: "Summit",
                table: "AccompanyingConsumptiveProduct");

            migrationBuilder.DropColumn(
                name: "FkProductType",
                schema: "Summit",
                table: "AccompanyingConsumptiveProduct");

            migrationBuilder.AddColumn<string>(
                name: "ParticipationRate",
                schema: "Summit",
                table: "AccompanyingConsumptiveProduct",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ProductType",
                schema: "Summit",
                table: "AccompanyingConsumptiveProduct",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
