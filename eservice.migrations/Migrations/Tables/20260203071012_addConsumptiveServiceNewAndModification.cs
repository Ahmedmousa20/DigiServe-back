using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace infra.Migrations.Tables;

/// <inheritdoc />
public partial class addConsumptiveServiceNewAndModification : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Consumptive",
            schema: "Exhibition",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKEconomicSectionId = table.Column<int>(type: "int", nullable: false),
                FKClassificationGroupId = table.Column<int>(type: "int", nullable: false),
                FKCategoryId = table.Column<int>(type: "int", nullable: false),
                DescriptionAr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Goals = table.Column<string>(type: "nvarchar(max)", nullable: false),
                AttendeesNumber = table.Column<int>(type: "int", nullable: false),
                IsLocalEvent = table.Column<bool>(type: "bit", nullable: false),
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
                Message = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                ShortName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Website = table.Column<string>(type: "nvarchar(max)", nullable: false),
                EventLocalOccurrencesPerYear = table.Column<int>(type: "int", nullable: false),
                EventUInternationalOccurrencesPerYear = table.Column<int>(type: "int", nullable: false),
                InternationalParticipantsCount = table.Column<int>(type: "int", nullable: false),
                LocalParticipantsCount = table.Column<int>(type: "int", nullable: false),
                HasEventSponsors = table.Column<bool>(type: "bit", nullable: true),
                HasAccompanyingEvents = table.Column<bool>(type: "bit", nullable: true),
                OtherTargetEntity = table.Column<string>(type: "nvarchar(max)", nullable: true),
                HasAssociatedLecturesOrWorkshops = table.Column<bool>(type: "bit", nullable: true),
                SpeakersCount = table.Column<int>(type: "int", nullable: true),
                ExhibitionAssociatedLecturesAndWorkshops = table.Column<string>(type: "nvarchar(max)", nullable: true),
                IsRepeated = table.Column<bool>(type: "bit", nullable: true),
                OwningEntityName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ConsumptiveActivity = table.Column<string>(type: "nvarchar(max)", nullable: true),
                AuthorizedPersonName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                IsEventHeldOnSeparateDays = table.Column<bool>(type: "bit", nullable: true),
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
                AuthorizationLetterAttachmentDocId = table.Column<string>(type: "nvarchar(max)", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Consumptive", x => x.Id);
                table.ForeignKey(
                    name: "FK_Consumptive_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_Consumptive_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_Consumptive_CalssificationGroup_FKClassificationGroupId",
                    column: x => x.FKClassificationGroupId,
                    principalSchema: "EconomicClassification",
                    principalTable: "CalssificationGroup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_Consumptive_CapabilitiesHeadquarter_FKLocationId",
                    column: x => x.FKLocationId,
                    principalSchema: "Accounts",
                    principalTable: "CapabilitiesHeadquarter",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_Consumptive_Category_FKCategoryId",
                    column: x => x.FKCategoryId,
                    principalSchema: "EconomicClassification",
                    principalTable: "Category",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_Consumptive_EconomicSections_FKEconomicSectionId",
                    column: x => x.FKEconomicSectionId,
                    principalSchema: "EconomicClassification",
                    principalTable: "EconomicSections",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_Consumptive_EnumValue_FKLocationCategoryId",
                    column: x => x.FKLocationCategoryId,
                    principalSchema: "Setting",
                    principalTable: "EnumValue",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_Consumptive_EventManager_FKEventManagerId",
                    column: x => x.FKEventManagerId,
                    principalSchema: "Services",
                    principalTable: "EventManager",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_Consumptive_Lookup_FKRegionId",
                    column: x => x.FKRegionId,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_Consumptive_Service_FKServiceId",
                    column: x => x.FKServiceId,
                    principalSchema: "Master",
                    principalTable: "Service",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_Consumptive_SubLookup_FKCityId",
                    column: x => x.FKCityId,
                    principalSchema: "Lookup",
                    principalTable: "SubLookup",
                    principalColumn: "Id"
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "ConsumptiveDates",
            schema: "Exhibition",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                IssueDateGregorian = table.Column<DateTime>(type: "datetime2", nullable: false),
                DueDateGregorian = table.Column<DateTime>(type: "datetime2", nullable: false),
                IssueDateHijri = table.Column<string>(type: "nvarchar(max)", nullable: false),
                DueDateHijri = table.Column<string>(type: "nvarchar(max)", nullable: false),
                ConsumptiveId = table.Column<int>(type: "int", nullable: true),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConsumptiveDates", x => x.Id);
                table.ForeignKey(
                    name: "FK_ConsumptiveDates_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConsumptiveDates_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConsumptiveDates_Consumptive_ConsumptiveId",
                    column: x => x.ConsumptiveId,
                    principalSchema: "Exhibition",
                    principalTable: "Consumptive",
                    principalColumn: "Id"
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "ConsumptiveHall",
            schema: "Exhibition",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKHallId = table.Column<int>(type: "int", nullable: false),
                FKConsumptiveId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConsumptiveHall", x => x.Id);
                table.ForeignKey(
                    name: "FK_ConsumptiveHall_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConsumptiveHall_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConsumptiveHall_Consumptive_FKConsumptiveId",
                    column: x => x.FKConsumptiveId,
                    principalSchema: "Exhibition",
                    principalTable: "Consumptive",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_ConsumptiveHall_Hall_FKHallId",
                    column: x => x.FKHallId,
                    principalSchema: "Accounts",
                    principalTable: "Hall",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "ConsumptiveLocalPreviousEventLocation",
            schema: "Exhibition",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FkCityId = table.Column<int>(type: "int", nullable: false),
                LocalVersionNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                LocalEventDateGregorian = table.Column<DateTime>(type: "datetime2", nullable: false),
                LocalEventDateHijri = table.Column<string>(type: "nvarchar(max)", nullable: false),
                FKConsumptiveId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConsumptiveLocalPreviousEventLocation", x => x.Id);
                table.ForeignKey(
                    name: "FK_ConsumptiveLocalPreviousEventLocation_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConsumptiveLocalPreviousEventLocation_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConsumptiveLocalPreviousEventLocation_Consumptive_FKConsumptiveId",
                    column: x => x.FKConsumptiveId,
                    principalSchema: "Exhibition",
                    principalTable: "Consumptive",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_ConsumptiveLocalPreviousEventLocation_Lookup_FkCityId",
                    column: x => x.FkCityId,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "ConsumptiveMediaCoverageLevel",
            schema: "Exhibition",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKConsumptiveId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                FkMediaCoverageLevel = table.Column<int>(type: "int", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConsumptiveMediaCoverageLevel", x => x.Id);
                table.ForeignKey(
                    name: "FK_ConsumptiveMediaCoverageLevel_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConsumptiveMediaCoverageLevel_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConsumptiveMediaCoverageLevel_Consumptive_FKConsumptiveId",
                    column: x => x.FKConsumptiveId,
                    principalSchema: "Exhibition",
                    principalTable: "Consumptive",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_ConsumptiveMediaCoverageLevel_Lookup_FkMediaCoverageLevel",
                    column: x => x.FkMediaCoverageLevel,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "ConsumptiveModification",
            schema: "Exhibition",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                ShortName = table.Column<string>(type: "nvarchar(max)", nullable: false),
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
                FKConsumptiveId = table.Column<int>(type: "int", nullable: false),
                EventLayoutDocId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                WorkplanDocId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                BokkEventLocationDocId = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                IsLocationCategoryPermenant = table.Column<bool>(type: "bit", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConsumptiveModification", x => x.Id);
                table.ForeignKey(
                    name: "FK_ConsumptiveModification_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConsumptiveModification_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConsumptiveModification_CapabilitiesHeadquarter_FKLocationId",
                    column: x => x.FKLocationId,
                    principalSchema: "Accounts",
                    principalTable: "CapabilitiesHeadquarter",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_ConsumptiveModification_Consumptive_FKConsumptiveId",
                    column: x => x.FKConsumptiveId,
                    principalSchema: "Exhibition",
                    principalTable: "Consumptive",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_ConsumptiveModification_EnumValue_FKLocationCategoryId",
                    column: x => x.FKLocationCategoryId,
                    principalSchema: "Setting",
                    principalTable: "EnumValue",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_ConsumptiveModification_Lookup_FKRegionId",
                    column: x => x.FKRegionId,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConsumptiveModification_Service_FKServiceId",
                    column: x => x.FKServiceId,
                    principalSchema: "Master",
                    principalTable: "Service",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_ConsumptiveModification_SubLookup_FKCityId",
                    column: x => x.FKCityId,
                    principalSchema: "Lookup",
                    principalTable: "SubLookup",
                    principalColumn: "Id"
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "ConsumptiveProduct",
            schema: "Exhibition",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                ProductType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                ParticipationRate = table.Column<string>(type: "nvarchar(max)", nullable: false),
                FKConsumptiveId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConsumptiveProduct", x => x.Id);
                table.ForeignKey(
                    name: "FK_ConsumptiveProduct_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConsumptiveProduct_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConsumptiveProduct_Consumptive_FKConsumptiveId",
                    column: x => x.FKConsumptiveId,
                    principalSchema: "Exhibition",
                    principalTable: "Consumptive",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "ConsumptiveSideEvent",
            schema: "Exhibition",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                DocId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                DocName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Description = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                FKConsumptiveId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConsumptiveSideEvent", x => x.Id);
                table.ForeignKey(
                    name: "FK_ConsumptiveSideEvent_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConsumptiveSideEvent_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConsumptiveSideEvent_Consumptive_FKConsumptiveId",
                    column: x => x.FKConsumptiveId,
                    principalSchema: "Exhibition",
                    principalTable: "Consumptive",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "ConsumptiveSponsors",
            schema: "Exhibition",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                SponsorName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                SponsorshipCategory = table.Column<string>(type: "nvarchar(max)", nullable: false),
                FKConsumptiveId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConsumptiveSponsors", x => x.Id);
                table.ForeignKey(
                    name: "FK_ConsumptiveSponsors_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConsumptiveSponsors_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConsumptiveSponsors_Consumptive_FKConsumptiveId",
                    column: x => x.FKConsumptiveId,
                    principalSchema: "Exhibition",
                    principalTable: "Consumptive",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "ConsumptiveTargetEntities",
            schema: "Exhibition",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FkTargetEntity = table.Column<int>(type: "int", nullable: false),
                FKConsumptiveId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConsumptiveTargetEntities", x => x.Id);
                table.ForeignKey(
                    name: "FK_ConsumptiveTargetEntities_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConsumptiveTargetEntities_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConsumptiveTargetEntities_Consumptive_FKConsumptiveId",
                    column: x => x.FKConsumptiveId,
                    principalSchema: "Exhibition",
                    principalTable: "Consumptive",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_ConsumptiveTargetEntities_Lookup_FkTargetEntity",
                    column: x => x.FkTargetEntity,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "ConsumptiveTargetGroups",
            schema: "Exhibition",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FkTargetGroup = table.Column<int>(type: "int", nullable: false),
                FKConsumptiveId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConsumptiveTargetGroups", x => x.Id);
                table.ForeignKey(
                    name: "FK_ConsumptiveTargetGroups_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConsumptiveTargetGroups_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConsumptiveTargetGroups_Consumptive_FKConsumptiveId",
                    column: x => x.FKConsumptiveId,
                    principalSchema: "Exhibition",
                    principalTable: "Consumptive",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_ConsumptiveTargetGroups_Lookup_FkTargetGroup",
                    column: x => x.FkTargetGroup,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "ConsumptiveModificationDates",
            schema: "Exhibition",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                IssueDateGregorian = table.Column<DateTime>(type: "datetime2", nullable: false),
                DueDateGregorian = table.Column<DateTime>(type: "datetime2", nullable: false),
                IssueDateHijri = table.Column<string>(type: "nvarchar(max)", nullable: false),
                DueDateHijri = table.Column<string>(type: "nvarchar(max)", nullable: false),
                ConsumptiveModificationId = table.Column<int>(type: "int", nullable: true),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConsumptiveModificationDates", x => x.Id);
                table.ForeignKey(
                    name: "FK_ConsumptiveModificationDates_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConsumptiveModificationDates_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConsumptiveModificationDates_ConsumptiveModification_ConsumptiveModificationId",
                    column: x => x.ConsumptiveModificationId,
                    principalSchema: "Exhibition",
                    principalTable: "ConsumptiveModification",
                    principalColumn: "Id"
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "ConsumptiveModificationHall",
            schema: "Exhibition",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                ConsumptiveModificationId = table.Column<int>(type: "int", nullable: false),
                FKHallId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConsumptiveModificationHall", x => x.Id);
                table.ForeignKey(
                    name: "FK_ConsumptiveModificationHall_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConsumptiveModificationHall_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConsumptiveModificationHall_ConsumptiveModification_ConsumptiveModificationId",
                    column: x => x.ConsumptiveModificationId,
                    principalSchema: "Exhibition",
                    principalTable: "ConsumptiveModification",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_ConsumptiveModificationHall_Hall_FKHallId",
                    column: x => x.FKHallId,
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
            values: new object[,]
            {
                {
                    76,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    null,
                    13,
                    true,
                    null,
                    null,
                    "The Lecture modification request has been approved",
                    "تمت الموافقة على طلب التعديل لخدمة المحاضرة",
                },
                {
                    77,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    null,
                    13,
                    true,
                    null,
                    null,
                    "The Consumptive modification request has been approved",
                    "تمت الموافقة على طلب التعديل لخدمة الإستهلاكي",
                },
            }
        );

        migrationBuilder.CreateIndex(
            name: "IX_Consumptive_CreationUserId",
            schema: "Exhibition",
            table: "Consumptive",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Consumptive_FKCategoryId",
            schema: "Exhibition",
            table: "Consumptive",
            column: "FKCategoryId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Consumptive_FKCityId",
            schema: "Exhibition",
            table: "Consumptive",
            column: "FKCityId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Consumptive_FKClassificationGroupId",
            schema: "Exhibition",
            table: "Consumptive",
            column: "FKClassificationGroupId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Consumptive_FKEconomicSectionId",
            schema: "Exhibition",
            table: "Consumptive",
            column: "FKEconomicSectionId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Consumptive_FKEventManagerId",
            schema: "Exhibition",
            table: "Consumptive",
            column: "FKEventManagerId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Consumptive_FKLocationCategoryId",
            schema: "Exhibition",
            table: "Consumptive",
            column: "FKLocationCategoryId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Consumptive_FKLocationId",
            schema: "Exhibition",
            table: "Consumptive",
            column: "FKLocationId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Consumptive_FKRegionId",
            schema: "Exhibition",
            table: "Consumptive",
            column: "FKRegionId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Consumptive_FKServiceId",
            schema: "Exhibition",
            table: "Consumptive",
            column: "FKServiceId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Consumptive_LastUpdateUserId",
            schema: "Exhibition",
            table: "Consumptive",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConsumptiveDates_ConsumptiveId",
            schema: "Exhibition",
            table: "ConsumptiveDates",
            column: "ConsumptiveId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConsumptiveDates_CreationUserId",
            schema: "Exhibition",
            table: "ConsumptiveDates",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConsumptiveDates_LastUpdateUserId",
            schema: "Exhibition",
            table: "ConsumptiveDates",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConsumptiveHall_CreationUserId",
            schema: "Exhibition",
            table: "ConsumptiveHall",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConsumptiveHall_FKConsumptiveId",
            schema: "Exhibition",
            table: "ConsumptiveHall",
            column: "FKConsumptiveId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConsumptiveHall_FKHallId",
            schema: "Exhibition",
            table: "ConsumptiveHall",
            column: "FKHallId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConsumptiveHall_LastUpdateUserId",
            schema: "Exhibition",
            table: "ConsumptiveHall",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConsumptiveLocalPreviousEventLocation_CreationUserId",
            schema: "Exhibition",
            table: "ConsumptiveLocalPreviousEventLocation",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConsumptiveLocalPreviousEventLocation_FkCityId",
            schema: "Exhibition",
            table: "ConsumptiveLocalPreviousEventLocation",
            column: "FkCityId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConsumptiveLocalPreviousEventLocation_FKConsumptiveId",
            schema: "Exhibition",
            table: "ConsumptiveLocalPreviousEventLocation",
            column: "FKConsumptiveId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConsumptiveLocalPreviousEventLocation_LastUpdateUserId",
            schema: "Exhibition",
            table: "ConsumptiveLocalPreviousEventLocation",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConsumptiveMediaCoverageLevel_CreationUserId",
            schema: "Exhibition",
            table: "ConsumptiveMediaCoverageLevel",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConsumptiveMediaCoverageLevel_FKConsumptiveId",
            schema: "Exhibition",
            table: "ConsumptiveMediaCoverageLevel",
            column: "FKConsumptiveId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConsumptiveMediaCoverageLevel_FkMediaCoverageLevel",
            schema: "Exhibition",
            table: "ConsumptiveMediaCoverageLevel",
            column: "FkMediaCoverageLevel"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConsumptiveMediaCoverageLevel_LastUpdateUserId",
            schema: "Exhibition",
            table: "ConsumptiveMediaCoverageLevel",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConsumptiveModification_CreationUserId",
            schema: "Exhibition",
            table: "ConsumptiveModification",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConsumptiveModification_FKCityId",
            schema: "Exhibition",
            table: "ConsumptiveModification",
            column: "FKCityId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConsumptiveModification_FKConsumptiveId",
            schema: "Exhibition",
            table: "ConsumptiveModification",
            column: "FKConsumptiveId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConsumptiveModification_FKLocationCategoryId",
            schema: "Exhibition",
            table: "ConsumptiveModification",
            column: "FKLocationCategoryId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConsumptiveModification_FKLocationId",
            schema: "Exhibition",
            table: "ConsumptiveModification",
            column: "FKLocationId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConsumptiveModification_FKRegionId",
            schema: "Exhibition",
            table: "ConsumptiveModification",
            column: "FKRegionId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConsumptiveModification_FKServiceId",
            schema: "Exhibition",
            table: "ConsumptiveModification",
            column: "FKServiceId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConsumptiveModification_LastUpdateUserId",
            schema: "Exhibition",
            table: "ConsumptiveModification",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConsumptiveModificationDates_ConsumptiveModificationId",
            schema: "Exhibition",
            table: "ConsumptiveModificationDates",
            column: "ConsumptiveModificationId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConsumptiveModificationDates_CreationUserId",
            schema: "Exhibition",
            table: "ConsumptiveModificationDates",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConsumptiveModificationDates_LastUpdateUserId",
            schema: "Exhibition",
            table: "ConsumptiveModificationDates",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConsumptiveModificationHall_ConsumptiveModificationId",
            schema: "Exhibition",
            table: "ConsumptiveModificationHall",
            column: "ConsumptiveModificationId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConsumptiveModificationHall_CreationUserId",
            schema: "Exhibition",
            table: "ConsumptiveModificationHall",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConsumptiveModificationHall_FKHallId",
            schema: "Exhibition",
            table: "ConsumptiveModificationHall",
            column: "FKHallId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConsumptiveModificationHall_LastUpdateUserId",
            schema: "Exhibition",
            table: "ConsumptiveModificationHall",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConsumptiveProduct_CreationUserId",
            schema: "Exhibition",
            table: "ConsumptiveProduct",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConsumptiveProduct_FKConsumptiveId",
            schema: "Exhibition",
            table: "ConsumptiveProduct",
            column: "FKConsumptiveId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConsumptiveProduct_LastUpdateUserId",
            schema: "Exhibition",
            table: "ConsumptiveProduct",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConsumptiveSideEvent_CreationUserId",
            schema: "Exhibition",
            table: "ConsumptiveSideEvent",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConsumptiveSideEvent_FKConsumptiveId",
            schema: "Exhibition",
            table: "ConsumptiveSideEvent",
            column: "FKConsumptiveId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConsumptiveSideEvent_LastUpdateUserId",
            schema: "Exhibition",
            table: "ConsumptiveSideEvent",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConsumptiveSponsors_CreationUserId",
            schema: "Exhibition",
            table: "ConsumptiveSponsors",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConsumptiveSponsors_FKConsumptiveId",
            schema: "Exhibition",
            table: "ConsumptiveSponsors",
            column: "FKConsumptiveId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConsumptiveSponsors_LastUpdateUserId",
            schema: "Exhibition",
            table: "ConsumptiveSponsors",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConsumptiveTargetEntities_CreationUserId",
            schema: "Exhibition",
            table: "ConsumptiveTargetEntities",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConsumptiveTargetEntities_FKConsumptiveId",
            schema: "Exhibition",
            table: "ConsumptiveTargetEntities",
            column: "FKConsumptiveId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConsumptiveTargetEntities_FkTargetEntity",
            schema: "Exhibition",
            table: "ConsumptiveTargetEntities",
            column: "FkTargetEntity"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConsumptiveTargetEntities_LastUpdateUserId",
            schema: "Exhibition",
            table: "ConsumptiveTargetEntities",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConsumptiveTargetGroups_CreationUserId",
            schema: "Exhibition",
            table: "ConsumptiveTargetGroups",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConsumptiveTargetGroups_FKConsumptiveId",
            schema: "Exhibition",
            table: "ConsumptiveTargetGroups",
            column: "FKConsumptiveId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConsumptiveTargetGroups_FkTargetGroup",
            schema: "Exhibition",
            table: "ConsumptiveTargetGroups",
            column: "FkTargetGroup"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConsumptiveTargetGroups_LastUpdateUserId",
            schema: "Exhibition",
            table: "ConsumptiveTargetGroups",
            column: "LastUpdateUserId"
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "ConsumptiveDates", schema: "Exhibition");

        migrationBuilder.DropTable(name: "ConsumptiveHall", schema: "Exhibition");

        migrationBuilder.DropTable(name: "ConsumptiveLocalPreviousEventLocation", schema: "Exhibition");

        migrationBuilder.DropTable(name: "ConsumptiveMediaCoverageLevel", schema: "Exhibition");

        migrationBuilder.DropTable(name: "ConsumptiveModificationDates", schema: "Exhibition");

        migrationBuilder.DropTable(name: "ConsumptiveModificationHall", schema: "Exhibition");

        migrationBuilder.DropTable(name: "ConsumptiveProduct", schema: "Exhibition");

        migrationBuilder.DropTable(name: "ConsumptiveSideEvent", schema: "Exhibition");

        migrationBuilder.DropTable(name: "ConsumptiveSponsors", schema: "Exhibition");

        migrationBuilder.DropTable(name: "ConsumptiveTargetEntities", schema: "Exhibition");

        migrationBuilder.DropTable(name: "ConsumptiveTargetGroups", schema: "Exhibition");

        migrationBuilder.DropTable(name: "ConsumptiveModification", schema: "Exhibition");

        migrationBuilder.DropTable(name: "Consumptive", schema: "Exhibition");

        migrationBuilder.DeleteData(schema: "Setting", table: "EnumValue", keyColumn: "Id", keyValue: 76);

        migrationBuilder.DeleteData(schema: "Setting", table: "EnumValue", keyColumn: "Id", keyValue: 77);
    }
}
