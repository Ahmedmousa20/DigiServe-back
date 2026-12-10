using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class addConsumptiveLastUpdates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ParticipationRate",
                schema: "Exhibition",
                table: "ConsumptiveProduct");

            migrationBuilder.DropColumn(
                name: "ProductType",
                schema: "Exhibition",
                table: "ConsumptiveProduct");

            migrationBuilder.DropColumn(
                name: "HasAssociatedLecturesOrWorkshops",
                schema: "Exhibition",
                table: "Consumptive");

            migrationBuilder.DropColumn(
                name: "SpeakersCount",
                schema: "Exhibition",
                table: "Consumptive");

            migrationBuilder.RenameColumn(
                name: "ExhibitionAssociatedLecturesAndWorkshops",
                schema: "Exhibition",
                table: "Consumptive",
                newName: "SiteOwnerApprovalDocId");

            migrationBuilder.AddColumn<int>(
                name: "FkProductType",
                schema: "Exhibition",
                table: "ConsumptiveProduct",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "OtherProduct",
                schema: "Exhibition",
                table: "Consumptive",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ConsumptiveProduct_FkProductType",
                schema: "Exhibition",
                table: "ConsumptiveProduct",
                column: "FkProductType");

            migrationBuilder.AddForeignKey(
                name: "FK_ConsumptiveProduct_Lookup_FkProductType",
                schema: "Exhibition",
                table: "ConsumptiveProduct",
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
                name: "FK_ConsumptiveProduct_Lookup_FkProductType",
                schema: "Exhibition",
                table: "ConsumptiveProduct");

            migrationBuilder.DropIndex(
                name: "IX_ConsumptiveProduct_FkProductType",
                schema: "Exhibition",
                table: "ConsumptiveProduct");

            migrationBuilder.DropColumn(
                name: "FkProductType",
                schema: "Exhibition",
                table: "ConsumptiveProduct");

            migrationBuilder.DropColumn(
                name: "OtherProduct",
                schema: "Exhibition",
                table: "Consumptive");

            migrationBuilder.RenameColumn(
                name: "SiteOwnerApprovalDocId",
                schema: "Exhibition",
                table: "Consumptive",
                newName: "ExhibitionAssociatedLecturesAndWorkshops");

            migrationBuilder.AddColumn<string>(
                name: "ParticipationRate",
                schema: "Exhibition",
                table: "ConsumptiveProduct",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ProductType",
                schema: "Exhibition",
                table: "ConsumptiveProduct",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "HasAssociatedLecturesOrWorkshops",
                schema: "Exhibition",
                table: "Consumptive",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SpeakersCount",
                schema: "Exhibition",
                table: "Consumptive",
                type: "int",
                nullable: true);
        }
    }
}
