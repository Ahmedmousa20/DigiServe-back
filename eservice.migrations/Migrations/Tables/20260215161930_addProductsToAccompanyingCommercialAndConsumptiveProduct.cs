using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables;

/// <inheritdoc />
public partial class addProductsToAccompanyingCommercialAndConsumptiveProduct : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "AccompanyingCommercialProduct",
            schema: "Exhibition",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                ProductType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                ParticipationRate = table.Column<string>(type: "nvarchar(max)", nullable: false),
                FKAccompanyingCommercialId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AccompanyingCommercialProduct", x => x.Id);
                table.ForeignKey(
                    name: "FK_AccompanyingCommercialProduct_AccompanyingCommercial_New_FKAccompanyingCommercialId",
                    column: x => x.FKAccompanyingCommercialId,
                    principalSchema: "Summit",
                    principalTable: "AccompanyingCommercial_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_AccompanyingCommercialProduct_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_AccompanyingCommercialProduct_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "AccompanyingConsumptiveProduct",
            schema: "Exhibition",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                ProductType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                ParticipationRate = table.Column<string>(type: "nvarchar(max)", nullable: false),
                FKAccompanyingConsumptiveId = table.Column<int>(type: "int", nullable: false),
                AccompanyingConsumptiveId = table.Column<int>(type: "int", nullable: true),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AccompanyingConsumptiveProduct", x => x.Id);
                table.ForeignKey(
                    name: "FK_AccompanyingConsumptiveProduct_AccompanyingCommercial_New_FKAccompanyingConsumptiveId",
                    column: x => x.FKAccompanyingConsumptiveId,
                    principalSchema: "Summit",
                    principalTable: "AccompanyingCommercial_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_AccompanyingConsumptiveProduct_AccompanyingConsumptive_New_AccompanyingConsumptiveId",
                    column: x => x.AccompanyingConsumptiveId,
                    principalSchema: "Summit",
                    principalTable: "AccompanyingConsumptive_New",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_AccompanyingConsumptiveProduct_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_AccompanyingConsumptiveProduct_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
            }
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingCommercialProduct_CreationUserId",
            schema: "Exhibition",
            table: "AccompanyingCommercialProduct",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingCommercialProduct_FKAccompanyingCommercialId",
            schema: "Exhibition",
            table: "AccompanyingCommercialProduct",
            column: "FKAccompanyingCommercialId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingCommercialProduct_LastUpdateUserId",
            schema: "Exhibition",
            table: "AccompanyingCommercialProduct",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingConsumptiveProduct_AccompanyingConsumptiveId",
            schema: "Exhibition",
            table: "AccompanyingConsumptiveProduct",
            column: "AccompanyingConsumptiveId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingConsumptiveProduct_CreationUserId",
            schema: "Exhibition",
            table: "AccompanyingConsumptiveProduct",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingConsumptiveProduct_FKAccompanyingConsumptiveId",
            schema: "Exhibition",
            table: "AccompanyingConsumptiveProduct",
            column: "FKAccompanyingConsumptiveId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingConsumptiveProduct_LastUpdateUserId",
            schema: "Exhibition",
            table: "AccompanyingConsumptiveProduct",
            column: "LastUpdateUserId"
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "AccompanyingCommercialProduct", schema: "Exhibition");

        migrationBuilder.DropTable(name: "AccompanyingConsumptiveProduct", schema: "Exhibition");
    }
}
