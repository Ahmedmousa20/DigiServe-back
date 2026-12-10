using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class addFKToCommercialsTablesFks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CommercialModification_Commercial_CommercialId",
                schema: "Exhibition",
                table: "CommercialModification");

            migrationBuilder.RenameColumn(
                name: "CommercialId",
                schema: "Exhibition",
                table: "CommercialModification",
                newName: "FKCommercialId");

            migrationBuilder.RenameIndex(
                name: "IX_CommercialModification_CommercialId",
                schema: "Exhibition",
                table: "CommercialModification",
                newName: "IX_CommercialModification_FKCommercialId");

            migrationBuilder.AddColumn<int>(
                name: "FKHallId",
                schema: "Exhibition",
                table: "CommercialModificationHall",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddForeignKey(
                name: "FK_CommercialModification_Commercial_FKCommercialId",
                schema: "Exhibition",
                table: "CommercialModification",
                column: "FKCommercialId",
                principalSchema: "Exhibition",
                principalTable: "Commercial",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CommercialModification_Commercial_FKCommercialId",
                schema: "Exhibition",
                table: "CommercialModification");

            migrationBuilder.DropColumn(
                name: "FKHallId",
                schema: "Exhibition",
                table: "CommercialModificationHall");

            migrationBuilder.RenameColumn(
                name: "FKCommercialId",
                schema: "Exhibition",
                table: "CommercialModification",
                newName: "CommercialId");

            migrationBuilder.RenameIndex(
                name: "IX_CommercialModification_FKCommercialId",
                schema: "Exhibition",
                table: "CommercialModification",
                newName: "IX_CommercialModification_CommercialId");

            migrationBuilder.AddForeignKey(
                name: "FK_CommercialModification_Commercial_CommercialId",
                schema: "Exhibition",
                table: "CommercialModification",
                column: "CommercialId",
                principalSchema: "Exhibition",
                principalTable: "Commercial",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
