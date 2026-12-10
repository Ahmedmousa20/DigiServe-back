using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables;

/// <inheritdoc />
public partial class addInformativeTables : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(name: "Exhibition");

        migrationBuilder.CreateTable(
            name: "Informative",
            schema: "Exhibition",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                DescriptionAr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Goals = table.Column<string>(type: "nvarchar(max)", nullable: false),
                LocalAttendeesNumber = table.Column<int>(type: "int", nullable: false),
                InternationalAttendeesNumber = table.Column<int>(type: "int", nullable: false),
                FkTargetGroups = table.Column<int>(type: "int", nullable: true),
                GroupName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                FkPaymentMethod = table.Column<int>(type: "int", nullable: true),
                OtherPaymentMethod = table.Column<string>(type: "nvarchar(max)", nullable: true),
                TimeFrom = table.Column<DateTime>(type: "datetime2", nullable: false),
                TimeTo = table.Column<DateTime>(type: "datetime2", nullable: false),
                NumberOfPermanentJobs = table.Column<int>(type: "int", nullable: true),
                NumberOfTemporaryJobs = table.Column<int>(type: "int", nullable: true),
                WorkplanDocId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                BokkEventLocationDocId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ProductOwnershipDocId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                GeneralEventPlanDocId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                NumberOfDisplayAreas = table.Column<int>(type: "int", nullable: true),
                EventVenueSpace = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                AmountOfRentedSpace = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                NameEn = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                NameAr = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                IssueDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                DueDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                FKEventManagerId = table.Column<int>(type: "int", nullable: false),
                FKLocationCategoryId = table.Column<int>(type: "int", nullable: false),
                FKRegionId = table.Column<int>(type: "int", nullable: false),
                FKCityId = table.Column<int>(type: "int", nullable: false),
                FKLocationId = table.Column<int>(type: "int", nullable: false),
                NumberRegions = table.Column<int>(type: "int", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Informative", x => x.Id);
                table.ForeignKey(
                    name: "FK_Informative_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_Informative_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_Informative_EventManager_FKEventManagerId",
                    column: x => x.FKEventManagerId,
                    principalSchema: "Services",
                    principalTable: "EventManager",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_Informative_Lookup_FKCityId",
                    column: x => x.FKCityId,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_Informative_Lookup_FKLocationCategoryId",
                    column: x => x.FKLocationCategoryId,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_Informative_Lookup_FKRegionId",
                    column: x => x.FKRegionId,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_Informative_Lookup_FkPaymentMethod",
                    column: x => x.FkPaymentMethod,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_Informative_Lookup_FkTargetGroups",
                    column: x => x.FkTargetGroups,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "InformativeHall",
            schema: "Exhibition",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKHallId = table.Column<int>(type: "int", nullable: false),
                FKInformativeId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_InformativeHall", x => x.Id);
                table.ForeignKey(
                    name: "FK_InformativeHall_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_InformativeHall_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_InformativeHall_Hall_FKHallId",
                    column: x => x.FKHallId,
                    principalSchema: "Accounts",
                    principalTable: "Hall",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_InformativeHall_Informative_FKInformativeId",
                    column: x => x.FKInformativeId,
                    principalSchema: "Exhibition",
                    principalTable: "Informative",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "ProductServiceType",
            schema: "Exhibition",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FkInformativeId = table.Column<int>(type: "int", nullable: false),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ProductServiceType", x => x.Id);
                table.ForeignKey(
                    name: "FK_ProductServiceType_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ProductServiceType_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ProductServiceType_Informative_FkInformativeId",
                    column: x => x.FkInformativeId,
                    principalSchema: "Exhibition",
                    principalTable: "Informative",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateIndex(
            name: "IX_Informative_CreationUserId",
            schema: "Exhibition",
            table: "Informative",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Informative_FKCityId",
            schema: "Exhibition",
            table: "Informative",
            column: "FKCityId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Informative_FKEventManagerId",
            schema: "Exhibition",
            table: "Informative",
            column: "FKEventManagerId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Informative_FKLocationCategoryId",
            schema: "Exhibition",
            table: "Informative",
            column: "FKLocationCategoryId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Informative_FkPaymentMethod",
            schema: "Exhibition",
            table: "Informative",
            column: "FkPaymentMethod"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Informative_FKRegionId",
            schema: "Exhibition",
            table: "Informative",
            column: "FKRegionId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Informative_FkTargetGroups",
            schema: "Exhibition",
            table: "Informative",
            column: "FkTargetGroups"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Informative_LastUpdateUserId",
            schema: "Exhibition",
            table: "Informative",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_InformativeHall_CreationUserId",
            schema: "Exhibition",
            table: "InformativeHall",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_InformativeHall_FKHallId",
            schema: "Exhibition",
            table: "InformativeHall",
            column: "FKHallId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_InformativeHall_FKInformativeId",
            schema: "Exhibition",
            table: "InformativeHall",
            column: "FKInformativeId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_InformativeHall_LastUpdateUserId",
            schema: "Exhibition",
            table: "InformativeHall",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ProductServiceType_CreationUserId",
            schema: "Exhibition",
            table: "ProductServiceType",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ProductServiceType_FkInformativeId",
            schema: "Exhibition",
            table: "ProductServiceType",
            column: "FkInformativeId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ProductServiceType_LastUpdateUserId",
            schema: "Exhibition",
            table: "ProductServiceType",
            column: "LastUpdateUserId"
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "InformativeHall", schema: "Exhibition");

        migrationBuilder.DropTable(name: "ProductServiceType", schema: "Exhibition");

        migrationBuilder.DropTable(name: "Informative", schema: "Exhibition");
    }
}
