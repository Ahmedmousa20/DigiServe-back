using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class fixCommercialModificationHallFKHallIdRelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CommercialModificationHall_Hall_HallId",
                schema: "Exhibition",
                table: "CommercialModificationHall");

            migrationBuilder.DropIndex(
                name: "IX_CommercialModificationHall_HallId",
                schema: "Exhibition",
                table: "CommercialModificationHall");

            migrationBuilder.DropColumn(
                name: "HallId",
                schema: "Exhibition",
                table: "CommercialModificationHall");

            migrationBuilder.CreateIndex(
                name: "IX_CommercialModificationHall_FKHallId",
                schema: "Exhibition",
                table: "CommercialModificationHall",
                column: "FKHallId");

            migrationBuilder.AddForeignKey(
                name: "FK_CommercialModificationHall_Hall_FKHallId",
                schema: "Exhibition",
                table: "CommercialModificationHall",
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
                name: "FK_CommercialModificationHall_Hall_FKHallId",
                schema: "Exhibition",
                table: "CommercialModificationHall");

            migrationBuilder.DropIndex(
                name: "IX_CommercialModificationHall_FKHallId",
                schema: "Exhibition",
                table: "CommercialModificationHall");

            migrationBuilder.AddColumn<int>(
                name: "HallId",
                schema: "Exhibition",
                table: "CommercialModificationHall",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_CommercialModificationHall_HallId",
                schema: "Exhibition",
                table: "CommercialModificationHall",
                column: "HallId");

            migrationBuilder.AddForeignKey(
                name: "FK_CommercialModificationHall_Hall_HallId",
                schema: "Exhibition",
                table: "CommercialModificationHall",
                column: "HallId",
                principalSchema: "Accounts",
                principalTable: "Hall",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
