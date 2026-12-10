using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables;

/// <inheritdoc />
public partial class renameTradeToBeCommercial : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "TradeHall", schema: "Exhibition");

        migrationBuilder.DropTable(name: "TradeInternationalPreviousEventLocation", schema: "Exhibition");

        migrationBuilder.DropTable(name: "TradeLocalPreviousEventLocation", schema: "Exhibition");

        migrationBuilder.DropTable(name: "TradeMediaCoverageLevel", schema: "Exhibition");

        migrationBuilder.DropTable(name: "TradeProduct", schema: "Exhibition");

        migrationBuilder.DropTable(name: "TradeRequestFiles", schema: "Exhibition");

        migrationBuilder.DropTable(name: "TradeSideEvent", schema: "Exhibition");

        migrationBuilder.DropTable(name: "TradeSponsors", schema: "Exhibition");

        migrationBuilder.DropTable(name: "TradeTargetEntities", schema: "Exhibition");

        migrationBuilder.DropTable(name: "TradeTargetGroups", schema: "Exhibition");

        migrationBuilder.DropTable(name: "Trade", schema: "Exhibition");

        migrationBuilder.AlterColumn<int>(
            name: "NumberRegions",
            schema: "Exhibition",
            table: "Informative",
            type: "int",
            nullable: true,
            oldClrType: typeof(int),
            oldType: "int"
        );

        migrationBuilder.CreateTable(
            name: "Commercial",
            schema: "Exhibition",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                DescriptionAr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Goals = table.Column<string>(type: "nvarchar(max)", nullable: false),
                LocalAttendeesNumber = table.Column<int>(type: "int", nullable: false),
                InternationalAttendeesNumber = table.Column<int>(type: "int", nullable: false),
                GroupName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                PaymentValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                TimeFrom = table.Column<TimeOnly>(type: "time", nullable: false),
                TimeTo = table.Column<TimeOnly>(type: "time", nullable: false),
                NumberOfPermanentJobs = table.Column<int>(type: "int", nullable: true),
                NumberOfTemporaryJobs = table.Column<int>(type: "int", nullable: true),
                WorkplanDocId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                BokkEventLocationDocId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                GeneralEventPlanDocId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                NumberOfDisplayAreas = table.Column<int>(type: "int", nullable: true),
                EventVenueSpace = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                AmountOfRentedSpace = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                Neighborhood = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Street = table.Column<string>(type: "nvarchar(max)", nullable: true),
                LocationDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                LocationLink = table.Column<string>(type: "nvarchar(max)", nullable: true),
                EventLayoutDocId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                MunicipalLicenseDocId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                HasFees = table.Column<bool>(type: "bit", nullable: false),
                Vision = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                message = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                ShortName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Website = table.Column<string>(type: "nvarchar(max)", nullable: false),
                EventLocalOccurrencesPerYear = table.Column<int>(type: "int", nullable: false),
                EventUInternationalOccurrencesPerYear = table.Column<int>(type: "int", nullable: false),
                InternationalParticipantsCount = table.Column<int>(type: "int", nullable: false),
                LocalParticipantsCount = table.Column<int>(type: "int", nullable: false),
                HasEventSponsors = table.Column<bool>(type: "bit", nullable: true),
                HasAccompanyingEvents = table.Column<bool>(type: "bit", nullable: true),
                OtherTargetEntity = table.Column<int>(type: "int", nullable: true),
                HasAssociatedLecturesOrWorkshops = table.Column<bool>(type: "bit", nullable: true),
                SpeakersCount = table.Column<int>(type: "int", nullable: true),
                ExhibitionAssociatedLecturesAndWorkshops = table.Column<string>(type: "nvarchar(max)", nullable: true),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                IsFeesNonRefundableAfterApproval = table.Column<bool>(type: "bit", nullable: false),
                AddedToElectronicPortalCalendar = table.Column<bool>(type: "bit", nullable: false),
                ConfirmInformationAccuracy = table.Column<bool>(type: "bit", nullable: false),
                AgreeToTermsAndConditions = table.Column<bool>(type: "bit", nullable: false),
                RequestNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                NameEn = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                NameAr = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                IssueDateGregorian = table.Column<DateTime>(type: "datetime2", nullable: false),
                DueDateGregorian = table.Column<DateTime>(type: "datetime2", nullable: false),
                IssueDateHijri = table.Column<string>(type: "nvarchar(max)", nullable: false),
                DueDateHijri = table.Column<string>(type: "nvarchar(max)", nullable: false),
                FKEventManagerId = table.Column<int>(type: "int", nullable: false),
                FKLocationCategoryId = table.Column<int>(type: "int", nullable: true),
                IsLocationCategoryPermenant = table.Column<bool>(type: "bit", nullable: false),
                FKRegionId = table.Column<int>(type: "int", nullable: true),
                FKCityId = table.Column<int>(type: "int", nullable: true),
                FKLocationId = table.Column<int>(type: "int", nullable: true),
                NumberRegions = table.Column<int>(type: "int", nullable: true),
                FKServiceId = table.Column<int>(type: "int", nullable: false),
                ProcessInstanceId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                IsEventOwnerGovernmentOrOther = table.Column<bool>(type: "bit", nullable: false),
                IsInsideKingdom = table.Column<bool>(type: "bit", nullable: false),
                UnifiedNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                OwnerEntityName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                BusinessActivity = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ResponsiblePersonName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                MobileNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                AuthorizationLetterAttachmentDocId = table.Column<string>(type: "nvarchar(max)", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Commercial", x => x.Id);
                table.ForeignKey(
                    name: "FK_Commercial_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_Commercial_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_Commercial_CapabilitiesHeadquarter_FKLocationId",
                    column: x => x.FKLocationId,
                    principalSchema: "Accounts",
                    principalTable: "CapabilitiesHeadquarter",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_Commercial_EnumValue_FKLocationCategoryId",
                    column: x => x.FKLocationCategoryId,
                    principalSchema: "Setting",
                    principalTable: "EnumValue",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_Commercial_EventManager_FKEventManagerId",
                    column: x => x.FKEventManagerId,
                    principalSchema: "Services",
                    principalTable: "EventManager",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_Commercial_Lookup_FKRegionId",
                    column: x => x.FKRegionId,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_Commercial_Service_FKServiceId",
                    column: x => x.FKServiceId,
                    principalSchema: "Master",
                    principalTable: "Service",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_Commercial_SubLookup_FKCityId",
                    column: x => x.FKCityId,
                    principalSchema: "Lookup",
                    principalTable: "SubLookup",
                    principalColumn: "Id"
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "CommercialHall",
            schema: "Exhibition",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKHallId = table.Column<int>(type: "int", nullable: false),
                FKTradeId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CommercialHall", x => x.Id);
                table.ForeignKey(
                    name: "FK_CommercialHall_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_CommercialHall_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_CommercialHall_Commercial_FKTradeId",
                    column: x => x.FKTradeId,
                    principalSchema: "Exhibition",
                    principalTable: "Commercial",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_CommercialHall_Hall_FKHallId",
                    column: x => x.FKHallId,
                    principalSchema: "Accounts",
                    principalTable: "Hall",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "CommercialInternationalPreviousEventLocation",
            schema: "Exhibition",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FkCountryId = table.Column<int>(type: "int", nullable: false),
                VersionNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                EventDate = table.Column<string>(type: "nvarchar(max)", nullable: false),
                FKTradeId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CommercialInternationalPreviousEventLocation", x => x.Id);
                table.ForeignKey(
                    name: "FK_CommercialInternationalPreviousEventLocation_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_CommercialInternationalPreviousEventLocation_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_CommercialInternationalPreviousEventLocation_Commercial_FKTradeId",
                    column: x => x.FKTradeId,
                    principalSchema: "Exhibition",
                    principalTable: "Commercial",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_CommercialInternationalPreviousEventLocation_SubLookup_FkCountryId",
                    column: x => x.FkCountryId,
                    principalSchema: "Lookup",
                    principalTable: "SubLookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "CommercialLocalPreviousEventLocation",
            schema: "Exhibition",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FkCityId = table.Column<int>(type: "int", nullable: false),
                VersionNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                EventDate = table.Column<string>(type: "nvarchar(max)", nullable: false),
                FKTradeId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CommercialLocalPreviousEventLocation", x => x.Id);
                table.ForeignKey(
                    name: "FK_CommercialLocalPreviousEventLocation_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_CommercialLocalPreviousEventLocation_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_CommercialLocalPreviousEventLocation_Commercial_FKTradeId",
                    column: x => x.FKTradeId,
                    principalSchema: "Exhibition",
                    principalTable: "Commercial",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_CommercialLocalPreviousEventLocation_SubLookup_FkCityId",
                    column: x => x.FkCityId,
                    principalSchema: "Lookup",
                    principalTable: "SubLookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "CommercialMediaCoverageLevel",
            schema: "Exhibition",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKTradeId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                FkMediaCoverageLevel = table.Column<int>(type: "int", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CommercialMediaCoverageLevel", x => x.Id);
                table.ForeignKey(
                    name: "FK_CommercialMediaCoverageLevel_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_CommercialMediaCoverageLevel_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_CommercialMediaCoverageLevel_Commercial_FKTradeId",
                    column: x => x.FKTradeId,
                    principalSchema: "Exhibition",
                    principalTable: "Commercial",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_CommercialMediaCoverageLevel_Lookup_FkMediaCoverageLevel",
                    column: x => x.FkMediaCoverageLevel,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "CommercialProduct",
            schema: "Exhibition",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                ProductType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                ParticipationRate = table.Column<string>(type: "nvarchar(max)", nullable: false),
                FKTradeId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CommercialProduct", x => x.Id);
                table.ForeignKey(
                    name: "FK_CommercialProduct_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_CommercialProduct_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_CommercialProduct_Commercial_FKTradeId",
                    column: x => x.FKTradeId,
                    principalSchema: "Exhibition",
                    principalTable: "Commercial",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "CommercialRequestFiles",
            schema: "Exhibition",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKTradeId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                DocId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                DocName = table.Column<string>(type: "nvarchar(max)", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CommercialRequestFiles", x => x.Id);
                table.ForeignKey(
                    name: "FK_CommercialRequestFiles_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_CommercialRequestFiles_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_CommercialRequestFiles_Commercial_FKTradeId",
                    column: x => x.FKTradeId,
                    principalSchema: "Exhibition",
                    principalTable: "Commercial",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "CommercialSideEvent",
            schema: "Exhibition",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<int>(type: "int", nullable: false),
                DocId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                DocName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Description = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                FKTradeId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CommercialSideEvent", x => x.Id);
                table.ForeignKey(
                    name: "FK_CommercialSideEvent_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_CommercialSideEvent_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_CommercialSideEvent_Commercial_FKTradeId",
                    column: x => x.FKTradeId,
                    principalSchema: "Exhibition",
                    principalTable: "Commercial",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "CommercialSponsors",
            schema: "Exhibition",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                SponsorName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                SponsorshipCategory = table.Column<string>(type: "nvarchar(max)", nullable: false),
                FKTradeId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CommercialSponsors", x => x.Id);
                table.ForeignKey(
                    name: "FK_CommercialSponsors_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_CommercialSponsors_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_CommercialSponsors_Commercial_FKTradeId",
                    column: x => x.FKTradeId,
                    principalSchema: "Exhibition",
                    principalTable: "Commercial",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "CommercialTargetEntities",
            schema: "Exhibition",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FkTargetEntity = table.Column<int>(type: "int", nullable: false),
                FKTradeId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CommercialTargetEntities", x => x.Id);
                table.ForeignKey(
                    name: "FK_CommercialTargetEntities_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_CommercialTargetEntities_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_CommercialTargetEntities_Commercial_FKTradeId",
                    column: x => x.FKTradeId,
                    principalSchema: "Exhibition",
                    principalTable: "Commercial",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "CommercialTargetGroups",
            schema: "Exhibition",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FkTargetGroup = table.Column<int>(type: "int", nullable: false),
                FKTradeId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CommercialTargetGroups", x => x.Id);
                table.ForeignKey(
                    name: "FK_CommercialTargetGroups_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_CommercialTargetGroups_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_CommercialTargetGroups_Commercial_FKTradeId",
                    column: x => x.FKTradeId,
                    principalSchema: "Exhibition",
                    principalTable: "Commercial",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_CommercialTargetGroups_Lookup_FkTargetGroup",
                    column: x => x.FkTargetGroup,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateIndex(
            name: "IX_Commercial_CreationUserId",
            schema: "Exhibition",
            table: "Commercial",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Commercial_FKCityId",
            schema: "Exhibition",
            table: "Commercial",
            column: "FKCityId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Commercial_FKEventManagerId",
            schema: "Exhibition",
            table: "Commercial",
            column: "FKEventManagerId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Commercial_FKLocationCategoryId",
            schema: "Exhibition",
            table: "Commercial",
            column: "FKLocationCategoryId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Commercial_FKLocationId",
            schema: "Exhibition",
            table: "Commercial",
            column: "FKLocationId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Commercial_FKRegionId",
            schema: "Exhibition",
            table: "Commercial",
            column: "FKRegionId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Commercial_FKServiceId",
            schema: "Exhibition",
            table: "Commercial",
            column: "FKServiceId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Commercial_LastUpdateUserId",
            schema: "Exhibition",
            table: "Commercial",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_CommercialHall_CreationUserId",
            schema: "Exhibition",
            table: "CommercialHall",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_CommercialHall_FKHallId",
            schema: "Exhibition",
            table: "CommercialHall",
            column: "FKHallId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_CommercialHall_FKTradeId",
            schema: "Exhibition",
            table: "CommercialHall",
            column: "FKTradeId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_CommercialHall_LastUpdateUserId",
            schema: "Exhibition",
            table: "CommercialHall",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_CommercialInternationalPreviousEventLocation_CreationUserId",
            schema: "Exhibition",
            table: "CommercialInternationalPreviousEventLocation",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_CommercialInternationalPreviousEventLocation_FkCountryId",
            schema: "Exhibition",
            table: "CommercialInternationalPreviousEventLocation",
            column: "FkCountryId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_CommercialInternationalPreviousEventLocation_FKTradeId",
            schema: "Exhibition",
            table: "CommercialInternationalPreviousEventLocation",
            column: "FKTradeId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_CommercialInternationalPreviousEventLocation_LastUpdateUserId",
            schema: "Exhibition",
            table: "CommercialInternationalPreviousEventLocation",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_CommercialLocalPreviousEventLocation_CreationUserId",
            schema: "Exhibition",
            table: "CommercialLocalPreviousEventLocation",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_CommercialLocalPreviousEventLocation_FkCityId",
            schema: "Exhibition",
            table: "CommercialLocalPreviousEventLocation",
            column: "FkCityId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_CommercialLocalPreviousEventLocation_FKTradeId",
            schema: "Exhibition",
            table: "CommercialLocalPreviousEventLocation",
            column: "FKTradeId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_CommercialLocalPreviousEventLocation_LastUpdateUserId",
            schema: "Exhibition",
            table: "CommercialLocalPreviousEventLocation",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_CommercialMediaCoverageLevel_CreationUserId",
            schema: "Exhibition",
            table: "CommercialMediaCoverageLevel",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_CommercialMediaCoverageLevel_FkMediaCoverageLevel",
            schema: "Exhibition",
            table: "CommercialMediaCoverageLevel",
            column: "FkMediaCoverageLevel"
        );

        migrationBuilder.CreateIndex(
            name: "IX_CommercialMediaCoverageLevel_FKTradeId",
            schema: "Exhibition",
            table: "CommercialMediaCoverageLevel",
            column: "FKTradeId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_CommercialMediaCoverageLevel_LastUpdateUserId",
            schema: "Exhibition",
            table: "CommercialMediaCoverageLevel",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_CommercialProduct_CreationUserId",
            schema: "Exhibition",
            table: "CommercialProduct",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_CommercialProduct_FKTradeId",
            schema: "Exhibition",
            table: "CommercialProduct",
            column: "FKTradeId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_CommercialProduct_LastUpdateUserId",
            schema: "Exhibition",
            table: "CommercialProduct",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_CommercialRequestFiles_CreationUserId",
            schema: "Exhibition",
            table: "CommercialRequestFiles",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_CommercialRequestFiles_FKTradeId",
            schema: "Exhibition",
            table: "CommercialRequestFiles",
            column: "FKTradeId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_CommercialRequestFiles_LastUpdateUserId",
            schema: "Exhibition",
            table: "CommercialRequestFiles",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_CommercialSideEvent_CreationUserId",
            schema: "Exhibition",
            table: "CommercialSideEvent",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_CommercialSideEvent_FKTradeId",
            schema: "Exhibition",
            table: "CommercialSideEvent",
            column: "FKTradeId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_CommercialSideEvent_LastUpdateUserId",
            schema: "Exhibition",
            table: "CommercialSideEvent",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_CommercialSponsors_CreationUserId",
            schema: "Exhibition",
            table: "CommercialSponsors",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_CommercialSponsors_FKTradeId",
            schema: "Exhibition",
            table: "CommercialSponsors",
            column: "FKTradeId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_CommercialSponsors_LastUpdateUserId",
            schema: "Exhibition",
            table: "CommercialSponsors",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_CommercialTargetEntities_CreationUserId",
            schema: "Exhibition",
            table: "CommercialTargetEntities",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_CommercialTargetEntities_FKTradeId",
            schema: "Exhibition",
            table: "CommercialTargetEntities",
            column: "FKTradeId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_CommercialTargetEntities_LastUpdateUserId",
            schema: "Exhibition",
            table: "CommercialTargetEntities",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_CommercialTargetGroups_CreationUserId",
            schema: "Exhibition",
            table: "CommercialTargetGroups",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_CommercialTargetGroups_FkTargetGroup",
            schema: "Exhibition",
            table: "CommercialTargetGroups",
            column: "FkTargetGroup"
        );

        migrationBuilder.CreateIndex(
            name: "IX_CommercialTargetGroups_FKTradeId",
            schema: "Exhibition",
            table: "CommercialTargetGroups",
            column: "FKTradeId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_CommercialTargetGroups_LastUpdateUserId",
            schema: "Exhibition",
            table: "CommercialTargetGroups",
            column: "LastUpdateUserId"
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "CommercialHall", schema: "Exhibition");

        migrationBuilder.DropTable(name: "CommercialInternationalPreviousEventLocation", schema: "Exhibition");

        migrationBuilder.DropTable(name: "CommercialLocalPreviousEventLocation", schema: "Exhibition");

        migrationBuilder.DropTable(name: "CommercialMediaCoverageLevel", schema: "Exhibition");

        migrationBuilder.DropTable(name: "CommercialProduct", schema: "Exhibition");

        migrationBuilder.DropTable(name: "CommercialRequestFiles", schema: "Exhibition");

        migrationBuilder.DropTable(name: "CommercialSideEvent", schema: "Exhibition");

        migrationBuilder.DropTable(name: "CommercialSponsors", schema: "Exhibition");

        migrationBuilder.DropTable(name: "CommercialTargetEntities", schema: "Exhibition");

        migrationBuilder.DropTable(name: "CommercialTargetGroups", schema: "Exhibition");

        migrationBuilder.DropTable(name: "Commercial", schema: "Exhibition");

        migrationBuilder.AlterColumn<int>(
            name: "NumberRegions",
            schema: "Exhibition",
            table: "Informative",
            type: "int",
            nullable: false,
            defaultValue: 0,
            oldClrType: typeof(int),
            oldType: "int",
            oldNullable: true
        );

        migrationBuilder.CreateTable(
            name: "Trade",
            schema: "Exhibition",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                FKCityId = table.Column<int>(type: "int", nullable: true),
                FKEventManagerId = table.Column<int>(type: "int", nullable: false),
                FKLocationCategoryId = table.Column<int>(type: "int", nullable: true),
                FKLocationId = table.Column<int>(type: "int", nullable: true),
                FKRegionId = table.Column<int>(type: "int", nullable: true),
                FKServiceId = table.Column<int>(type: "int", nullable: false),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                AddedToElectronicPortalCalendar = table.Column<bool>(type: "bit", nullable: false),
                AgreeToTermsAndConditions = table.Column<bool>(type: "bit", nullable: false),
                AmountOfRentedSpace = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                AuthorizationLetterAttachmentDocId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                BokkEventLocationDocId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                BusinessActivity = table.Column<string>(type: "nvarchar(max)", nullable: true),
                City = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ConfirmInformationAccuracy = table.Column<bool>(type: "bit", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                DescriptionAr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                DueDateGregorian = table.Column<DateTime>(type: "datetime2", nullable: false),
                DueDateHijri = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                EventLayoutDocId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                EventLocalOccurrencesPerYear = table.Column<int>(type: "int", nullable: false),
                EventUInternationalOccurrencesPerYear = table.Column<int>(type: "int", nullable: false),
                EventVenueSpace = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                ExhibitionAssociatedLecturesAndWorkshops = table.Column<string>(type: "nvarchar(max)", nullable: true),
                GeneralEventPlanDocId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Goals = table.Column<string>(type: "nvarchar(max)", nullable: false),
                GroupName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                HasAccompanyingEvents = table.Column<bool>(type: "bit", nullable: true),
                HasAssociatedLecturesOrWorkshops = table.Column<bool>(type: "bit", nullable: true),
                HasEventSponsors = table.Column<bool>(type: "bit", nullable: true),
                HasFees = table.Column<bool>(type: "bit", nullable: false),
                InternationalAttendeesNumber = table.Column<int>(type: "int", nullable: false),
                InternationalParticipantsCount = table.Column<int>(type: "int", nullable: false),
                IsEventOwnerGovernmentOrOther = table.Column<bool>(type: "bit", nullable: false),
                IsFeesNonRefundableAfterApproval = table.Column<bool>(type: "bit", nullable: false),
                IsInsideKingdom = table.Column<bool>(type: "bit", nullable: false),
                IsLocationCategoryPermenant = table.Column<bool>(type: "bit", nullable: false),
                IssueDateGregorian = table.Column<DateTime>(type: "datetime2", nullable: false),
                IssueDateHijri = table.Column<string>(type: "nvarchar(max)", nullable: false),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LocalAttendeesNumber = table.Column<int>(type: "int", nullable: false),
                LocalParticipantsCount = table.Column<int>(type: "int", nullable: false),
                LocationDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                LocationLink = table.Column<string>(type: "nvarchar(max)", nullable: true),
                MobileNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                MunicipalLicenseDocId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                NameAr = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                NameEn = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                Neighborhood = table.Column<string>(type: "nvarchar(max)", nullable: true),
                NumberOfDisplayAreas = table.Column<int>(type: "int", nullable: true),
                NumberOfPermanentJobs = table.Column<int>(type: "int", nullable: true),
                NumberOfTemporaryJobs = table.Column<int>(type: "int", nullable: true),
                NumberRegions = table.Column<int>(type: "int", nullable: false),
                OtherTargetEntity = table.Column<int>(type: "int", nullable: false),
                OwnerEntityName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                PaymentValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ProcessInstanceId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                Region = table.Column<string>(type: "nvarchar(max)", nullable: true),
                RequestNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                ResponsiblePersonName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ShortName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                SpeakersCount = table.Column<int>(type: "int", nullable: true),
                Street = table.Column<string>(type: "nvarchar(max)", nullable: true),
                TimeFrom = table.Column<TimeOnly>(type: "time", nullable: false),
                TimeTo = table.Column<TimeOnly>(type: "time", nullable: false),
                UnifiedNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Vision = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                Website = table.Column<string>(type: "nvarchar(max)", nullable: false),
                WorkplanDocId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                message = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Trade", x => x.Id);
                table.ForeignKey(
                    name: "FK_Trade_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_Trade_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_Trade_CapabilitiesHeadquarter_FKLocationId",
                    column: x => x.FKLocationId,
                    principalSchema: "Accounts",
                    principalTable: "CapabilitiesHeadquarter",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_Trade_EnumValue_FKLocationCategoryId",
                    column: x => x.FKLocationCategoryId,
                    principalSchema: "Setting",
                    principalTable: "EnumValue",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_Trade_EventManager_FKEventManagerId",
                    column: x => x.FKEventManagerId,
                    principalSchema: "Services",
                    principalTable: "EventManager",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_Trade_Lookup_FKRegionId",
                    column: x => x.FKRegionId,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_Trade_Service_FKServiceId",
                    column: x => x.FKServiceId,
                    principalSchema: "Master",
                    principalTable: "Service",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_Trade_SubLookup_FKCityId",
                    column: x => x.FKCityId,
                    principalSchema: "Lookup",
                    principalTable: "SubLookup",
                    principalColumn: "Id"
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "TradeHall",
            schema: "Exhibition",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                FKHallId = table.Column<int>(type: "int", nullable: false),
                FKTradeId = table.Column<int>(type: "int", nullable: false),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TradeHall", x => x.Id);
                table.ForeignKey(
                    name: "FK_TradeHall_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_TradeHall_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_TradeHall_Hall_FKHallId",
                    column: x => x.FKHallId,
                    principalSchema: "Accounts",
                    principalTable: "Hall",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_TradeHall_Trade_FKTradeId",
                    column: x => x.FKTradeId,
                    principalSchema: "Exhibition",
                    principalTable: "Trade",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "TradeInternationalPreviousEventLocation",
            schema: "Exhibition",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                FkCountryId = table.Column<int>(type: "int", nullable: false),
                FKTradeId = table.Column<int>(type: "int", nullable: false),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                EventDate = table.Column<string>(type: "nvarchar(max)", nullable: false),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                VersionNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TradeInternationalPreviousEventLocation", x => x.Id);
                table.ForeignKey(
                    name: "FK_TradeInternationalPreviousEventLocation_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_TradeInternationalPreviousEventLocation_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_TradeInternationalPreviousEventLocation_SubLookup_FkCountryId",
                    column: x => x.FkCountryId,
                    principalSchema: "Lookup",
                    principalTable: "SubLookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_TradeInternationalPreviousEventLocation_Trade_FKTradeId",
                    column: x => x.FKTradeId,
                    principalSchema: "Exhibition",
                    principalTable: "Trade",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "TradeLocalPreviousEventLocation",
            schema: "Exhibition",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                FkCityId = table.Column<int>(type: "int", nullable: false),
                FKTradeId = table.Column<int>(type: "int", nullable: false),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                EventDate = table.Column<string>(type: "nvarchar(max)", nullable: false),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                VersionNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TradeLocalPreviousEventLocation", x => x.Id);
                table.ForeignKey(
                    name: "FK_TradeLocalPreviousEventLocation_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_TradeLocalPreviousEventLocation_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_TradeLocalPreviousEventLocation_SubLookup_FkCityId",
                    column: x => x.FkCityId,
                    principalSchema: "Lookup",
                    principalTable: "SubLookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_TradeLocalPreviousEventLocation_Trade_FKTradeId",
                    column: x => x.FKTradeId,
                    principalSchema: "Exhibition",
                    principalTable: "Trade",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "TradeMediaCoverageLevel",
            schema: "Exhibition",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                FkMediaCoverageLevel = table.Column<int>(type: "int", nullable: false),
                FKTradeId = table.Column<int>(type: "int", nullable: false),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TradeMediaCoverageLevel", x => x.Id);
                table.ForeignKey(
                    name: "FK_TradeMediaCoverageLevel_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_TradeMediaCoverageLevel_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_TradeMediaCoverageLevel_Lookup_FkMediaCoverageLevel",
                    column: x => x.FkMediaCoverageLevel,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_TradeMediaCoverageLevel_Trade_FKTradeId",
                    column: x => x.FKTradeId,
                    principalSchema: "Exhibition",
                    principalTable: "Trade",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "TradeProduct",
            schema: "Exhibition",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                FKTradeId = table.Column<int>(type: "int", nullable: false),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                ParticipationRate = table.Column<string>(type: "nvarchar(max)", nullable: false),
                ProductType = table.Column<string>(type: "nvarchar(max)", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TradeProduct", x => x.Id);
                table.ForeignKey(
                    name: "FK_TradeProduct_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_TradeProduct_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_TradeProduct_Trade_FKTradeId",
                    column: x => x.FKTradeId,
                    principalSchema: "Exhibition",
                    principalTable: "Trade",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "TradeRequestFiles",
            schema: "Exhibition",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                FKTradeId = table.Column<int>(type: "int", nullable: false),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                DocId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                DocName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TradeRequestFiles", x => x.Id);
                table.ForeignKey(
                    name: "FK_TradeRequestFiles_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_TradeRequestFiles_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_TradeRequestFiles_Trade_FKTradeId",
                    column: x => x.FKTradeId,
                    principalSchema: "Exhibition",
                    principalTable: "Trade",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "TradeSideEvent",
            schema: "Exhibition",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                FKTradeId = table.Column<int>(type: "int", nullable: false),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                Description = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                DocId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                DocName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                Name = table.Column<int>(type: "int", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TradeSideEvent", x => x.Id);
                table.ForeignKey(
                    name: "FK_TradeSideEvent_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_TradeSideEvent_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_TradeSideEvent_Trade_FKTradeId",
                    column: x => x.FKTradeId,
                    principalSchema: "Exhibition",
                    principalTable: "Trade",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "TradeSponsors",
            schema: "Exhibition",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                FKTradeId = table.Column<int>(type: "int", nullable: false),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                SponsorName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                SponsorshipCategory = table.Column<string>(type: "nvarchar(max)", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TradeSponsors", x => x.Id);
                table.ForeignKey(
                    name: "FK_TradeSponsors_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_TradeSponsors_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_TradeSponsors_Trade_FKTradeId",
                    column: x => x.FKTradeId,
                    principalSchema: "Exhibition",
                    principalTable: "Trade",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "TradeTargetEntities",
            schema: "Exhibition",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                FKTradeId = table.Column<int>(type: "int", nullable: false),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                FkTargetEntity = table.Column<int>(type: "int", nullable: false),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TradeTargetEntities", x => x.Id);
                table.ForeignKey(
                    name: "FK_TradeTargetEntities_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_TradeTargetEntities_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_TradeTargetEntities_Trade_FKTradeId",
                    column: x => x.FKTradeId,
                    principalSchema: "Exhibition",
                    principalTable: "Trade",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "TradeTargetGroups",
            schema: "Exhibition",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                FkTargetGroup = table.Column<int>(type: "int", nullable: false),
                FKTradeId = table.Column<int>(type: "int", nullable: false),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TradeTargetGroups", x => x.Id);
                table.ForeignKey(
                    name: "FK_TradeTargetGroups_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_TradeTargetGroups_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_TradeTargetGroups_Lookup_FkTargetGroup",
                    column: x => x.FkTargetGroup,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_TradeTargetGroups_Trade_FKTradeId",
                    column: x => x.FKTradeId,
                    principalSchema: "Exhibition",
                    principalTable: "Trade",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateIndex(
            name: "IX_Trade_CreationUserId",
            schema: "Exhibition",
            table: "Trade",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Trade_FKCityId",
            schema: "Exhibition",
            table: "Trade",
            column: "FKCityId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Trade_FKEventManagerId",
            schema: "Exhibition",
            table: "Trade",
            column: "FKEventManagerId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Trade_FKLocationCategoryId",
            schema: "Exhibition",
            table: "Trade",
            column: "FKLocationCategoryId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Trade_FKLocationId",
            schema: "Exhibition",
            table: "Trade",
            column: "FKLocationId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Trade_FKRegionId",
            schema: "Exhibition",
            table: "Trade",
            column: "FKRegionId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Trade_FKServiceId",
            schema: "Exhibition",
            table: "Trade",
            column: "FKServiceId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Trade_LastUpdateUserId",
            schema: "Exhibition",
            table: "Trade",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_TradeHall_CreationUserId",
            schema: "Exhibition",
            table: "TradeHall",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_TradeHall_FKHallId",
            schema: "Exhibition",
            table: "TradeHall",
            column: "FKHallId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_TradeHall_FKTradeId",
            schema: "Exhibition",
            table: "TradeHall",
            column: "FKTradeId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_TradeHall_LastUpdateUserId",
            schema: "Exhibition",
            table: "TradeHall",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_TradeInternationalPreviousEventLocation_CreationUserId",
            schema: "Exhibition",
            table: "TradeInternationalPreviousEventLocation",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_TradeInternationalPreviousEventLocation_FkCountryId",
            schema: "Exhibition",
            table: "TradeInternationalPreviousEventLocation",
            column: "FkCountryId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_TradeInternationalPreviousEventLocation_FKTradeId",
            schema: "Exhibition",
            table: "TradeInternationalPreviousEventLocation",
            column: "FKTradeId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_TradeInternationalPreviousEventLocation_LastUpdateUserId",
            schema: "Exhibition",
            table: "TradeInternationalPreviousEventLocation",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_TradeLocalPreviousEventLocation_CreationUserId",
            schema: "Exhibition",
            table: "TradeLocalPreviousEventLocation",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_TradeLocalPreviousEventLocation_FkCityId",
            schema: "Exhibition",
            table: "TradeLocalPreviousEventLocation",
            column: "FkCityId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_TradeLocalPreviousEventLocation_FKTradeId",
            schema: "Exhibition",
            table: "TradeLocalPreviousEventLocation",
            column: "FKTradeId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_TradeLocalPreviousEventLocation_LastUpdateUserId",
            schema: "Exhibition",
            table: "TradeLocalPreviousEventLocation",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_TradeMediaCoverageLevel_CreationUserId",
            schema: "Exhibition",
            table: "TradeMediaCoverageLevel",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_TradeMediaCoverageLevel_FkMediaCoverageLevel",
            schema: "Exhibition",
            table: "TradeMediaCoverageLevel",
            column: "FkMediaCoverageLevel"
        );

        migrationBuilder.CreateIndex(
            name: "IX_TradeMediaCoverageLevel_FKTradeId",
            schema: "Exhibition",
            table: "TradeMediaCoverageLevel",
            column: "FKTradeId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_TradeMediaCoverageLevel_LastUpdateUserId",
            schema: "Exhibition",
            table: "TradeMediaCoverageLevel",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_TradeProduct_CreationUserId",
            schema: "Exhibition",
            table: "TradeProduct",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_TradeProduct_FKTradeId",
            schema: "Exhibition",
            table: "TradeProduct",
            column: "FKTradeId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_TradeProduct_LastUpdateUserId",
            schema: "Exhibition",
            table: "TradeProduct",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_TradeRequestFiles_CreationUserId",
            schema: "Exhibition",
            table: "TradeRequestFiles",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_TradeRequestFiles_FKTradeId",
            schema: "Exhibition",
            table: "TradeRequestFiles",
            column: "FKTradeId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_TradeRequestFiles_LastUpdateUserId",
            schema: "Exhibition",
            table: "TradeRequestFiles",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_TradeSideEvent_CreationUserId",
            schema: "Exhibition",
            table: "TradeSideEvent",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_TradeSideEvent_FKTradeId",
            schema: "Exhibition",
            table: "TradeSideEvent",
            column: "FKTradeId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_TradeSideEvent_LastUpdateUserId",
            schema: "Exhibition",
            table: "TradeSideEvent",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_TradeSponsors_CreationUserId",
            schema: "Exhibition",
            table: "TradeSponsors",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_TradeSponsors_FKTradeId",
            schema: "Exhibition",
            table: "TradeSponsors",
            column: "FKTradeId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_TradeSponsors_LastUpdateUserId",
            schema: "Exhibition",
            table: "TradeSponsors",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_TradeTargetEntities_CreationUserId",
            schema: "Exhibition",
            table: "TradeTargetEntities",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_TradeTargetEntities_FKTradeId",
            schema: "Exhibition",
            table: "TradeTargetEntities",
            column: "FKTradeId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_TradeTargetEntities_LastUpdateUserId",
            schema: "Exhibition",
            table: "TradeTargetEntities",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_TradeTargetGroups_CreationUserId",
            schema: "Exhibition",
            table: "TradeTargetGroups",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_TradeTargetGroups_FkTargetGroup",
            schema: "Exhibition",
            table: "TradeTargetGroups",
            column: "FkTargetGroup"
        );

        migrationBuilder.CreateIndex(
            name: "IX_TradeTargetGroups_FKTradeId",
            schema: "Exhibition",
            table: "TradeTargetGroups",
            column: "FKTradeId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_TradeTargetGroups_LastUpdateUserId",
            schema: "Exhibition",
            table: "TradeTargetGroups",
            column: "LastUpdateUserId"
        );
    }
}
