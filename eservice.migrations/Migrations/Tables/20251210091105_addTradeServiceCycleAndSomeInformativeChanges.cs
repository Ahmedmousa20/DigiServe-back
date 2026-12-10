using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables;

/// <inheritdoc />
public partial class addTradeServiceCycleAndSomeInformativeChanges : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(
            name: "IssueDate",
            schema: "Exhibition",
            table: "Informative",
            newName: "IssueDateGregorian"
        );

        migrationBuilder.RenameColumn(
            name: "DueDate",
            schema: "Exhibition",
            table: "Informative",
            newName: "DueDateGregorian"
        );

        migrationBuilder.AddColumn<bool>(
            name: "AddedToElectronicPortalCalendar",
            schema: "Exhibition",
            table: "Informative",
            type: "bit",
            nullable: false,
            defaultValue: false
        );

        migrationBuilder.AddColumn<bool>(
            name: "AgreeToTermsAndConditions",
            schema: "Exhibition",
            table: "Informative",
            type: "bit",
            nullable: false,
            defaultValue: false
        );

        migrationBuilder.AddColumn<bool>(
            name: "ConfirmInformationAccuracy",
            schema: "Exhibition",
            table: "Informative",
            type: "bit",
            nullable: false,
            defaultValue: false
        );

        migrationBuilder.AddColumn<string>(
            name: "DueDateHijri",
            schema: "Exhibition",
            table: "Informative",
            type: "nvarchar(max)",
            nullable: false,
            defaultValue: ""
        );

        migrationBuilder.AddColumn<bool>(
            name: "IsFeesNonRefundableAfterApproval",
            schema: "Exhibition",
            table: "Informative",
            type: "bit",
            nullable: false,
            defaultValue: false
        );

        migrationBuilder.AddColumn<string>(
            name: "IssueDateHijri",
            schema: "Exhibition",
            table: "Informative",
            type: "nvarchar(max)",
            nullable: false,
            defaultValue: ""
        );

        migrationBuilder.CreateTable(
            name: "Trade",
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
                Region = table.Column<string>(type: "nvarchar(max)", nullable: true),
                City = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                IsEventOwnerGovernmentOrOther = table.Column<bool>(type: "bit", nullable: false),
                IsInsideKingdom = table.Column<bool>(type: "bit", nullable: false),
                UnifiedNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                AuthorizationLetterAttachmentDocId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                InternationalParticipantsCount = table.Column<int>(type: "int", nullable: false),
                LocalParticipantsCount = table.Column<int>(type: "int", nullable: false),
                HasEventSponsors = table.Column<bool>(type: "bit", nullable: true),
                HasAccompanyingEvents = table.Column<bool>(type: "bit", nullable: true),
                OtherTargetEntity = table.Column<int>(type: "int", nullable: false),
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
                FKRegionId = table.Column<int>(type: "int", nullable: true),
                FKCityId = table.Column<int>(type: "int", nullable: true),
                FKLocationId = table.Column<int>(type: "int", nullable: true),
                NumberRegions = table.Column<int>(type: "int", nullable: false),
                FKServiceId = table.Column<int>(type: "int", nullable: false),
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
                FKHallId = table.Column<int>(type: "int", nullable: false),
                FKTradeId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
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
                FkMediaCoverageLevel = table.Column<int>(type: "int", nullable: false),
                FKTradeId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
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
                FkTargetEntity = table.Column<int>(type: "int", nullable: false),
                FKTradeId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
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
                FkTargetGroup = table.Column<int>(type: "int", nullable: false),
                FKTradeId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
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

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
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

        migrationBuilder.DropColumn(
            name: "AddedToElectronicPortalCalendar",
            schema: "Exhibition",
            table: "Informative"
        );

        migrationBuilder.DropColumn(name: "AgreeToTermsAndConditions", schema: "Exhibition", table: "Informative");

        migrationBuilder.DropColumn(name: "ConfirmInformationAccuracy", schema: "Exhibition", table: "Informative");

        migrationBuilder.DropColumn(name: "DueDateHijri", schema: "Exhibition", table: "Informative");

        migrationBuilder.DropColumn(
            name: "IsFeesNonRefundableAfterApproval",
            schema: "Exhibition",
            table: "Informative"
        );

        migrationBuilder.DropColumn(name: "IssueDateHijri", schema: "Exhibition", table: "Informative");

        migrationBuilder.RenameColumn(
            name: "IssueDateGregorian",
            schema: "Exhibition",
            table: "Informative",
            newName: "IssueDate"
        );

        migrationBuilder.RenameColumn(
            name: "DueDateGregorian",
            schema: "Exhibition",
            table: "Informative",
            newName: "DueDate"
        );
    }
}
