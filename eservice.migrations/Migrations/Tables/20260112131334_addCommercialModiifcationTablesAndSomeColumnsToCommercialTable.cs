using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables;

/// <inheritdoc />
public partial class addCommercialModiifcationTablesAndSomeColumnsToCommercialTable : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "FKCategoryId",
            schema: "Exhibition",
            table: "Commercial",
            type: "int",
            nullable: false,
            defaultValue: 0
        );

        migrationBuilder.AddColumn<int>(
            name: "FKClassificationGroupId",
            schema: "Exhibition",
            table: "Commercial",
            type: "int",
            nullable: false,
            defaultValue: 0
        );

        migrationBuilder.AddColumn<int>(
            name: "FKEconomicSectionId",
            schema: "Exhibition",
            table: "Commercial",
            type: "int",
            nullable: false,
            defaultValue: 0
        );

        migrationBuilder.CreateTable(
            name: "CommercialModification",
            schema: "Exhibition",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                EditReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                IsFeesNonRefundable = table.Column<bool>(type: "bit", nullable: true),
                IsCorrectInfo = table.Column<bool>(type: "bit", nullable: true),
                IsTermsAndConditions = table.Column<bool>(type: "bit", nullable: true),
                TimeFrom = table.Column<TimeOnly>(type: "time", nullable: false),
                TimeTo = table.Column<TimeOnly>(type: "time", nullable: false),
                Neighborhood = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Street = table.Column<string>(type: "nvarchar(max)", nullable: true),
                LocationDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                LocationLink = table.Column<string>(type: "nvarchar(max)", nullable: true),
                EventVenueSpace = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                AmountOfRentedSpace = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                NumberOfDisplayAreas = table.Column<int>(type: "int", nullable: true),
                CommercialId = table.Column<int>(type: "int", nullable: false),
                EventLayoutDocId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                MunicipalLicenseDocId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                WorkplanDocId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                BokkEventLocationDocId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ProductOwnershipDocId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                GeneralEventPlanDocId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                IsDateChanged = table.Column<bool>(type: "bit", nullable: false),
                IsPlaceChanged = table.Column<bool>(type: "bit", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                RequestNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                NameEn = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                NameAr = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                IssueDateGregorian = table.Column<DateTime>(type: "datetime2", nullable: false),
                DueDateGregorian = table.Column<DateTime>(type: "datetime2", nullable: false),
                IssueDateHijri = table.Column<string>(type: "nvarchar(max)", nullable: false),
                DueDateHijri = table.Column<string>(type: "nvarchar(max)", nullable: false),
                FKLocationCategoryId = table.Column<int>(type: "int", nullable: true),
                FKRegionId = table.Column<int>(type: "int", nullable: true),
                FKCityId = table.Column<int>(type: "int", nullable: true),
                FKLocationId = table.Column<int>(type: "int", nullable: true),
                NumberRegions = table.Column<int>(type: "int", nullable: false),
                FKServiceId = table.Column<int>(type: "int", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CommercialModification", x => x.Id);
                table.ForeignKey(
                    name: "FK_CommercialModification_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_CommercialModification_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_CommercialModification_CapabilitiesHeadquarter_FKLocationId",
                    column: x => x.FKLocationId,
                    principalSchema: "Accounts",
                    principalTable: "CapabilitiesHeadquarter",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_CommercialModification_Commercial_CommercialId",
                    column: x => x.CommercialId,
                    principalSchema: "Exhibition",
                    principalTable: "Commercial",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_CommercialModification_EnumValue_FKLocationCategoryId",
                    column: x => x.FKLocationCategoryId,
                    principalSchema: "Setting",
                    principalTable: "EnumValue",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_CommercialModification_Lookup_FKRegionId",
                    column: x => x.FKRegionId,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_CommercialModification_Service_FKServiceId",
                    column: x => x.FKServiceId,
                    principalSchema: "Master",
                    principalTable: "Service",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_CommercialModification_SubLookup_FKCityId",
                    column: x => x.FKCityId,
                    principalSchema: "Lookup",
                    principalTable: "SubLookup",
                    principalColumn: "Id"
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "CommercialModificationHall",
            schema: "Exhibition",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                CommercialModificationId = table.Column<int>(type: "int", nullable: false),
                HallId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CommercialModificationHall", x => x.Id);
                table.ForeignKey(
                    name: "FK_CommercialModificationHall_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_CommercialModificationHall_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_CommercialModificationHall_CommercialModification_CommercialModificationId",
                    column: x => x.CommercialModificationId,
                    principalSchema: "Exhibition",
                    principalTable: "CommercialModification",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_CommercialModificationHall_Hall_HallId",
                    column: x => x.HallId,
                    principalSchema: "Accounts",
                    principalTable: "Hall",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.InsertData(
            schema: "Setting",
            table: "EnumValue",
            columns: new[]
            {
                "Id",
                "CreationDate",
                "CreationUserId",
                "Email",
                "FkEnumMainId",
                "IsActive",
                "LastUpdateDate",
                "LastUpdateUserId",
                "Name",
                "NameAr",
            },
            values: new object[]
            {
                70,
                new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                null,
                null,
                13,
                true,
                null,
                null,
                "The commercial modification request has been approved",
                "تمت الموافقة على طلب التعديل التجاري",
            }
        );

        migrationBuilder.CreateIndex(
            name: "IX_Commercial_FKCategoryId",
            schema: "Exhibition",
            table: "Commercial",
            column: "FKCategoryId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Commercial_FKClassificationGroupId",
            schema: "Exhibition",
            table: "Commercial",
            column: "FKClassificationGroupId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Commercial_FKEconomicSectionId",
            schema: "Exhibition",
            table: "Commercial",
            column: "FKEconomicSectionId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_CommercialModification_CommercialId",
            schema: "Exhibition",
            table: "CommercialModification",
            column: "CommercialId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_CommercialModification_CreationUserId",
            schema: "Exhibition",
            table: "CommercialModification",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_CommercialModification_FKCityId",
            schema: "Exhibition",
            table: "CommercialModification",
            column: "FKCityId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_CommercialModification_FKLocationCategoryId",
            schema: "Exhibition",
            table: "CommercialModification",
            column: "FKLocationCategoryId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_CommercialModification_FKLocationId",
            schema: "Exhibition",
            table: "CommercialModification",
            column: "FKLocationId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_CommercialModification_FKRegionId",
            schema: "Exhibition",
            table: "CommercialModification",
            column: "FKRegionId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_CommercialModification_FKServiceId",
            schema: "Exhibition",
            table: "CommercialModification",
            column: "FKServiceId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_CommercialModification_LastUpdateUserId",
            schema: "Exhibition",
            table: "CommercialModification",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_CommercialModificationHall_CommercialModificationId",
            schema: "Exhibition",
            table: "CommercialModificationHall",
            column: "CommercialModificationId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_CommercialModificationHall_CreationUserId",
            schema: "Exhibition",
            table: "CommercialModificationHall",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_CommercialModificationHall_HallId",
            schema: "Exhibition",
            table: "CommercialModificationHall",
            column: "HallId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_CommercialModificationHall_LastUpdateUserId",
            schema: "Exhibition",
            table: "CommercialModificationHall",
            column: "LastUpdateUserId"
        );

        migrationBuilder.AddForeignKey(
            name: "FK_Commercial_CalssificationGroup_FKClassificationGroupId",
            schema: "Exhibition",
            table: "Commercial",
            column: "FKClassificationGroupId",
            principalSchema: "EconomicClassification",
            principalTable: "CalssificationGroup",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict
        );

        migrationBuilder.AddForeignKey(
            name: "FK_Commercial_Category_FKCategoryId",
            schema: "Exhibition",
            table: "Commercial",
            column: "FKCategoryId",
            principalSchema: "EconomicClassification",
            principalTable: "Category",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict
        );

        migrationBuilder.AddForeignKey(
            name: "FK_Commercial_EconomicSections_FKEconomicSectionId",
            schema: "Exhibition",
            table: "Commercial",
            column: "FKEconomicSectionId",
            principalSchema: "EconomicClassification",
            principalTable: "EconomicSections",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Commercial_CalssificationGroup_FKClassificationGroupId",
            schema: "Exhibition",
            table: "Commercial"
        );

        migrationBuilder.DropForeignKey(
            name: "FK_Commercial_Category_FKCategoryId",
            schema: "Exhibition",
            table: "Commercial"
        );

        migrationBuilder.DropForeignKey(
            name: "FK_Commercial_EconomicSections_FKEconomicSectionId",
            schema: "Exhibition",
            table: "Commercial"
        );

        migrationBuilder.DropTable(name: "CommercialModificationHall", schema: "Exhibition");

        migrationBuilder.DropTable(name: "CommercialModification", schema: "Exhibition");

        migrationBuilder.DropIndex(name: "IX_Commercial_FKCategoryId", schema: "Exhibition", table: "Commercial");

        migrationBuilder.DropIndex(
            name: "IX_Commercial_FKClassificationGroupId",
            schema: "Exhibition",
            table: "Commercial"
        );

        migrationBuilder.DropIndex(
            name: "IX_Commercial_FKEconomicSectionId",
            schema: "Exhibition",
            table: "Commercial"
        );

        migrationBuilder.DeleteData(schema: "Setting", table: "EnumValue", keyColumn: "Id", keyValue: 70);

        migrationBuilder.DropColumn(name: "FKCategoryId", schema: "Exhibition", table: "Commercial");

        migrationBuilder.DropColumn(name: "FKClassificationGroupId", schema: "Exhibition", table: "Commercial");

        migrationBuilder.DropColumn(name: "FKEconomicSectionId", schema: "Exhibition", table: "Commercial");
    }
}
