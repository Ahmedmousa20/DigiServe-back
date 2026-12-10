using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class changeTradeToCommercialV2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CommercialHall_Commercial_FKTradeId",
                schema: "Exhibition",
                table: "CommercialHall");

            migrationBuilder.DropForeignKey(
                name: "FK_CommercialMediaCoverageLevel_Commercial_FKTradeId",
                schema: "Exhibition",
                table: "CommercialMediaCoverageLevel");

            migrationBuilder.DropForeignKey(
                name: "FK_CommercialProduct_Commercial_FKTradeId",
                schema: "Exhibition",
                table: "CommercialProduct");

            migrationBuilder.DropForeignKey(
                name: "FK_CommercialSideEvent_Commercial_FKTradeId",
                schema: "Exhibition",
                table: "CommercialSideEvent");

            migrationBuilder.DropForeignKey(
                name: "FK_CommercialSponsors_Commercial_FKTradeId",
                schema: "Exhibition",
                table: "CommercialSponsors");

            migrationBuilder.DropForeignKey(
                name: "FK_CommercialTargetEntities_Commercial_FKTradeId",
                schema: "Exhibition",
                table: "CommercialTargetEntities");

            migrationBuilder.DropForeignKey(
                name: "FK_CommercialTargetGroups_Commercial_FKTradeId",
                schema: "Exhibition",
                table: "CommercialTargetGroups");

            migrationBuilder.RenameColumn(
                name: "FKTradeId",
                schema: "Exhibition",
                table: "CommercialTargetGroups",
                newName: "FKCommercialId");

            migrationBuilder.RenameIndex(
                name: "IX_CommercialTargetGroups_FKTradeId",
                schema: "Exhibition",
                table: "CommercialTargetGroups",
                newName: "IX_CommercialTargetGroups_FKCommercialId");

            migrationBuilder.RenameColumn(
                name: "FKTradeId",
                schema: "Exhibition",
                table: "CommercialTargetEntities",
                newName: "FKCommercialId");

            migrationBuilder.RenameIndex(
                name: "IX_CommercialTargetEntities_FKTradeId",
                schema: "Exhibition",
                table: "CommercialTargetEntities",
                newName: "IX_CommercialTargetEntities_FKCommercialId");

            migrationBuilder.RenameColumn(
                name: "FKTradeId",
                schema: "Exhibition",
                table: "CommercialSponsors",
                newName: "FKCommercialId");

            migrationBuilder.RenameIndex(
                name: "IX_CommercialSponsors_FKTradeId",
                schema: "Exhibition",
                table: "CommercialSponsors",
                newName: "IX_CommercialSponsors_FKCommercialId");

            migrationBuilder.RenameColumn(
                name: "FKTradeId",
                schema: "Exhibition",
                table: "CommercialSideEvent",
                newName: "FKCommercialId");

            migrationBuilder.RenameIndex(
                name: "IX_CommercialSideEvent_FKTradeId",
                schema: "Exhibition",
                table: "CommercialSideEvent",
                newName: "IX_CommercialSideEvent_FKCommercialId");

            migrationBuilder.RenameColumn(
                name: "FKTradeId",
                schema: "Exhibition",
                table: "CommercialProduct",
                newName: "FKCommercialId");

            migrationBuilder.RenameIndex(
                name: "IX_CommercialProduct_FKTradeId",
                schema: "Exhibition",
                table: "CommercialProduct",
                newName: "IX_CommercialProduct_FKCommercialId");

            migrationBuilder.RenameColumn(
                name: "FKTradeId",
                schema: "Exhibition",
                table: "CommercialMediaCoverageLevel",
                newName: "FKCommercialId");

            migrationBuilder.RenameIndex(
                name: "IX_CommercialMediaCoverageLevel_FKTradeId",
                schema: "Exhibition",
                table: "CommercialMediaCoverageLevel",
                newName: "IX_CommercialMediaCoverageLevel_FKCommercialId");

            migrationBuilder.RenameColumn(
                name: "FKTradeId",
                schema: "Exhibition",
                table: "CommercialHall",
                newName: "FKCommercialId");

            migrationBuilder.RenameIndex(
                name: "IX_CommercialHall_FKTradeId",
                schema: "Exhibition",
                table: "CommercialHall",
                newName: "IX_CommercialHall_FKCommercialId");

            migrationBuilder.CreateIndex(
                name: "IX_CommercialTargetEntities_FkTargetEntity",
                schema: "Exhibition",
                table: "CommercialTargetEntities",
                column: "FkTargetEntity");

            migrationBuilder.AddForeignKey(
                name: "FK_CommercialHall_Commercial_FKCommercialId",
                schema: "Exhibition",
                table: "CommercialHall",
                column: "FKCommercialId",
                principalSchema: "Exhibition",
                principalTable: "Commercial",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CommercialMediaCoverageLevel_Commercial_FKCommercialId",
                schema: "Exhibition",
                table: "CommercialMediaCoverageLevel",
                column: "FKCommercialId",
                principalSchema: "Exhibition",
                principalTable: "Commercial",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CommercialProduct_Commercial_FKCommercialId",
                schema: "Exhibition",
                table: "CommercialProduct",
                column: "FKCommercialId",
                principalSchema: "Exhibition",
                principalTable: "Commercial",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CommercialSideEvent_Commercial_FKCommercialId",
                schema: "Exhibition",
                table: "CommercialSideEvent",
                column: "FKCommercialId",
                principalSchema: "Exhibition",
                principalTable: "Commercial",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CommercialSponsors_Commercial_FKCommercialId",
                schema: "Exhibition",
                table: "CommercialSponsors",
                column: "FKCommercialId",
                principalSchema: "Exhibition",
                principalTable: "Commercial",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CommercialTargetEntities_Commercial_FKCommercialId",
                schema: "Exhibition",
                table: "CommercialTargetEntities",
                column: "FKCommercialId",
                principalSchema: "Exhibition",
                principalTable: "Commercial",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CommercialTargetEntities_Lookup_FkTargetEntity",
                schema: "Exhibition",
                table: "CommercialTargetEntities",
                column: "FkTargetEntity",
                principalSchema: "Lookup",
                principalTable: "Lookup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CommercialTargetGroups_Commercial_FKCommercialId",
                schema: "Exhibition",
                table: "CommercialTargetGroups",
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
                name: "FK_CommercialHall_Commercial_FKCommercialId",
                schema: "Exhibition",
                table: "CommercialHall");

            migrationBuilder.DropForeignKey(
                name: "FK_CommercialMediaCoverageLevel_Commercial_FKCommercialId",
                schema: "Exhibition",
                table: "CommercialMediaCoverageLevel");

            migrationBuilder.DropForeignKey(
                name: "FK_CommercialProduct_Commercial_FKCommercialId",
                schema: "Exhibition",
                table: "CommercialProduct");

            migrationBuilder.DropForeignKey(
                name: "FK_CommercialSideEvent_Commercial_FKCommercialId",
                schema: "Exhibition",
                table: "CommercialSideEvent");

            migrationBuilder.DropForeignKey(
                name: "FK_CommercialSponsors_Commercial_FKCommercialId",
                schema: "Exhibition",
                table: "CommercialSponsors");

            migrationBuilder.DropForeignKey(
                name: "FK_CommercialTargetEntities_Commercial_FKCommercialId",
                schema: "Exhibition",
                table: "CommercialTargetEntities");

            migrationBuilder.DropForeignKey(
                name: "FK_CommercialTargetEntities_Lookup_FkTargetEntity",
                schema: "Exhibition",
                table: "CommercialTargetEntities");

            migrationBuilder.DropForeignKey(
                name: "FK_CommercialTargetGroups_Commercial_FKCommercialId",
                schema: "Exhibition",
                table: "CommercialTargetGroups");

            migrationBuilder.DropIndex(
                name: "IX_CommercialTargetEntities_FkTargetEntity",
                schema: "Exhibition",
                table: "CommercialTargetEntities");

            migrationBuilder.RenameColumn(
                name: "FKCommercialId",
                schema: "Exhibition",
                table: "CommercialTargetGroups",
                newName: "FKTradeId");

            migrationBuilder.RenameIndex(
                name: "IX_CommercialTargetGroups_FKCommercialId",
                schema: "Exhibition",
                table: "CommercialTargetGroups",
                newName: "IX_CommercialTargetGroups_FKTradeId");

            migrationBuilder.RenameColumn(
                name: "FKCommercialId",
                schema: "Exhibition",
                table: "CommercialTargetEntities",
                newName: "FKTradeId");

            migrationBuilder.RenameIndex(
                name: "IX_CommercialTargetEntities_FKCommercialId",
                schema: "Exhibition",
                table: "CommercialTargetEntities",
                newName: "IX_CommercialTargetEntities_FKTradeId");

            migrationBuilder.RenameColumn(
                name: "FKCommercialId",
                schema: "Exhibition",
                table: "CommercialSponsors",
                newName: "FKTradeId");

            migrationBuilder.RenameIndex(
                name: "IX_CommercialSponsors_FKCommercialId",
                schema: "Exhibition",
                table: "CommercialSponsors",
                newName: "IX_CommercialSponsors_FKTradeId");

            migrationBuilder.RenameColumn(
                name: "FKCommercialId",
                schema: "Exhibition",
                table: "CommercialSideEvent",
                newName: "FKTradeId");

            migrationBuilder.RenameIndex(
                name: "IX_CommercialSideEvent_FKCommercialId",
                schema: "Exhibition",
                table: "CommercialSideEvent",
                newName: "IX_CommercialSideEvent_FKTradeId");

            migrationBuilder.RenameColumn(
                name: "FKCommercialId",
                schema: "Exhibition",
                table: "CommercialProduct",
                newName: "FKTradeId");

            migrationBuilder.RenameIndex(
                name: "IX_CommercialProduct_FKCommercialId",
                schema: "Exhibition",
                table: "CommercialProduct",
                newName: "IX_CommercialProduct_FKTradeId");

            migrationBuilder.RenameColumn(
                name: "FKCommercialId",
                schema: "Exhibition",
                table: "CommercialMediaCoverageLevel",
                newName: "FKTradeId");

            migrationBuilder.RenameIndex(
                name: "IX_CommercialMediaCoverageLevel_FKCommercialId",
                schema: "Exhibition",
                table: "CommercialMediaCoverageLevel",
                newName: "IX_CommercialMediaCoverageLevel_FKTradeId");

            migrationBuilder.RenameColumn(
                name: "FKCommercialId",
                schema: "Exhibition",
                table: "CommercialHall",
                newName: "FKTradeId");

            migrationBuilder.RenameIndex(
                name: "IX_CommercialHall_FKCommercialId",
                schema: "Exhibition",
                table: "CommercialHall",
                newName: "IX_CommercialHall_FKTradeId");

            migrationBuilder.AddForeignKey(
                name: "FK_CommercialHall_Commercial_FKTradeId",
                schema: "Exhibition",
                table: "CommercialHall",
                column: "FKTradeId",
                principalSchema: "Exhibition",
                principalTable: "Commercial",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CommercialMediaCoverageLevel_Commercial_FKTradeId",
                schema: "Exhibition",
                table: "CommercialMediaCoverageLevel",
                column: "FKTradeId",
                principalSchema: "Exhibition",
                principalTable: "Commercial",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CommercialProduct_Commercial_FKTradeId",
                schema: "Exhibition",
                table: "CommercialProduct",
                column: "FKTradeId",
                principalSchema: "Exhibition",
                principalTable: "Commercial",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CommercialSideEvent_Commercial_FKTradeId",
                schema: "Exhibition",
                table: "CommercialSideEvent",
                column: "FKTradeId",
                principalSchema: "Exhibition",
                principalTable: "Commercial",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CommercialSponsors_Commercial_FKTradeId",
                schema: "Exhibition",
                table: "CommercialSponsors",
                column: "FKTradeId",
                principalSchema: "Exhibition",
                principalTable: "Commercial",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CommercialTargetEntities_Commercial_FKTradeId",
                schema: "Exhibition",
                table: "CommercialTargetEntities",
                column: "FKTradeId",
                principalSchema: "Exhibition",
                principalTable: "Commercial",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CommercialTargetGroups_Commercial_FKTradeId",
                schema: "Exhibition",
                table: "CommercialTargetGroups",
                column: "FKTradeId",
                principalSchema: "Exhibition",
                principalTable: "Commercial",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
