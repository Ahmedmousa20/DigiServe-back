using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables;

/// <inheritdoc />
public partial class addSummitServicesTables : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(name: "Summit");

        migrationBuilder.CreateTable(
            name: "ConcourseCommercial_New",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                InternationalParticipantsCount = table.Column<int>(type: "int", nullable: false),
                LocalParticipantsCount = table.Column<int>(type: "int", nullable: false),
                AmountOfRentedSpace = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                HasAccompanyingEvents = table.Column<bool>(type: "bit", nullable: true),
                HasSponsorsAndParticipantsExhibition = table.Column<bool>(type: "bit", nullable: false),
                LocalExhibitorsCount = table.Column<int>(type: "int", nullable: true),
                InternationalExhibitorsCount = table.Column<int>(type: "int", nullable: true),
                TotalPlannedAllocatedArea = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                RequestNumber = table.Column<string>(type: "nvarchar(450)", nullable: false),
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
                FKEconomicSectionId = table.Column<int>(type: "int", nullable: false),
                FKClassificationGroupId = table.Column<int>(type: "int", nullable: false),
                FKCategoryId = table.Column<int>(type: "int", nullable: false),
                DescriptionAr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Goals = table.Column<string>(type: "nvarchar(max)", nullable: false),
                LocalAttendeesNumber = table.Column<int>(type: "int", nullable: false),
                InternationalAttendeesNumber = table.Column<int>(type: "int", nullable: false),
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
                HasFees = table.Column<bool>(type: "bit", nullable: false),
                Vision = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                Message = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                ShortName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Website = table.Column<string>(type: "nvarchar(max)", nullable: false),
                EventLocalOccurrencesPerYear = table.Column<int>(type: "int", nullable: false),
                EventUInternationalOccurrencesPerYear = table.Column<int>(type: "int", nullable: false),
                HasEventSponsors = table.Column<bool>(type: "bit", nullable: true),
                OtherTargetEntity = table.Column<string>(type: "nvarchar(max)", nullable: true),
                HasAssociatedLecturesOrWorkshops = table.Column<bool>(type: "bit", nullable: true),
                SpeakersCount = table.Column<int>(type: "int", nullable: true),
                SummitAssociatedLecturesAndWorkshops = table.Column<string>(type: "nvarchar(max)", nullable: true),
                IsRepeated = table.Column<bool>(type: "bit", nullable: true),
                OwningEntityName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ConcourseActivity = table.Column<string>(type: "nvarchar(max)", nullable: true),
                AuthorizedPersonName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                LocalMaleSpeakersCount = table.Column<int>(type: "int", nullable: false),
                InternationalMaleSpeakersCount = table.Column<int>(type: "int", nullable: false),
                LocalFemaleSpeakersCount = table.Column<int>(type: "int", nullable: false),
                InternationalFemaleSpeakersCount = table.Column<int>(type: "int", nullable: false),
                ParticipatingCountriesCountForSpeakerOrSponsor = table.Column<int>(type: "int", nullable: false),
                HasRegisteredAuthoritySpeakers = table.Column<bool>(type: "bit", nullable: false),
                HasExternalSpeakers = table.Column<bool>(type: "bit", nullable: false),
                ExternalSpeakersDocId = table.Column<string>(type: "nvarchar(max)", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConcourseCommercial_New", x => x.Id);
                table.ForeignKey(
                    name: "FK_ConcourseCommercial_New_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConcourseCommercial_New_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConcourseCommercial_New_CalssificationGroup_FKClassificationGroupId",
                    column: x => x.FKClassificationGroupId,
                    principalSchema: "EconomicClassification",
                    principalTable: "CalssificationGroup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_ConcourseCommercial_New_CapabilitiesHeadquarter_FKLocationId",
                    column: x => x.FKLocationId,
                    principalSchema: "Accounts",
                    principalTable: "CapabilitiesHeadquarter",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConcourseCommercial_New_Category_FKCategoryId",
                    column: x => x.FKCategoryId,
                    principalSchema: "EconomicClassification",
                    principalTable: "Category",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_ConcourseCommercial_New_EconomicSections_FKEconomicSectionId",
                    column: x => x.FKEconomicSectionId,
                    principalSchema: "EconomicClassification",
                    principalTable: "EconomicSections",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_ConcourseCommercial_New_EnumValue_FKLocationCategoryId",
                    column: x => x.FKLocationCategoryId,
                    principalSchema: "Setting",
                    principalTable: "EnumValue",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConcourseCommercial_New_EventManager_FKEventManagerId",
                    column: x => x.FKEventManagerId,
                    principalSchema: "Services",
                    principalTable: "EventManager",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_ConcourseCommercial_New_Lookup_FKRegionId",
                    column: x => x.FKRegionId,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConcourseCommercial_New_Service_FKServiceId",
                    column: x => x.FKServiceId,
                    principalSchema: "Master",
                    principalTable: "Service",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_ConcourseCommercial_New_SubLookup_FKCityId",
                    column: x => x.FKCityId,
                    principalSchema: "Lookup",
                    principalTable: "SubLookup",
                    principalColumn: "Id"
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "ConcourseConsumptive_New",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                InternationalParticipantsCount = table.Column<int>(type: "int", nullable: false),
                LocalParticipantsCount = table.Column<int>(type: "int", nullable: false),
                AmountOfRentedSpace = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                HasAccompanyingEvents = table.Column<bool>(type: "bit", nullable: true),
                HasSponsorsAndParticipantsExhibition = table.Column<bool>(type: "bit", nullable: false),
                LocalExhibitorsCount = table.Column<int>(type: "int", nullable: true),
                InternationalExhibitorsCount = table.Column<int>(type: "int", nullable: true),
                TotalPlannedAllocatedArea = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                RequestNumber = table.Column<string>(type: "nvarchar(450)", nullable: false),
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
                FKEconomicSectionId = table.Column<int>(type: "int", nullable: false),
                FKClassificationGroupId = table.Column<int>(type: "int", nullable: false),
                FKCategoryId = table.Column<int>(type: "int", nullable: false),
                DescriptionAr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Goals = table.Column<string>(type: "nvarchar(max)", nullable: false),
                LocalAttendeesNumber = table.Column<int>(type: "int", nullable: false),
                InternationalAttendeesNumber = table.Column<int>(type: "int", nullable: false),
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
                HasFees = table.Column<bool>(type: "bit", nullable: false),
                Vision = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                Message = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                ShortName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Website = table.Column<string>(type: "nvarchar(max)", nullable: false),
                EventLocalOccurrencesPerYear = table.Column<int>(type: "int", nullable: false),
                EventUInternationalOccurrencesPerYear = table.Column<int>(type: "int", nullable: false),
                HasEventSponsors = table.Column<bool>(type: "bit", nullable: true),
                OtherTargetEntity = table.Column<string>(type: "nvarchar(max)", nullable: true),
                HasAssociatedLecturesOrWorkshops = table.Column<bool>(type: "bit", nullable: true),
                SpeakersCount = table.Column<int>(type: "int", nullable: true),
                SummitAssociatedLecturesAndWorkshops = table.Column<string>(type: "nvarchar(max)", nullable: true),
                IsRepeated = table.Column<bool>(type: "bit", nullable: true),
                OwningEntityName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ConcourseActivity = table.Column<string>(type: "nvarchar(max)", nullable: true),
                AuthorizedPersonName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                LocalMaleSpeakersCount = table.Column<int>(type: "int", nullable: false),
                InternationalMaleSpeakersCount = table.Column<int>(type: "int", nullable: false),
                LocalFemaleSpeakersCount = table.Column<int>(type: "int", nullable: false),
                InternationalFemaleSpeakersCount = table.Column<int>(type: "int", nullable: false),
                ParticipatingCountriesCountForSpeakerOrSponsor = table.Column<int>(type: "int", nullable: false),
                HasRegisteredAuthoritySpeakers = table.Column<bool>(type: "bit", nullable: false),
                HasExternalSpeakers = table.Column<bool>(type: "bit", nullable: false),
                ExternalSpeakersDocId = table.Column<string>(type: "nvarchar(max)", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConcourseConsumptive_New", x => x.Id);
                table.ForeignKey(
                    name: "FK_ConcourseConsumptive_New_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConcourseConsumptive_New_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConcourseConsumptive_New_CalssificationGroup_FKClassificationGroupId",
                    column: x => x.FKClassificationGroupId,
                    principalSchema: "EconomicClassification",
                    principalTable: "CalssificationGroup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_ConcourseConsumptive_New_CapabilitiesHeadquarter_FKLocationId",
                    column: x => x.FKLocationId,
                    principalSchema: "Accounts",
                    principalTable: "CapabilitiesHeadquarter",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConcourseConsumptive_New_Category_FKCategoryId",
                    column: x => x.FKCategoryId,
                    principalSchema: "EconomicClassification",
                    principalTable: "Category",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_ConcourseConsumptive_New_EconomicSections_FKEconomicSectionId",
                    column: x => x.FKEconomicSectionId,
                    principalSchema: "EconomicClassification",
                    principalTable: "EconomicSections",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_ConcourseConsumptive_New_EnumValue_FKLocationCategoryId",
                    column: x => x.FKLocationCategoryId,
                    principalSchema: "Setting",
                    principalTable: "EnumValue",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConcourseConsumptive_New_EventManager_FKEventManagerId",
                    column: x => x.FKEventManagerId,
                    principalSchema: "Services",
                    principalTable: "EventManager",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_ConcourseConsumptive_New_Lookup_FKRegionId",
                    column: x => x.FKRegionId,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConcourseConsumptive_New_Service_FKServiceId",
                    column: x => x.FKServiceId,
                    principalSchema: "Master",
                    principalTable: "Service",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_ConcourseConsumptive_New_SubLookup_FKCityId",
                    column: x => x.FKCityId,
                    principalSchema: "Lookup",
                    principalTable: "SubLookup",
                    principalColumn: "Id"
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "Conference_New",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                HasAccompanyingEvents = table.Column<bool>(type: "bit", nullable: true),
                AmountOfRentedSpace = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                InternationalParticipantsCount = table.Column<int>(type: "int", nullable: true),
                LocalParticipantsCount = table.Column<int>(type: "int", nullable: true),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                RequestNumber = table.Column<string>(type: "nvarchar(450)", nullable: false),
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
                FKEconomicSectionId = table.Column<int>(type: "int", nullable: false),
                FKClassificationGroupId = table.Column<int>(type: "int", nullable: false),
                FKCategoryId = table.Column<int>(type: "int", nullable: false),
                DescriptionAr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Goals = table.Column<string>(type: "nvarchar(max)", nullable: false),
                LocalAttendeesNumber = table.Column<int>(type: "int", nullable: false),
                InternationalAttendeesNumber = table.Column<int>(type: "int", nullable: false),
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
                HasFees = table.Column<bool>(type: "bit", nullable: false),
                Vision = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                Message = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                ShortName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Website = table.Column<string>(type: "nvarchar(max)", nullable: false),
                EventLocalOccurrencesPerYear = table.Column<int>(type: "int", nullable: false),
                EventUInternationalOccurrencesPerYear = table.Column<int>(type: "int", nullable: false),
                HasEventSponsors = table.Column<bool>(type: "bit", nullable: true),
                OtherTargetEntity = table.Column<string>(type: "nvarchar(max)", nullable: true),
                HasAssociatedLecturesOrWorkshops = table.Column<bool>(type: "bit", nullable: true),
                SpeakersCount = table.Column<int>(type: "int", nullable: true),
                SummitAssociatedLecturesAndWorkshops = table.Column<string>(type: "nvarchar(max)", nullable: true),
                IsRepeated = table.Column<bool>(type: "bit", nullable: true),
                OwningEntityName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ConcourseActivity = table.Column<string>(type: "nvarchar(max)", nullable: true),
                AuthorizedPersonName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                LocalMaleSpeakersCount = table.Column<int>(type: "int", nullable: false),
                InternationalMaleSpeakersCount = table.Column<int>(type: "int", nullable: false),
                LocalFemaleSpeakersCount = table.Column<int>(type: "int", nullable: false),
                InternationalFemaleSpeakersCount = table.Column<int>(type: "int", nullable: false),
                ParticipatingCountriesCountForSpeakerOrSponsor = table.Column<int>(type: "int", nullable: false),
                HasRegisteredAuthoritySpeakers = table.Column<bool>(type: "bit", nullable: false),
                HasExternalSpeakers = table.Column<bool>(type: "bit", nullable: false),
                ExternalSpeakersDocId = table.Column<string>(type: "nvarchar(max)", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Conference_New", x => x.Id);
                table.ForeignKey(
                    name: "FK_Conference_New_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_Conference_New_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_Conference_New_CalssificationGroup_FKClassificationGroupId",
                    column: x => x.FKClassificationGroupId,
                    principalSchema: "EconomicClassification",
                    principalTable: "CalssificationGroup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_Conference_New_CapabilitiesHeadquarter_FKLocationId",
                    column: x => x.FKLocationId,
                    principalSchema: "Accounts",
                    principalTable: "CapabilitiesHeadquarter",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_Conference_New_Category_FKCategoryId",
                    column: x => x.FKCategoryId,
                    principalSchema: "EconomicClassification",
                    principalTable: "Category",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_Conference_New_EconomicSections_FKEconomicSectionId",
                    column: x => x.FKEconomicSectionId,
                    principalSchema: "EconomicClassification",
                    principalTable: "EconomicSections",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_Conference_New_EnumValue_FKLocationCategoryId",
                    column: x => x.FKLocationCategoryId,
                    principalSchema: "Setting",
                    principalTable: "EnumValue",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_Conference_New_EventManager_FKEventManagerId",
                    column: x => x.FKEventManagerId,
                    principalSchema: "Services",
                    principalTable: "EventManager",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_Conference_New_Lookup_FKRegionId",
                    column: x => x.FKRegionId,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_Conference_New_Service_FKServiceId",
                    column: x => x.FKServiceId,
                    principalSchema: "Master",
                    principalTable: "Service",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_Conference_New_SubLookup_FKCityId",
                    column: x => x.FKCityId,
                    principalSchema: "Lookup",
                    principalTable: "SubLookup",
                    principalColumn: "Id"
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "Forum_New",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                HasAccompanyingEvents = table.Column<bool>(type: "bit", nullable: true),
                AmountOfRentedSpace = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                InternationalParticipantsCount = table.Column<int>(type: "int", nullable: true),
                LocalParticipantsCount = table.Column<int>(type: "int", nullable: true),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                RequestNumber = table.Column<string>(type: "nvarchar(450)", nullable: false),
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
                FKEconomicSectionId = table.Column<int>(type: "int", nullable: false),
                FKClassificationGroupId = table.Column<int>(type: "int", nullable: false),
                FKCategoryId = table.Column<int>(type: "int", nullable: false),
                DescriptionAr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Goals = table.Column<string>(type: "nvarchar(max)", nullable: false),
                LocalAttendeesNumber = table.Column<int>(type: "int", nullable: false),
                InternationalAttendeesNumber = table.Column<int>(type: "int", nullable: false),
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
                HasFees = table.Column<bool>(type: "bit", nullable: false),
                Vision = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                Message = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                ShortName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Website = table.Column<string>(type: "nvarchar(max)", nullable: false),
                EventLocalOccurrencesPerYear = table.Column<int>(type: "int", nullable: false),
                EventUInternationalOccurrencesPerYear = table.Column<int>(type: "int", nullable: false),
                HasEventSponsors = table.Column<bool>(type: "bit", nullable: true),
                OtherTargetEntity = table.Column<string>(type: "nvarchar(max)", nullable: true),
                HasAssociatedLecturesOrWorkshops = table.Column<bool>(type: "bit", nullable: true),
                SpeakersCount = table.Column<int>(type: "int", nullable: true),
                SummitAssociatedLecturesAndWorkshops = table.Column<string>(type: "nvarchar(max)", nullable: true),
                IsRepeated = table.Column<bool>(type: "bit", nullable: true),
                OwningEntityName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ConcourseActivity = table.Column<string>(type: "nvarchar(max)", nullable: true),
                AuthorizedPersonName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                LocalMaleSpeakersCount = table.Column<int>(type: "int", nullable: false),
                InternationalMaleSpeakersCount = table.Column<int>(type: "int", nullable: false),
                LocalFemaleSpeakersCount = table.Column<int>(type: "int", nullable: false),
                InternationalFemaleSpeakersCount = table.Column<int>(type: "int", nullable: false),
                ParticipatingCountriesCountForSpeakerOrSponsor = table.Column<int>(type: "int", nullable: false),
                HasRegisteredAuthoritySpeakers = table.Column<bool>(type: "bit", nullable: false),
                HasExternalSpeakers = table.Column<bool>(type: "bit", nullable: false),
                ExternalSpeakersDocId = table.Column<string>(type: "nvarchar(max)", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Forum_New", x => x.Id);
                table.ForeignKey(
                    name: "FK_Forum_New_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_Forum_New_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_Forum_New_CalssificationGroup_FKClassificationGroupId",
                    column: x => x.FKClassificationGroupId,
                    principalSchema: "EconomicClassification",
                    principalTable: "CalssificationGroup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_Forum_New_CapabilitiesHeadquarter_FKLocationId",
                    column: x => x.FKLocationId,
                    principalSchema: "Accounts",
                    principalTable: "CapabilitiesHeadquarter",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_Forum_New_Category_FKCategoryId",
                    column: x => x.FKCategoryId,
                    principalSchema: "EconomicClassification",
                    principalTable: "Category",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_Forum_New_EconomicSections_FKEconomicSectionId",
                    column: x => x.FKEconomicSectionId,
                    principalSchema: "EconomicClassification",
                    principalTable: "EconomicSections",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_Forum_New_EnumValue_FKLocationCategoryId",
                    column: x => x.FKLocationCategoryId,
                    principalSchema: "Setting",
                    principalTable: "EnumValue",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_Forum_New_EventManager_FKEventManagerId",
                    column: x => x.FKEventManagerId,
                    principalSchema: "Services",
                    principalTable: "EventManager",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_Forum_New_Lookup_FKRegionId",
                    column: x => x.FKRegionId,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_Forum_New_Service_FKServiceId",
                    column: x => x.FKServiceId,
                    principalSchema: "Master",
                    principalTable: "Service",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_Forum_New_SubLookup_FKCityId",
                    column: x => x.FKCityId,
                    principalSchema: "Lookup",
                    principalTable: "SubLookup",
                    principalColumn: "Id"
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "Seminar_New",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                RequestNumber = table.Column<string>(type: "nvarchar(450)", nullable: false),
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
                FKEconomicSectionId = table.Column<int>(type: "int", nullable: false),
                FKClassificationGroupId = table.Column<int>(type: "int", nullable: false),
                FKCategoryId = table.Column<int>(type: "int", nullable: false),
                DescriptionAr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Goals = table.Column<string>(type: "nvarchar(max)", nullable: false),
                LocalAttendeesNumber = table.Column<int>(type: "int", nullable: false),
                InternationalAttendeesNumber = table.Column<int>(type: "int", nullable: false),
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
                HasFees = table.Column<bool>(type: "bit", nullable: false),
                Vision = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                Message = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                ShortName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Website = table.Column<string>(type: "nvarchar(max)", nullable: false),
                EventLocalOccurrencesPerYear = table.Column<int>(type: "int", nullable: false),
                EventUInternationalOccurrencesPerYear = table.Column<int>(type: "int", nullable: false),
                HasEventSponsors = table.Column<bool>(type: "bit", nullable: true),
                OtherTargetEntity = table.Column<string>(type: "nvarchar(max)", nullable: true),
                HasAssociatedLecturesOrWorkshops = table.Column<bool>(type: "bit", nullable: true),
                SpeakersCount = table.Column<int>(type: "int", nullable: true),
                SummitAssociatedLecturesAndWorkshops = table.Column<string>(type: "nvarchar(max)", nullable: true),
                IsRepeated = table.Column<bool>(type: "bit", nullable: true),
                OwningEntityName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ConcourseActivity = table.Column<string>(type: "nvarchar(max)", nullable: true),
                AuthorizedPersonName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                LocalMaleSpeakersCount = table.Column<int>(type: "int", nullable: false),
                InternationalMaleSpeakersCount = table.Column<int>(type: "int", nullable: false),
                LocalFemaleSpeakersCount = table.Column<int>(type: "int", nullable: false),
                InternationalFemaleSpeakersCount = table.Column<int>(type: "int", nullable: false),
                ParticipatingCountriesCountForSpeakerOrSponsor = table.Column<int>(type: "int", nullable: false),
                HasRegisteredAuthoritySpeakers = table.Column<bool>(type: "bit", nullable: false),
                HasExternalSpeakers = table.Column<bool>(type: "bit", nullable: false),
                ExternalSpeakersDocId = table.Column<string>(type: "nvarchar(max)", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Seminar_New", x => x.Id);
                table.ForeignKey(
                    name: "FK_Seminar_New_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_Seminar_New_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_Seminar_New_CalssificationGroup_FKClassificationGroupId",
                    column: x => x.FKClassificationGroupId,
                    principalSchema: "EconomicClassification",
                    principalTable: "CalssificationGroup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_Seminar_New_CapabilitiesHeadquarter_FKLocationId",
                    column: x => x.FKLocationId,
                    principalSchema: "Accounts",
                    principalTable: "CapabilitiesHeadquarter",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_Seminar_New_Category_FKCategoryId",
                    column: x => x.FKCategoryId,
                    principalSchema: "EconomicClassification",
                    principalTable: "Category",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_Seminar_New_EconomicSections_FKEconomicSectionId",
                    column: x => x.FKEconomicSectionId,
                    principalSchema: "EconomicClassification",
                    principalTable: "EconomicSections",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_Seminar_New_EnumValue_FKLocationCategoryId",
                    column: x => x.FKLocationCategoryId,
                    principalSchema: "Setting",
                    principalTable: "EnumValue",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_Seminar_New_EventManager_FKEventManagerId",
                    column: x => x.FKEventManagerId,
                    principalSchema: "Services",
                    principalTable: "EventManager",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_Seminar_New_Lookup_FKRegionId",
                    column: x => x.FKRegionId,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_Seminar_New_Service_FKServiceId",
                    column: x => x.FKServiceId,
                    principalSchema: "Master",
                    principalTable: "Service",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_Seminar_New_SubLookup_FKCityId",
                    column: x => x.FKCityId,
                    principalSchema: "Lookup",
                    principalTable: "SubLookup",
                    principalColumn: "Id"
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "ConcourseCommercialExternalSpeaker",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKConcourseCommercialId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                ParentRequestNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                DocumentType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                DocumentNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Nationality = table.Column<string>(type: "nvarchar(max)", nullable: false),
                CountryOfResidence = table.Column<string>(type: "nvarchar(max)", nullable: false),
                CountryCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                MobileNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConcourseCommercialExternalSpeaker", x => x.Id);
                table.ForeignKey(
                    name: "FK_ConcourseCommercialExternalSpeaker_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConcourseCommercialExternalSpeaker_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConcourseCommercialExternalSpeaker_ConcourseCommercial_New_FKConcourseCommercialId",
                    column: x => x.FKConcourseCommercialId,
                    principalSchema: "Summit",
                    principalTable: "ConcourseCommercial_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "ConcourseCommercialHall",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKConcourseCommercialId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                FKHallId = table.Column<int>(type: "int", nullable: false),
                HallId = table.Column<int>(type: "int", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConcourseCommercialHall", x => x.Id);
                table.ForeignKey(
                    name: "FK_ConcourseCommercialHall_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConcourseCommercialHall_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConcourseCommercialHall_ConcourseCommercial_New_FKConcourseCommercialId",
                    column: x => x.FKConcourseCommercialId,
                    principalSchema: "Summit",
                    principalTable: "ConcourseCommercial_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_ConcourseCommercialHall_Hall_HallId",
                    column: x => x.HallId,
                    principalSchema: "Accounts",
                    principalTable: "Hall",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "ConcourseCommercialInternalSpeaker",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKConcourseCommercialId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                SpeakerName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                FKSpeakerId = table.Column<int>(type: "int", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConcourseCommercialInternalSpeaker", x => x.Id);
                table.ForeignKey(
                    name: "FK_ConcourseCommercialInternalSpeaker_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConcourseCommercialInternalSpeaker_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConcourseCommercialInternalSpeaker_ConcourseCommercial_New_FKConcourseCommercialId",
                    column: x => x.FKConcourseCommercialId,
                    principalSchema: "Summit",
                    principalTable: "ConcourseCommercial_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_ConcourseCommercialInternalSpeaker_Speaker_FKSpeakerId",
                    column: x => x.FKSpeakerId,
                    principalSchema: "Accounts",
                    principalTable: "Speaker",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "ConcourseCommercialInternationalPreviousEventLocation",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKConcourseCommercialId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                FkCountryId = table.Column<int>(type: "int", nullable: false),
                InternationalVersionNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                InternationalEventDateGregorian = table.Column<DateTime>(type: "datetime2", nullable: false),
                InternationalEventDateHijri = table.Column<string>(type: "nvarchar(max)", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConcourseCommercialInternationalPreviousEventLocation", x => x.Id);
                table.ForeignKey(
                    name: "FK_ConcourseCommercialInternationalPreviousEventLocation_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConcourseCommercialInternationalPreviousEventLocation_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConcourseCommercialInternationalPreviousEventLocation_ConcourseCommercial_New_FKConcourseCommercialId",
                    column: x => x.FKConcourseCommercialId,
                    principalSchema: "Summit",
                    principalTable: "ConcourseCommercial_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_ConcourseCommercialInternationalPreviousEventLocation_Lookup_FkCountryId",
                    column: x => x.FkCountryId,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "ConcourseCommercialLocalPreviousEventLocation",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKConcourseCommercialId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                FkCityId = table.Column<int>(type: "int", nullable: false),
                LocalVersionNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                LocalEventDateGregorian = table.Column<DateTime>(type: "datetime2", nullable: false),
                LocalEventDateHijri = table.Column<string>(type: "nvarchar(max)", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConcourseCommercialLocalPreviousEventLocation", x => x.Id);
                table.ForeignKey(
                    name: "FK_ConcourseCommercialLocalPreviousEventLocation_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConcourseCommercialLocalPreviousEventLocation_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConcourseCommercialLocalPreviousEventLocation_ConcourseCommercial_New_FKConcourseCommercialId",
                    column: x => x.FKConcourseCommercialId,
                    principalSchema: "Summit",
                    principalTable: "ConcourseCommercial_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_ConcourseCommercialLocalPreviousEventLocation_Lookup_FkCityId",
                    column: x => x.FkCityId,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "ConcourseCommercialMediaCoverageLevel",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKConcourseCommercialId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                FkMediaCoverageLevel = table.Column<int>(type: "int", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConcourseCommercialMediaCoverageLevel", x => x.Id);
                table.ForeignKey(
                    name: "FK_ConcourseCommercialMediaCoverageLevel_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConcourseCommercialMediaCoverageLevel_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConcourseCommercialMediaCoverageLevel_ConcourseCommercial_New_FKConcourseCommercialId",
                    column: x => x.FKConcourseCommercialId,
                    principalSchema: "Summit",
                    principalTable: "ConcourseCommercial_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_ConcourseCommercialMediaCoverageLevel_Lookup_FkMediaCoverageLevel",
                    column: x => x.FkMediaCoverageLevel,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "ConcourseCommercialSideEvent",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKConcourseCommercialId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                DocId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                DocName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Description = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConcourseCommercialSideEvent", x => x.Id);
                table.ForeignKey(
                    name: "FK_ConcourseCommercialSideEvent_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConcourseCommercialSideEvent_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConcourseCommercialSideEvent_ConcourseCommercial_New_FKConcourseCommercialId",
                    column: x => x.FKConcourseCommercialId,
                    principalSchema: "Summit",
                    principalTable: "ConcourseCommercial_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "ConcourseCommercialSponsors",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKConcourseCommercialId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                SponsorName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                SponsorshipCategory = table.Column<string>(type: "nvarchar(max)", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConcourseCommercialSponsors", x => x.Id);
                table.ForeignKey(
                    name: "FK_ConcourseCommercialSponsors_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConcourseCommercialSponsors_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConcourseCommercialSponsors_ConcourseCommercial_New_FKConcourseCommercialId",
                    column: x => x.FKConcourseCommercialId,
                    principalSchema: "Summit",
                    principalTable: "ConcourseCommercial_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "ConcourseCommercialTargetEntities",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKConcourseCommercialId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                FkTargetEntity = table.Column<int>(type: "int", nullable: false),
                FKConcourseId = table.Column<int>(type: "int", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConcourseCommercialTargetEntities", x => x.Id);
                table.ForeignKey(
                    name: "FK_ConcourseCommercialTargetEntities_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConcourseCommercialTargetEntities_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConcourseCommercialTargetEntities_ConcourseCommercial_New_FKConcourseCommercialId",
                    column: x => x.FKConcourseCommercialId,
                    principalSchema: "Summit",
                    principalTable: "ConcourseCommercial_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_ConcourseCommercialTargetEntities_Lookup_FkTargetEntity",
                    column: x => x.FkTargetEntity,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "ConcourseCommercialTargetGroup",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKConcourseCommercialId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                FkTargetGroup = table.Column<int>(type: "int", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConcourseCommercialTargetGroup", x => x.Id);
                table.ForeignKey(
                    name: "FK_ConcourseCommercialTargetGroup_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConcourseCommercialTargetGroup_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConcourseCommercialTargetGroup_ConcourseCommercial_New_FKConcourseCommercialId",
                    column: x => x.FKConcourseCommercialId,
                    principalSchema: "Summit",
                    principalTable: "ConcourseCommercial_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_ConcourseCommercialTargetGroup_Lookup_FkTargetGroup",
                    column: x => x.FkTargetGroup,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "ConcourseConsumptiveExternalSpeaker",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKConcourseConsumptiveId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                ParentRequestNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                DocumentType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                DocumentNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Nationality = table.Column<string>(type: "nvarchar(max)", nullable: false),
                CountryOfResidence = table.Column<string>(type: "nvarchar(max)", nullable: false),
                CountryCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                MobileNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConcourseConsumptiveExternalSpeaker", x => x.Id);
                table.ForeignKey(
                    name: "FK_ConcourseConsumptiveExternalSpeaker_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConcourseConsumptiveExternalSpeaker_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConcourseConsumptiveExternalSpeaker_ConcourseConsumptive_New_FKConcourseConsumptiveId",
                    column: x => x.FKConcourseConsumptiveId,
                    principalSchema: "Summit",
                    principalTable: "ConcourseConsumptive_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "ConcourseConsumptiveHall",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKConcourseConsumptiveId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                FKHallId = table.Column<int>(type: "int", nullable: false),
                HallId = table.Column<int>(type: "int", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConcourseConsumptiveHall", x => x.Id);
                table.ForeignKey(
                    name: "FK_ConcourseConsumptiveHall_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConcourseConsumptiveHall_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConcourseConsumptiveHall_ConcourseConsumptive_New_FKConcourseConsumptiveId",
                    column: x => x.FKConcourseConsumptiveId,
                    principalSchema: "Summit",
                    principalTable: "ConcourseConsumptive_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_ConcourseConsumptiveHall_Hall_HallId",
                    column: x => x.HallId,
                    principalSchema: "Accounts",
                    principalTable: "Hall",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "ConcourseConsumptiveInternalSpeaker",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKConcourseConsumptiveId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                SpeakerName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                FKSpeakerId = table.Column<int>(type: "int", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConcourseConsumptiveInternalSpeaker", x => x.Id);
                table.ForeignKey(
                    name: "FK_ConcourseConsumptiveInternalSpeaker_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConcourseConsumptiveInternalSpeaker_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConcourseConsumptiveInternalSpeaker_ConcourseConsumptive_New_FKConcourseConsumptiveId",
                    column: x => x.FKConcourseConsumptiveId,
                    principalSchema: "Summit",
                    principalTable: "ConcourseConsumptive_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_ConcourseConsumptiveInternalSpeaker_Speaker_FKSpeakerId",
                    column: x => x.FKSpeakerId,
                    principalSchema: "Accounts",
                    principalTable: "Speaker",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "ConcourseConsumptiveLocalPreviousEventLocation",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKConcourseConsumptiveId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                FkCityId = table.Column<int>(type: "int", nullable: false),
                LocalVersionNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                LocalEventDateGregorian = table.Column<DateTime>(type: "datetime2", nullable: false),
                LocalEventDateHijri = table.Column<string>(type: "nvarchar(max)", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConcourseConsumptiveLocalPreviousEventLocation", x => x.Id);
                table.ForeignKey(
                    name: "FK_ConcourseConsumptiveLocalPreviousEventLocation_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConcourseConsumptiveLocalPreviousEventLocation_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConcourseConsumptiveLocalPreviousEventLocation_ConcourseConsumptive_New_FKConcourseConsumptiveId",
                    column: x => x.FKConcourseConsumptiveId,
                    principalSchema: "Summit",
                    principalTable: "ConcourseConsumptive_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_ConcourseConsumptiveLocalPreviousEventLocation_Lookup_FkCityId",
                    column: x => x.FkCityId,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "ConcourseConsumptiveMediaCoverageLevel",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKConcourseConsumptiveId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                FkMediaCoverageLevel = table.Column<int>(type: "int", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConcourseConsumptiveMediaCoverageLevel", x => x.Id);
                table.ForeignKey(
                    name: "FK_ConcourseConsumptiveMediaCoverageLevel_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConcourseConsumptiveMediaCoverageLevel_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConcourseConsumptiveMediaCoverageLevel_ConcourseConsumptive_New_FKConcourseConsumptiveId",
                    column: x => x.FKConcourseConsumptiveId,
                    principalSchema: "Summit",
                    principalTable: "ConcourseConsumptive_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_ConcourseConsumptiveMediaCoverageLevel_Lookup_FkMediaCoverageLevel",
                    column: x => x.FkMediaCoverageLevel,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "ConcourseConsumptiveSideEvent",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKConcourseConsumptiveId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                DocId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                DocName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Description = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConcourseConsumptiveSideEvent", x => x.Id);
                table.ForeignKey(
                    name: "FK_ConcourseConsumptiveSideEvent_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConcourseConsumptiveSideEvent_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConcourseConsumptiveSideEvent_ConcourseConsumptive_New_FKConcourseConsumptiveId",
                    column: x => x.FKConcourseConsumptiveId,
                    principalSchema: "Summit",
                    principalTable: "ConcourseConsumptive_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "ConcourseConsumptiveSponsors",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKConcourseConsumptiveId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                SponsorName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                SponsorshipCategory = table.Column<string>(type: "nvarchar(max)", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConcourseConsumptiveSponsors", x => x.Id);
                table.ForeignKey(
                    name: "FK_ConcourseConsumptiveSponsors_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConcourseConsumptiveSponsors_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConcourseConsumptiveSponsors_ConcourseConsumptive_New_FKConcourseConsumptiveId",
                    column: x => x.FKConcourseConsumptiveId,
                    principalSchema: "Summit",
                    principalTable: "ConcourseConsumptive_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "ConcourseConsumptiveTargetEntities",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKConcourseConsumptiveId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                FkTargetEntity = table.Column<int>(type: "int", nullable: false),
                FKConcourseId = table.Column<int>(type: "int", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConcourseConsumptiveTargetEntities", x => x.Id);
                table.ForeignKey(
                    name: "FK_ConcourseConsumptiveTargetEntities_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConcourseConsumptiveTargetEntities_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConcourseConsumptiveTargetEntities_ConcourseConsumptive_New_FKConcourseConsumptiveId",
                    column: x => x.FKConcourseConsumptiveId,
                    principalSchema: "Summit",
                    principalTable: "ConcourseConsumptive_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_ConcourseConsumptiveTargetEntities_Lookup_FkTargetEntity",
                    column: x => x.FkTargetEntity,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "ConcourseConsumptiveTargetGroup",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKConcourseConsumptiveId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                FkTargetGroup = table.Column<int>(type: "int", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConcourseConsumptiveTargetGroup", x => x.Id);
                table.ForeignKey(
                    name: "FK_ConcourseConsumptiveTargetGroup_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConcourseConsumptiveTargetGroup_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConcourseConsumptiveTargetGroup_ConcourseConsumptive_New_FKConcourseConsumptiveId",
                    column: x => x.FKConcourseConsumptiveId,
                    principalSchema: "Summit",
                    principalTable: "ConcourseConsumptive_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_ConcourseConsumptiveTargetGroup_Lookup_FkTargetGroup",
                    column: x => x.FkTargetGroup,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "ConferenceExternalSpeaker",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKConferenceId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                ParentRequestNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                DocumentType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                DocumentNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Nationality = table.Column<string>(type: "nvarchar(max)", nullable: false),
                CountryOfResidence = table.Column<string>(type: "nvarchar(max)", nullable: false),
                CountryCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                MobileNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConferenceExternalSpeaker", x => x.Id);
                table.ForeignKey(
                    name: "FK_ConferenceExternalSpeaker_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConferenceExternalSpeaker_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConferenceExternalSpeaker_Conference_New_FKConferenceId",
                    column: x => x.FKConferenceId,
                    principalSchema: "Summit",
                    principalTable: "Conference_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "ConferenceHall",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKConferenceId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                FKHallId = table.Column<int>(type: "int", nullable: false),
                HallId = table.Column<int>(type: "int", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConferenceHall", x => x.Id);
                table.ForeignKey(
                    name: "FK_ConferenceHall_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConferenceHall_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConferenceHall_Conference_New_FKConferenceId",
                    column: x => x.FKConferenceId,
                    principalSchema: "Summit",
                    principalTable: "Conference_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_ConferenceHall_Hall_HallId",
                    column: x => x.HallId,
                    principalSchema: "Accounts",
                    principalTable: "Hall",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "ConferenceInternalSpeaker",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKConferenceId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                SpeakerName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                FKSpeakerId = table.Column<int>(type: "int", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConferenceInternalSpeaker", x => x.Id);
                table.ForeignKey(
                    name: "FK_ConferenceInternalSpeaker_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConferenceInternalSpeaker_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConferenceInternalSpeaker_Conference_New_FKConferenceId",
                    column: x => x.FKConferenceId,
                    principalSchema: "Summit",
                    principalTable: "Conference_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_ConferenceInternalSpeaker_Speaker_FKSpeakerId",
                    column: x => x.FKSpeakerId,
                    principalSchema: "Accounts",
                    principalTable: "Speaker",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "ConferenceInternationalPreviousEventLocation",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKConferenceId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                FkCountryId = table.Column<int>(type: "int", nullable: false),
                InternationalVersionNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                InternationalEventDateGregorian = table.Column<DateTime>(type: "datetime2", nullable: false),
                InternationalEventDateHijri = table.Column<string>(type: "nvarchar(max)", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConferenceInternationalPreviousEventLocation", x => x.Id);
                table.ForeignKey(
                    name: "FK_ConferenceInternationalPreviousEventLocation_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConferenceInternationalPreviousEventLocation_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConferenceInternationalPreviousEventLocation_Conference_New_FKConferenceId",
                    column: x => x.FKConferenceId,
                    principalSchema: "Summit",
                    principalTable: "Conference_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_ConferenceInternationalPreviousEventLocation_Lookup_FkCountryId",
                    column: x => x.FkCountryId,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "ConferenceLocalPreviousEventLocation",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKConferenceId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                FkCityId = table.Column<int>(type: "int", nullable: false),
                LocalVersionNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                LocalEventDateGregorian = table.Column<DateTime>(type: "datetime2", nullable: false),
                LocalEventDateHijri = table.Column<string>(type: "nvarchar(max)", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConferenceLocalPreviousEventLocation", x => x.Id);
                table.ForeignKey(
                    name: "FK_ConferenceLocalPreviousEventLocation_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConferenceLocalPreviousEventLocation_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConferenceLocalPreviousEventLocation_Conference_New_FKConferenceId",
                    column: x => x.FKConferenceId,
                    principalSchema: "Summit",
                    principalTable: "Conference_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_ConferenceLocalPreviousEventLocation_Lookup_FkCityId",
                    column: x => x.FkCityId,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "ConferenceMediaCoverageLevel",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKConferenceId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                FkMediaCoverageLevel = table.Column<int>(type: "int", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConferenceMediaCoverageLevel", x => x.Id);
                table.ForeignKey(
                    name: "FK_ConferenceMediaCoverageLevel_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConferenceMediaCoverageLevel_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConferenceMediaCoverageLevel_Conference_New_FKConferenceId",
                    column: x => x.FKConferenceId,
                    principalSchema: "Summit",
                    principalTable: "Conference_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_ConferenceMediaCoverageLevel_Lookup_FkMediaCoverageLevel",
                    column: x => x.FkMediaCoverageLevel,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "ConferenceSideEvent",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKConferenceId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                DocId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                DocName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Description = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConferenceSideEvent", x => x.Id);
                table.ForeignKey(
                    name: "FK_ConferenceSideEvent_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConferenceSideEvent_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConferenceSideEvent_Conference_New_FKConferenceId",
                    column: x => x.FKConferenceId,
                    principalSchema: "Summit",
                    principalTable: "Conference_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "ConferenceSponsors",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKConferenceId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                SponsorName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                SponsorshipCategory = table.Column<string>(type: "nvarchar(max)", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConferenceSponsors", x => x.Id);
                table.ForeignKey(
                    name: "FK_ConferenceSponsors_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConferenceSponsors_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConferenceSponsors_Conference_New_FKConferenceId",
                    column: x => x.FKConferenceId,
                    principalSchema: "Summit",
                    principalTable: "Conference_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "ConferenceTargetEntities",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKConferenceId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                FkTargetEntity = table.Column<int>(type: "int", nullable: false),
                FKConcourseId = table.Column<int>(type: "int", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConferenceTargetEntities", x => x.Id);
                table.ForeignKey(
                    name: "FK_ConferenceTargetEntities_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConferenceTargetEntities_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConferenceTargetEntities_Conference_New_FKConferenceId",
                    column: x => x.FKConferenceId,
                    principalSchema: "Summit",
                    principalTable: "Conference_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_ConferenceTargetEntities_Lookup_FkTargetEntity",
                    column: x => x.FkTargetEntity,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "ConferenceTargetGroups",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKConferenceId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                FkTargetGroup = table.Column<int>(type: "int", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConferenceTargetGroups", x => x.Id);
                table.ForeignKey(
                    name: "FK_ConferenceTargetGroups_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConferenceTargetGroups_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConferenceTargetGroups_Conference_New_FKConferenceId",
                    column: x => x.FKConferenceId,
                    principalSchema: "Summit",
                    principalTable: "Conference_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_ConferenceTargetGroups_Lookup_FkTargetGroup",
                    column: x => x.FkTargetGroup,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "ForumExternalSpeaker",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKForumId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                ParentRequestNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                DocumentType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                DocumentNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Nationality = table.Column<string>(type: "nvarchar(max)", nullable: false),
                CountryOfResidence = table.Column<string>(type: "nvarchar(max)", nullable: false),
                CountryCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                MobileNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ForumExternalSpeaker", x => x.Id);
                table.ForeignKey(
                    name: "FK_ForumExternalSpeaker_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ForumExternalSpeaker_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ForumExternalSpeaker_Forum_New_FKForumId",
                    column: x => x.FKForumId,
                    principalSchema: "Summit",
                    principalTable: "Forum_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "ForumHall",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKForumId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                FKHallId = table.Column<int>(type: "int", nullable: false),
                HallId = table.Column<int>(type: "int", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ForumHall", x => x.Id);
                table.ForeignKey(
                    name: "FK_ForumHall_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ForumHall_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ForumHall_Forum_New_FKForumId",
                    column: x => x.FKForumId,
                    principalSchema: "Summit",
                    principalTable: "Forum_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_ForumHall_Hall_HallId",
                    column: x => x.HallId,
                    principalSchema: "Accounts",
                    principalTable: "Hall",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "ForumInternalSpeaker",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKForumId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                SpeakerName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                FKSpeakerId = table.Column<int>(type: "int", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ForumInternalSpeaker", x => x.Id);
                table.ForeignKey(
                    name: "FK_ForumInternalSpeaker_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ForumInternalSpeaker_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ForumInternalSpeaker_Forum_New_FKForumId",
                    column: x => x.FKForumId,
                    principalSchema: "Summit",
                    principalTable: "Forum_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_ForumInternalSpeaker_Speaker_FKSpeakerId",
                    column: x => x.FKSpeakerId,
                    principalSchema: "Accounts",
                    principalTable: "Speaker",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "ForumInternationalPreviousEventLocation",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKForumId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                FkCountryId = table.Column<int>(type: "int", nullable: false),
                InternationalVersionNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                InternationalEventDateGregorian = table.Column<DateTime>(type: "datetime2", nullable: false),
                InternationalEventDateHijri = table.Column<string>(type: "nvarchar(max)", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ForumInternationalPreviousEventLocation", x => x.Id);
                table.ForeignKey(
                    name: "FK_ForumInternationalPreviousEventLocation_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ForumInternationalPreviousEventLocation_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ForumInternationalPreviousEventLocation_Forum_New_FKForumId",
                    column: x => x.FKForumId,
                    principalSchema: "Summit",
                    principalTable: "Forum_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_ForumInternationalPreviousEventLocation_Lookup_FkCountryId",
                    column: x => x.FkCountryId,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "ForumLocalPreviousEventLocation",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKForumId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                FkCityId = table.Column<int>(type: "int", nullable: false),
                LocalVersionNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                LocalEventDateGregorian = table.Column<DateTime>(type: "datetime2", nullable: false),
                LocalEventDateHijri = table.Column<string>(type: "nvarchar(max)", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ForumLocalPreviousEventLocation", x => x.Id);
                table.ForeignKey(
                    name: "FK_ForumLocalPreviousEventLocation_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ForumLocalPreviousEventLocation_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ForumLocalPreviousEventLocation_Forum_New_FKForumId",
                    column: x => x.FKForumId,
                    principalSchema: "Summit",
                    principalTable: "Forum_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_ForumLocalPreviousEventLocation_Lookup_FkCityId",
                    column: x => x.FkCityId,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "ForumMediaCoverageLevel",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKForumId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                FkMediaCoverageLevel = table.Column<int>(type: "int", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ForumMediaCoverageLevel", x => x.Id);
                table.ForeignKey(
                    name: "FK_ForumMediaCoverageLevel_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ForumMediaCoverageLevel_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ForumMediaCoverageLevel_Forum_New_FKForumId",
                    column: x => x.FKForumId,
                    principalSchema: "Summit",
                    principalTable: "Forum_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_ForumMediaCoverageLevel_Lookup_FkMediaCoverageLevel",
                    column: x => x.FkMediaCoverageLevel,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "ForumSideEvent",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKForumId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                DocId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                DocName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Description = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ForumSideEvent", x => x.Id);
                table.ForeignKey(
                    name: "FK_ForumSideEvent_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ForumSideEvent_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ForumSideEvent_Forum_New_FKForumId",
                    column: x => x.FKForumId,
                    principalSchema: "Summit",
                    principalTable: "Forum_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "ForumSponsors",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKForumId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                SponsorName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                SponsorshipCategory = table.Column<string>(type: "nvarchar(max)", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ForumSponsors", x => x.Id);
                table.ForeignKey(
                    name: "FK_ForumSponsors_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ForumSponsors_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ForumSponsors_Forum_New_FKForumId",
                    column: x => x.FKForumId,
                    principalSchema: "Summit",
                    principalTable: "Forum_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "ForumTargetEntities",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKForumId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                FkTargetEntity = table.Column<int>(type: "int", nullable: false),
                FKConcourseId = table.Column<int>(type: "int", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ForumTargetEntities", x => x.Id);
                table.ForeignKey(
                    name: "FK_ForumTargetEntities_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ForumTargetEntities_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ForumTargetEntities_Forum_New_FKForumId",
                    column: x => x.FKForumId,
                    principalSchema: "Summit",
                    principalTable: "Forum_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_ForumTargetEntities_Lookup_FkTargetEntity",
                    column: x => x.FkTargetEntity,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "ForumTargetGroups",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKForumId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                FkTargetGroup = table.Column<int>(type: "int", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ForumTargetGroups", x => x.Id);
                table.ForeignKey(
                    name: "FK_ForumTargetGroups_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ForumTargetGroups_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ForumTargetGroups_Forum_New_FKForumId",
                    column: x => x.FKForumId,
                    principalSchema: "Summit",
                    principalTable: "Forum_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_ForumTargetGroups_Lookup_FkTargetGroup",
                    column: x => x.FkTargetGroup,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "SeminarHall",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKSeminarId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                FKHallId = table.Column<int>(type: "int", nullable: false),
                HallId = table.Column<int>(type: "int", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SeminarHall", x => x.Id);
                table.ForeignKey(
                    name: "FK_SeminarHall_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_SeminarHall_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_SeminarHall_Hall_HallId",
                    column: x => x.HallId,
                    principalSchema: "Accounts",
                    principalTable: "Hall",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_SeminarHall_Seminar_New_FKSeminarId",
                    column: x => x.FKSeminarId,
                    principalSchema: "Summit",
                    principalTable: "Seminar_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "SeminarInternalSpeaker",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKSeminarId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                SpeakerName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                FKSpeakerId = table.Column<int>(type: "int", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SeminarInternalSpeaker", x => x.Id);
                table.ForeignKey(
                    name: "FK_SeminarInternalSpeaker_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_SeminarInternalSpeaker_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_SeminarInternalSpeaker_Seminar_New_FKSeminarId",
                    column: x => x.FKSeminarId,
                    principalSchema: "Summit",
                    principalTable: "Seminar_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_SeminarInternalSpeaker_Speaker_FKSpeakerId",
                    column: x => x.FKSpeakerId,
                    principalSchema: "Accounts",
                    principalTable: "Speaker",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "SeminarInternationalPreviousEventLocation",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKSeminarId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                FkCountryId = table.Column<int>(type: "int", nullable: false),
                InternationalVersionNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                InternationalEventDateGregorian = table.Column<DateTime>(type: "datetime2", nullable: false),
                InternationalEventDateHijri = table.Column<string>(type: "nvarchar(max)", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SeminarInternationalPreviousEventLocation", x => x.Id);
                table.ForeignKey(
                    name: "FK_SeminarInternationalPreviousEventLocation_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_SeminarInternationalPreviousEventLocation_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_SeminarInternationalPreviousEventLocation_Lookup_FkCountryId",
                    column: x => x.FkCountryId,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_SeminarInternationalPreviousEventLocation_Seminar_New_FKSeminarId",
                    column: x => x.FKSeminarId,
                    principalSchema: "Summit",
                    principalTable: "Seminar_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "SeminarLocalPreviousEventLocation",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FkCityId = table.Column<int>(type: "int", nullable: false),
                LocalVersionNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                LocalEventDateGregorian = table.Column<DateTime>(type: "datetime2", nullable: false),
                LocalEventDateHijri = table.Column<string>(type: "nvarchar(max)", nullable: false),
                FKSeminarId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SeminarLocalPreviousEventLocation", x => x.Id);
                table.ForeignKey(
                    name: "FK_SeminarLocalPreviousEventLocation_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_SeminarLocalPreviousEventLocation_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_SeminarLocalPreviousEventLocation_Lookup_FkCityId",
                    column: x => x.FkCityId,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_SeminarLocalPreviousEventLocation_Seminar_New_FKSeminarId",
                    column: x => x.FKSeminarId,
                    principalSchema: "Summit",
                    principalTable: "Seminar_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "SeminarMediaCoverageLevel",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKSeminarId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                FkMediaCoverageLevel = table.Column<int>(type: "int", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SeminarMediaCoverageLevel", x => x.Id);
                table.ForeignKey(
                    name: "FK_SeminarMediaCoverageLevel_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_SeminarMediaCoverageLevel_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_SeminarMediaCoverageLevel_Lookup_FkMediaCoverageLevel",
                    column: x => x.FkMediaCoverageLevel,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_SeminarMediaCoverageLevel_Seminar_New_FKSeminarId",
                    column: x => x.FKSeminarId,
                    principalSchema: "Summit",
                    principalTable: "Seminar_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "SeminarSideEvent",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKSeminarId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                DocId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                DocName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Description = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SeminarSideEvent", x => x.Id);
                table.ForeignKey(
                    name: "FK_SeminarSideEvent_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_SeminarSideEvent_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_SeminarSideEvent_Seminar_New_FKSeminarId",
                    column: x => x.FKSeminarId,
                    principalSchema: "Summit",
                    principalTable: "Seminar_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "SeminarSponsors",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKSeminarId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                SponsorName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                SponsorshipCategory = table.Column<string>(type: "nvarchar(max)", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SeminarSponsors", x => x.Id);
                table.ForeignKey(
                    name: "FK_SeminarSponsors_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_SeminarSponsors_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_SeminarSponsors_Seminar_New_FKSeminarId",
                    column: x => x.FKSeminarId,
                    principalSchema: "Summit",
                    principalTable: "Seminar_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "SeminarTargetEntities",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKSeminarId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                FkTargetEntity = table.Column<int>(type: "int", nullable: false),
                FKConcourseId = table.Column<int>(type: "int", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SeminarTargetEntities", x => x.Id);
                table.ForeignKey(
                    name: "FK_SeminarTargetEntities_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_SeminarTargetEntities_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_SeminarTargetEntities_Lookup_FkTargetEntity",
                    column: x => x.FkTargetEntity,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_SeminarTargetEntities_Seminar_New_FKSeminarId",
                    column: x => x.FKSeminarId,
                    principalSchema: "Summit",
                    principalTable: "Seminar_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "SeminarTargetGroups",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKSeminarId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                FkTargetGroup = table.Column<int>(type: "int", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SeminarTargetGroups", x => x.Id);
                table.ForeignKey(
                    name: "FK_SeminarTargetGroups_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_SeminarTargetGroups_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_SeminarTargetGroups_Lookup_FkTargetGroup",
                    column: x => x.FkTargetGroup,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_SeminarTargetGroups_Seminar_New_FKSeminarId",
                    column: x => x.FKSeminarId,
                    principalSchema: "Summit",
                    principalTable: "Seminar_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseCommercial_New_CreationUserId",
            schema: "Summit",
            table: "ConcourseCommercial_New",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseCommercial_New_FKCategoryId",
            schema: "Summit",
            table: "ConcourseCommercial_New",
            column: "FKCategoryId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseCommercial_New_FKCityId",
            schema: "Summit",
            table: "ConcourseCommercial_New",
            column: "FKCityId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseCommercial_New_FKClassificationGroupId",
            schema: "Summit",
            table: "ConcourseCommercial_New",
            column: "FKClassificationGroupId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseCommercial_New_FKEconomicSectionId",
            schema: "Summit",
            table: "ConcourseCommercial_New",
            column: "FKEconomicSectionId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseCommercial_New_FKEventManagerId",
            schema: "Summit",
            table: "ConcourseCommercial_New",
            column: "FKEventManagerId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseCommercial_New_FKLocationCategoryId",
            schema: "Summit",
            table: "ConcourseCommercial_New",
            column: "FKLocationCategoryId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseCommercial_New_FKLocationId",
            schema: "Summit",
            table: "ConcourseCommercial_New",
            column: "FKLocationId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseCommercial_New_FKRegionId",
            schema: "Summit",
            table: "ConcourseCommercial_New",
            column: "FKRegionId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseCommercial_New_FKServiceId",
            schema: "Summit",
            table: "ConcourseCommercial_New",
            column: "FKServiceId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseCommercial_New_LastUpdateUserId",
            schema: "Summit",
            table: "ConcourseCommercial_New",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseCommercial_New_RequestNumber",
            schema: "Summit",
            table: "ConcourseCommercial_New",
            column: "RequestNumber",
            unique: true
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseCommercialExternalSpeaker_CreationUserId",
            schema: "Summit",
            table: "ConcourseCommercialExternalSpeaker",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseCommercialExternalSpeaker_FKConcourseCommercialId",
            schema: "Summit",
            table: "ConcourseCommercialExternalSpeaker",
            column: "FKConcourseCommercialId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseCommercialExternalSpeaker_LastUpdateUserId",
            schema: "Summit",
            table: "ConcourseCommercialExternalSpeaker",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseCommercialHall_CreationUserId",
            schema: "Summit",
            table: "ConcourseCommercialHall",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseCommercialHall_FKConcourseCommercialId",
            schema: "Summit",
            table: "ConcourseCommercialHall",
            column: "FKConcourseCommercialId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseCommercialHall_HallId",
            schema: "Summit",
            table: "ConcourseCommercialHall",
            column: "HallId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseCommercialHall_LastUpdateUserId",
            schema: "Summit",
            table: "ConcourseCommercialHall",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseCommercialInternalSpeaker_CreationUserId",
            schema: "Summit",
            table: "ConcourseCommercialInternalSpeaker",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseCommercialInternalSpeaker_FKConcourseCommercialId",
            schema: "Summit",
            table: "ConcourseCommercialInternalSpeaker",
            column: "FKConcourseCommercialId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseCommercialInternalSpeaker_FKSpeakerId",
            schema: "Summit",
            table: "ConcourseCommercialInternalSpeaker",
            column: "FKSpeakerId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseCommercialInternalSpeaker_LastUpdateUserId",
            schema: "Summit",
            table: "ConcourseCommercialInternalSpeaker",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseCommercialInternationalPreviousEventLocation_CreationUserId",
            schema: "Summit",
            table: "ConcourseCommercialInternationalPreviousEventLocation",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseCommercialInternationalPreviousEventLocation_FKConcourseCommercialId",
            schema: "Summit",
            table: "ConcourseCommercialInternationalPreviousEventLocation",
            column: "FKConcourseCommercialId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseCommercialInternationalPreviousEventLocation_FkCountryId",
            schema: "Summit",
            table: "ConcourseCommercialInternationalPreviousEventLocation",
            column: "FkCountryId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseCommercialInternationalPreviousEventLocation_LastUpdateUserId",
            schema: "Summit",
            table: "ConcourseCommercialInternationalPreviousEventLocation",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseCommercialLocalPreviousEventLocation_CreationUserId",
            schema: "Summit",
            table: "ConcourseCommercialLocalPreviousEventLocation",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseCommercialLocalPreviousEventLocation_FkCityId",
            schema: "Summit",
            table: "ConcourseCommercialLocalPreviousEventLocation",
            column: "FkCityId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseCommercialLocalPreviousEventLocation_FKConcourseCommercialId",
            schema: "Summit",
            table: "ConcourseCommercialLocalPreviousEventLocation",
            column: "FKConcourseCommercialId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseCommercialLocalPreviousEventLocation_LastUpdateUserId",
            schema: "Summit",
            table: "ConcourseCommercialLocalPreviousEventLocation",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseCommercialMediaCoverageLevel_CreationUserId",
            schema: "Summit",
            table: "ConcourseCommercialMediaCoverageLevel",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseCommercialMediaCoverageLevel_FKConcourseCommercialId",
            schema: "Summit",
            table: "ConcourseCommercialMediaCoverageLevel",
            column: "FKConcourseCommercialId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseCommercialMediaCoverageLevel_FkMediaCoverageLevel",
            schema: "Summit",
            table: "ConcourseCommercialMediaCoverageLevel",
            column: "FkMediaCoverageLevel"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseCommercialMediaCoverageLevel_LastUpdateUserId",
            schema: "Summit",
            table: "ConcourseCommercialMediaCoverageLevel",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseCommercialSideEvent_CreationUserId",
            schema: "Summit",
            table: "ConcourseCommercialSideEvent",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseCommercialSideEvent_FKConcourseCommercialId",
            schema: "Summit",
            table: "ConcourseCommercialSideEvent",
            column: "FKConcourseCommercialId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseCommercialSideEvent_LastUpdateUserId",
            schema: "Summit",
            table: "ConcourseCommercialSideEvent",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseCommercialSponsors_CreationUserId",
            schema: "Summit",
            table: "ConcourseCommercialSponsors",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseCommercialSponsors_FKConcourseCommercialId",
            schema: "Summit",
            table: "ConcourseCommercialSponsors",
            column: "FKConcourseCommercialId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseCommercialSponsors_LastUpdateUserId",
            schema: "Summit",
            table: "ConcourseCommercialSponsors",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseCommercialTargetEntities_CreationUserId",
            schema: "Summit",
            table: "ConcourseCommercialTargetEntities",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseCommercialTargetEntities_FKConcourseCommercialId",
            schema: "Summit",
            table: "ConcourseCommercialTargetEntities",
            column: "FKConcourseCommercialId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseCommercialTargetEntities_FkTargetEntity",
            schema: "Summit",
            table: "ConcourseCommercialTargetEntities",
            column: "FkTargetEntity"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseCommercialTargetEntities_LastUpdateUserId",
            schema: "Summit",
            table: "ConcourseCommercialTargetEntities",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseCommercialTargetGroup_CreationUserId",
            schema: "Summit",
            table: "ConcourseCommercialTargetGroup",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseCommercialTargetGroup_FKConcourseCommercialId",
            schema: "Summit",
            table: "ConcourseCommercialTargetGroup",
            column: "FKConcourseCommercialId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseCommercialTargetGroup_FkTargetGroup",
            schema: "Summit",
            table: "ConcourseCommercialTargetGroup",
            column: "FkTargetGroup"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseCommercialTargetGroup_LastUpdateUserId",
            schema: "Summit",
            table: "ConcourseCommercialTargetGroup",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseConsumptive_New_CreationUserId",
            schema: "Summit",
            table: "ConcourseConsumptive_New",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseConsumptive_New_FKCategoryId",
            schema: "Summit",
            table: "ConcourseConsumptive_New",
            column: "FKCategoryId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseConsumptive_New_FKCityId",
            schema: "Summit",
            table: "ConcourseConsumptive_New",
            column: "FKCityId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseConsumptive_New_FKClassificationGroupId",
            schema: "Summit",
            table: "ConcourseConsumptive_New",
            column: "FKClassificationGroupId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseConsumptive_New_FKEconomicSectionId",
            schema: "Summit",
            table: "ConcourseConsumptive_New",
            column: "FKEconomicSectionId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseConsumptive_New_FKEventManagerId",
            schema: "Summit",
            table: "ConcourseConsumptive_New",
            column: "FKEventManagerId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseConsumptive_New_FKLocationCategoryId",
            schema: "Summit",
            table: "ConcourseConsumptive_New",
            column: "FKLocationCategoryId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseConsumptive_New_FKLocationId",
            schema: "Summit",
            table: "ConcourseConsumptive_New",
            column: "FKLocationId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseConsumptive_New_FKRegionId",
            schema: "Summit",
            table: "ConcourseConsumptive_New",
            column: "FKRegionId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseConsumptive_New_FKServiceId",
            schema: "Summit",
            table: "ConcourseConsumptive_New",
            column: "FKServiceId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseConsumptive_New_LastUpdateUserId",
            schema: "Summit",
            table: "ConcourseConsumptive_New",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseConsumptive_New_RequestNumber",
            schema: "Summit",
            table: "ConcourseConsumptive_New",
            column: "RequestNumber",
            unique: true
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseConsumptiveExternalSpeaker_CreationUserId",
            schema: "Summit",
            table: "ConcourseConsumptiveExternalSpeaker",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseConsumptiveExternalSpeaker_FKConcourseConsumptiveId",
            schema: "Summit",
            table: "ConcourseConsumptiveExternalSpeaker",
            column: "FKConcourseConsumptiveId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseConsumptiveExternalSpeaker_LastUpdateUserId",
            schema: "Summit",
            table: "ConcourseConsumptiveExternalSpeaker",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseConsumptiveHall_CreationUserId",
            schema: "Summit",
            table: "ConcourseConsumptiveHall",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseConsumptiveHall_FKConcourseConsumptiveId",
            schema: "Summit",
            table: "ConcourseConsumptiveHall",
            column: "FKConcourseConsumptiveId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseConsumptiveHall_HallId",
            schema: "Summit",
            table: "ConcourseConsumptiveHall",
            column: "HallId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseConsumptiveHall_LastUpdateUserId",
            schema: "Summit",
            table: "ConcourseConsumptiveHall",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseConsumptiveInternalSpeaker_CreationUserId",
            schema: "Summit",
            table: "ConcourseConsumptiveInternalSpeaker",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseConsumptiveInternalSpeaker_FKConcourseConsumptiveId",
            schema: "Summit",
            table: "ConcourseConsumptiveInternalSpeaker",
            column: "FKConcourseConsumptiveId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseConsumptiveInternalSpeaker_FKSpeakerId",
            schema: "Summit",
            table: "ConcourseConsumptiveInternalSpeaker",
            column: "FKSpeakerId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseConsumptiveInternalSpeaker_LastUpdateUserId",
            schema: "Summit",
            table: "ConcourseConsumptiveInternalSpeaker",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseConsumptiveLocalPreviousEventLocation_CreationUserId",
            schema: "Summit",
            table: "ConcourseConsumptiveLocalPreviousEventLocation",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseConsumptiveLocalPreviousEventLocation_FkCityId",
            schema: "Summit",
            table: "ConcourseConsumptiveLocalPreviousEventLocation",
            column: "FkCityId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseConsumptiveLocalPreviousEventLocation_FKConcourseConsumptiveId",
            schema: "Summit",
            table: "ConcourseConsumptiveLocalPreviousEventLocation",
            column: "FKConcourseConsumptiveId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseConsumptiveLocalPreviousEventLocation_LastUpdateUserId",
            schema: "Summit",
            table: "ConcourseConsumptiveLocalPreviousEventLocation",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseConsumptiveMediaCoverageLevel_CreationUserId",
            schema: "Summit",
            table: "ConcourseConsumptiveMediaCoverageLevel",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseConsumptiveMediaCoverageLevel_FKConcourseConsumptiveId",
            schema: "Summit",
            table: "ConcourseConsumptiveMediaCoverageLevel",
            column: "FKConcourseConsumptiveId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseConsumptiveMediaCoverageLevel_FkMediaCoverageLevel",
            schema: "Summit",
            table: "ConcourseConsumptiveMediaCoverageLevel",
            column: "FkMediaCoverageLevel"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseConsumptiveMediaCoverageLevel_LastUpdateUserId",
            schema: "Summit",
            table: "ConcourseConsumptiveMediaCoverageLevel",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseConsumptiveSideEvent_CreationUserId",
            schema: "Summit",
            table: "ConcourseConsumptiveSideEvent",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseConsumptiveSideEvent_FKConcourseConsumptiveId",
            schema: "Summit",
            table: "ConcourseConsumptiveSideEvent",
            column: "FKConcourseConsumptiveId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseConsumptiveSideEvent_LastUpdateUserId",
            schema: "Summit",
            table: "ConcourseConsumptiveSideEvent",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseConsumptiveSponsors_CreationUserId",
            schema: "Summit",
            table: "ConcourseConsumptiveSponsors",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseConsumptiveSponsors_FKConcourseConsumptiveId",
            schema: "Summit",
            table: "ConcourseConsumptiveSponsors",
            column: "FKConcourseConsumptiveId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseConsumptiveSponsors_LastUpdateUserId",
            schema: "Summit",
            table: "ConcourseConsumptiveSponsors",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseConsumptiveTargetEntities_CreationUserId",
            schema: "Summit",
            table: "ConcourseConsumptiveTargetEntities",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseConsumptiveTargetEntities_FKConcourseConsumptiveId",
            schema: "Summit",
            table: "ConcourseConsumptiveTargetEntities",
            column: "FKConcourseConsumptiveId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseConsumptiveTargetEntities_FkTargetEntity",
            schema: "Summit",
            table: "ConcourseConsumptiveTargetEntities",
            column: "FkTargetEntity"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseConsumptiveTargetEntities_LastUpdateUserId",
            schema: "Summit",
            table: "ConcourseConsumptiveTargetEntities",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseConsumptiveTargetGroup_CreationUserId",
            schema: "Summit",
            table: "ConcourseConsumptiveTargetGroup",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseConsumptiveTargetGroup_FKConcourseConsumptiveId",
            schema: "Summit",
            table: "ConcourseConsumptiveTargetGroup",
            column: "FKConcourseConsumptiveId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseConsumptiveTargetGroup_FkTargetGroup",
            schema: "Summit",
            table: "ConcourseConsumptiveTargetGroup",
            column: "FkTargetGroup"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseConsumptiveTargetGroup_LastUpdateUserId",
            schema: "Summit",
            table: "ConcourseConsumptiveTargetGroup",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Conference_New_CreationUserId",
            schema: "Summit",
            table: "Conference_New",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Conference_New_FKCategoryId",
            schema: "Summit",
            table: "Conference_New",
            column: "FKCategoryId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Conference_New_FKCityId",
            schema: "Summit",
            table: "Conference_New",
            column: "FKCityId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Conference_New_FKClassificationGroupId",
            schema: "Summit",
            table: "Conference_New",
            column: "FKClassificationGroupId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Conference_New_FKEconomicSectionId",
            schema: "Summit",
            table: "Conference_New",
            column: "FKEconomicSectionId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Conference_New_FKEventManagerId",
            schema: "Summit",
            table: "Conference_New",
            column: "FKEventManagerId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Conference_New_FKLocationCategoryId",
            schema: "Summit",
            table: "Conference_New",
            column: "FKLocationCategoryId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Conference_New_FKLocationId",
            schema: "Summit",
            table: "Conference_New",
            column: "FKLocationId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Conference_New_FKRegionId",
            schema: "Summit",
            table: "Conference_New",
            column: "FKRegionId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Conference_New_FKServiceId",
            schema: "Summit",
            table: "Conference_New",
            column: "FKServiceId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Conference_New_LastUpdateUserId",
            schema: "Summit",
            table: "Conference_New",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Conference_New_RequestNumber",
            schema: "Summit",
            table: "Conference_New",
            column: "RequestNumber",
            unique: true
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConferenceExternalSpeaker_CreationUserId",
            schema: "Summit",
            table: "ConferenceExternalSpeaker",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConferenceExternalSpeaker_FKConferenceId",
            schema: "Summit",
            table: "ConferenceExternalSpeaker",
            column: "FKConferenceId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConferenceExternalSpeaker_LastUpdateUserId",
            schema: "Summit",
            table: "ConferenceExternalSpeaker",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConferenceHall_CreationUserId",
            schema: "Summit",
            table: "ConferenceHall",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConferenceHall_FKConferenceId",
            schema: "Summit",
            table: "ConferenceHall",
            column: "FKConferenceId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConferenceHall_HallId",
            schema: "Summit",
            table: "ConferenceHall",
            column: "HallId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConferenceHall_LastUpdateUserId",
            schema: "Summit",
            table: "ConferenceHall",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConferenceInternalSpeaker_CreationUserId",
            schema: "Summit",
            table: "ConferenceInternalSpeaker",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConferenceInternalSpeaker_FKConferenceId",
            schema: "Summit",
            table: "ConferenceInternalSpeaker",
            column: "FKConferenceId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConferenceInternalSpeaker_FKSpeakerId",
            schema: "Summit",
            table: "ConferenceInternalSpeaker",
            column: "FKSpeakerId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConferenceInternalSpeaker_LastUpdateUserId",
            schema: "Summit",
            table: "ConferenceInternalSpeaker",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConferenceInternationalPreviousEventLocation_CreationUserId",
            schema: "Summit",
            table: "ConferenceInternationalPreviousEventLocation",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConferenceInternationalPreviousEventLocation_FKConferenceId",
            schema: "Summit",
            table: "ConferenceInternationalPreviousEventLocation",
            column: "FKConferenceId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConferenceInternationalPreviousEventLocation_FkCountryId",
            schema: "Summit",
            table: "ConferenceInternationalPreviousEventLocation",
            column: "FkCountryId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConferenceInternationalPreviousEventLocation_LastUpdateUserId",
            schema: "Summit",
            table: "ConferenceInternationalPreviousEventLocation",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConferenceLocalPreviousEventLocation_CreationUserId",
            schema: "Summit",
            table: "ConferenceLocalPreviousEventLocation",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConferenceLocalPreviousEventLocation_FkCityId",
            schema: "Summit",
            table: "ConferenceLocalPreviousEventLocation",
            column: "FkCityId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConferenceLocalPreviousEventLocation_FKConferenceId",
            schema: "Summit",
            table: "ConferenceLocalPreviousEventLocation",
            column: "FKConferenceId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConferenceLocalPreviousEventLocation_LastUpdateUserId",
            schema: "Summit",
            table: "ConferenceLocalPreviousEventLocation",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConferenceMediaCoverageLevel_CreationUserId",
            schema: "Summit",
            table: "ConferenceMediaCoverageLevel",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConferenceMediaCoverageLevel_FKConferenceId",
            schema: "Summit",
            table: "ConferenceMediaCoverageLevel",
            column: "FKConferenceId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConferenceMediaCoverageLevel_FkMediaCoverageLevel",
            schema: "Summit",
            table: "ConferenceMediaCoverageLevel",
            column: "FkMediaCoverageLevel"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConferenceMediaCoverageLevel_LastUpdateUserId",
            schema: "Summit",
            table: "ConferenceMediaCoverageLevel",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConferenceSideEvent_CreationUserId",
            schema: "Summit",
            table: "ConferenceSideEvent",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConferenceSideEvent_FKConferenceId",
            schema: "Summit",
            table: "ConferenceSideEvent",
            column: "FKConferenceId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConferenceSideEvent_LastUpdateUserId",
            schema: "Summit",
            table: "ConferenceSideEvent",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConferenceSponsors_CreationUserId",
            schema: "Summit",
            table: "ConferenceSponsors",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConferenceSponsors_FKConferenceId",
            schema: "Summit",
            table: "ConferenceSponsors",
            column: "FKConferenceId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConferenceSponsors_LastUpdateUserId",
            schema: "Summit",
            table: "ConferenceSponsors",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConferenceTargetEntities_CreationUserId",
            schema: "Summit",
            table: "ConferenceTargetEntities",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConferenceTargetEntities_FKConferenceId",
            schema: "Summit",
            table: "ConferenceTargetEntities",
            column: "FKConferenceId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConferenceTargetEntities_FkTargetEntity",
            schema: "Summit",
            table: "ConferenceTargetEntities",
            column: "FkTargetEntity"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConferenceTargetEntities_LastUpdateUserId",
            schema: "Summit",
            table: "ConferenceTargetEntities",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConferenceTargetGroups_CreationUserId",
            schema: "Summit",
            table: "ConferenceTargetGroups",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConferenceTargetGroups_FKConferenceId",
            schema: "Summit",
            table: "ConferenceTargetGroups",
            column: "FKConferenceId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConferenceTargetGroups_FkTargetGroup",
            schema: "Summit",
            table: "ConferenceTargetGroups",
            column: "FkTargetGroup"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConferenceTargetGroups_LastUpdateUserId",
            schema: "Summit",
            table: "ConferenceTargetGroups",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Forum_New_CreationUserId",
            schema: "Summit",
            table: "Forum_New",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Forum_New_FKCategoryId",
            schema: "Summit",
            table: "Forum_New",
            column: "FKCategoryId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Forum_New_FKCityId",
            schema: "Summit",
            table: "Forum_New",
            column: "FKCityId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Forum_New_FKClassificationGroupId",
            schema: "Summit",
            table: "Forum_New",
            column: "FKClassificationGroupId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Forum_New_FKEconomicSectionId",
            schema: "Summit",
            table: "Forum_New",
            column: "FKEconomicSectionId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Forum_New_FKEventManagerId",
            schema: "Summit",
            table: "Forum_New",
            column: "FKEventManagerId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Forum_New_FKLocationCategoryId",
            schema: "Summit",
            table: "Forum_New",
            column: "FKLocationCategoryId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Forum_New_FKLocationId",
            schema: "Summit",
            table: "Forum_New",
            column: "FKLocationId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Forum_New_FKRegionId",
            schema: "Summit",
            table: "Forum_New",
            column: "FKRegionId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Forum_New_FKServiceId",
            schema: "Summit",
            table: "Forum_New",
            column: "FKServiceId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Forum_New_LastUpdateUserId",
            schema: "Summit",
            table: "Forum_New",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Forum_New_RequestNumber",
            schema: "Summit",
            table: "Forum_New",
            column: "RequestNumber",
            unique: true
        );

        migrationBuilder.CreateIndex(
            name: "IX_ForumExternalSpeaker_CreationUserId",
            schema: "Summit",
            table: "ForumExternalSpeaker",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ForumExternalSpeaker_FKForumId",
            schema: "Summit",
            table: "ForumExternalSpeaker",
            column: "FKForumId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ForumExternalSpeaker_LastUpdateUserId",
            schema: "Summit",
            table: "ForumExternalSpeaker",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ForumHall_CreationUserId",
            schema: "Summit",
            table: "ForumHall",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ForumHall_FKForumId",
            schema: "Summit",
            table: "ForumHall",
            column: "FKForumId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ForumHall_HallId",
            schema: "Summit",
            table: "ForumHall",
            column: "HallId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ForumHall_LastUpdateUserId",
            schema: "Summit",
            table: "ForumHall",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ForumInternalSpeaker_CreationUserId",
            schema: "Summit",
            table: "ForumInternalSpeaker",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ForumInternalSpeaker_FKForumId",
            schema: "Summit",
            table: "ForumInternalSpeaker",
            column: "FKForumId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ForumInternalSpeaker_FKSpeakerId",
            schema: "Summit",
            table: "ForumInternalSpeaker",
            column: "FKSpeakerId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ForumInternalSpeaker_LastUpdateUserId",
            schema: "Summit",
            table: "ForumInternalSpeaker",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ForumInternationalPreviousEventLocation_CreationUserId",
            schema: "Summit",
            table: "ForumInternationalPreviousEventLocation",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ForumInternationalPreviousEventLocation_FkCountryId",
            schema: "Summit",
            table: "ForumInternationalPreviousEventLocation",
            column: "FkCountryId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ForumInternationalPreviousEventLocation_FKForumId",
            schema: "Summit",
            table: "ForumInternationalPreviousEventLocation",
            column: "FKForumId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ForumInternationalPreviousEventLocation_LastUpdateUserId",
            schema: "Summit",
            table: "ForumInternationalPreviousEventLocation",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ForumLocalPreviousEventLocation_CreationUserId",
            schema: "Summit",
            table: "ForumLocalPreviousEventLocation",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ForumLocalPreviousEventLocation_FkCityId",
            schema: "Summit",
            table: "ForumLocalPreviousEventLocation",
            column: "FkCityId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ForumLocalPreviousEventLocation_FKForumId",
            schema: "Summit",
            table: "ForumLocalPreviousEventLocation",
            column: "FKForumId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ForumLocalPreviousEventLocation_LastUpdateUserId",
            schema: "Summit",
            table: "ForumLocalPreviousEventLocation",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ForumMediaCoverageLevel_CreationUserId",
            schema: "Summit",
            table: "ForumMediaCoverageLevel",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ForumMediaCoverageLevel_FKForumId",
            schema: "Summit",
            table: "ForumMediaCoverageLevel",
            column: "FKForumId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ForumMediaCoverageLevel_FkMediaCoverageLevel",
            schema: "Summit",
            table: "ForumMediaCoverageLevel",
            column: "FkMediaCoverageLevel"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ForumMediaCoverageLevel_LastUpdateUserId",
            schema: "Summit",
            table: "ForumMediaCoverageLevel",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ForumSideEvent_CreationUserId",
            schema: "Summit",
            table: "ForumSideEvent",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ForumSideEvent_FKForumId",
            schema: "Summit",
            table: "ForumSideEvent",
            column: "FKForumId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ForumSideEvent_LastUpdateUserId",
            schema: "Summit",
            table: "ForumSideEvent",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ForumSponsors_CreationUserId",
            schema: "Summit",
            table: "ForumSponsors",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ForumSponsors_FKForumId",
            schema: "Summit",
            table: "ForumSponsors",
            column: "FKForumId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ForumSponsors_LastUpdateUserId",
            schema: "Summit",
            table: "ForumSponsors",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ForumTargetEntities_CreationUserId",
            schema: "Summit",
            table: "ForumTargetEntities",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ForumTargetEntities_FKForumId",
            schema: "Summit",
            table: "ForumTargetEntities",
            column: "FKForumId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ForumTargetEntities_FkTargetEntity",
            schema: "Summit",
            table: "ForumTargetEntities",
            column: "FkTargetEntity"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ForumTargetEntities_LastUpdateUserId",
            schema: "Summit",
            table: "ForumTargetEntities",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ForumTargetGroups_CreationUserId",
            schema: "Summit",
            table: "ForumTargetGroups",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ForumTargetGroups_FKForumId",
            schema: "Summit",
            table: "ForumTargetGroups",
            column: "FKForumId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ForumTargetGroups_FkTargetGroup",
            schema: "Summit",
            table: "ForumTargetGroups",
            column: "FkTargetGroup"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ForumTargetGroups_LastUpdateUserId",
            schema: "Summit",
            table: "ForumTargetGroups",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Seminar_New_CreationUserId",
            schema: "Summit",
            table: "Seminar_New",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Seminar_New_FKCategoryId",
            schema: "Summit",
            table: "Seminar_New",
            column: "FKCategoryId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Seminar_New_FKCityId",
            schema: "Summit",
            table: "Seminar_New",
            column: "FKCityId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Seminar_New_FKClassificationGroupId",
            schema: "Summit",
            table: "Seminar_New",
            column: "FKClassificationGroupId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Seminar_New_FKEconomicSectionId",
            schema: "Summit",
            table: "Seminar_New",
            column: "FKEconomicSectionId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Seminar_New_FKEventManagerId",
            schema: "Summit",
            table: "Seminar_New",
            column: "FKEventManagerId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Seminar_New_FKLocationCategoryId",
            schema: "Summit",
            table: "Seminar_New",
            column: "FKLocationCategoryId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Seminar_New_FKLocationId",
            schema: "Summit",
            table: "Seminar_New",
            column: "FKLocationId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Seminar_New_FKRegionId",
            schema: "Summit",
            table: "Seminar_New",
            column: "FKRegionId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Seminar_New_FKServiceId",
            schema: "Summit",
            table: "Seminar_New",
            column: "FKServiceId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Seminar_New_LastUpdateUserId",
            schema: "Summit",
            table: "Seminar_New",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Seminar_New_RequestNumber",
            schema: "Summit",
            table: "Seminar_New",
            column: "RequestNumber",
            unique: true
        );

        migrationBuilder.CreateIndex(
            name: "IX_SeminarHall_CreationUserId",
            schema: "Summit",
            table: "SeminarHall",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_SeminarHall_FKSeminarId",
            schema: "Summit",
            table: "SeminarHall",
            column: "FKSeminarId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_SeminarHall_HallId",
            schema: "Summit",
            table: "SeminarHall",
            column: "HallId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_SeminarHall_LastUpdateUserId",
            schema: "Summit",
            table: "SeminarHall",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_SeminarInternalSpeaker_CreationUserId",
            schema: "Summit",
            table: "SeminarInternalSpeaker",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_SeminarInternalSpeaker_FKSeminarId",
            schema: "Summit",
            table: "SeminarInternalSpeaker",
            column: "FKSeminarId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_SeminarInternalSpeaker_FKSpeakerId",
            schema: "Summit",
            table: "SeminarInternalSpeaker",
            column: "FKSpeakerId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_SeminarInternalSpeaker_LastUpdateUserId",
            schema: "Summit",
            table: "SeminarInternalSpeaker",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_SeminarInternationalPreviousEventLocation_CreationUserId",
            schema: "Summit",
            table: "SeminarInternationalPreviousEventLocation",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_SeminarInternationalPreviousEventLocation_FkCountryId",
            schema: "Summit",
            table: "SeminarInternationalPreviousEventLocation",
            column: "FkCountryId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_SeminarInternationalPreviousEventLocation_FKSeminarId",
            schema: "Summit",
            table: "SeminarInternationalPreviousEventLocation",
            column: "FKSeminarId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_SeminarInternationalPreviousEventLocation_LastUpdateUserId",
            schema: "Summit",
            table: "SeminarInternationalPreviousEventLocation",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_SeminarLocalPreviousEventLocation_CreationUserId",
            schema: "Summit",
            table: "SeminarLocalPreviousEventLocation",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_SeminarLocalPreviousEventLocation_FkCityId",
            schema: "Summit",
            table: "SeminarLocalPreviousEventLocation",
            column: "FkCityId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_SeminarLocalPreviousEventLocation_FKSeminarId",
            schema: "Summit",
            table: "SeminarLocalPreviousEventLocation",
            column: "FKSeminarId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_SeminarLocalPreviousEventLocation_LastUpdateUserId",
            schema: "Summit",
            table: "SeminarLocalPreviousEventLocation",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_SeminarMediaCoverageLevel_CreationUserId",
            schema: "Summit",
            table: "SeminarMediaCoverageLevel",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_SeminarMediaCoverageLevel_FkMediaCoverageLevel",
            schema: "Summit",
            table: "SeminarMediaCoverageLevel",
            column: "FkMediaCoverageLevel"
        );

        migrationBuilder.CreateIndex(
            name: "IX_SeminarMediaCoverageLevel_FKSeminarId",
            schema: "Summit",
            table: "SeminarMediaCoverageLevel",
            column: "FKSeminarId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_SeminarMediaCoverageLevel_LastUpdateUserId",
            schema: "Summit",
            table: "SeminarMediaCoverageLevel",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_SeminarSideEvent_CreationUserId",
            schema: "Summit",
            table: "SeminarSideEvent",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_SeminarSideEvent_FKSeminarId",
            schema: "Summit",
            table: "SeminarSideEvent",
            column: "FKSeminarId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_SeminarSideEvent_LastUpdateUserId",
            schema: "Summit",
            table: "SeminarSideEvent",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_SeminarSponsors_CreationUserId",
            schema: "Summit",
            table: "SeminarSponsors",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_SeminarSponsors_FKSeminarId",
            schema: "Summit",
            table: "SeminarSponsors",
            column: "FKSeminarId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_SeminarSponsors_LastUpdateUserId",
            schema: "Summit",
            table: "SeminarSponsors",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_SeminarTargetEntities_CreationUserId",
            schema: "Summit",
            table: "SeminarTargetEntities",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_SeminarTargetEntities_FKSeminarId",
            schema: "Summit",
            table: "SeminarTargetEntities",
            column: "FKSeminarId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_SeminarTargetEntities_FkTargetEntity",
            schema: "Summit",
            table: "SeminarTargetEntities",
            column: "FkTargetEntity"
        );

        migrationBuilder.CreateIndex(
            name: "IX_SeminarTargetEntities_LastUpdateUserId",
            schema: "Summit",
            table: "SeminarTargetEntities",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_SeminarTargetGroups_CreationUserId",
            schema: "Summit",
            table: "SeminarTargetGroups",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_SeminarTargetGroups_FKSeminarId",
            schema: "Summit",
            table: "SeminarTargetGroups",
            column: "FKSeminarId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_SeminarTargetGroups_FkTargetGroup",
            schema: "Summit",
            table: "SeminarTargetGroups",
            column: "FkTargetGroup"
        );

        migrationBuilder.CreateIndex(
            name: "IX_SeminarTargetGroups_LastUpdateUserId",
            schema: "Summit",
            table: "SeminarTargetGroups",
            column: "LastUpdateUserId"
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "ConcourseCommercialExternalSpeaker", schema: "Summit");

        migrationBuilder.DropTable(name: "ConcourseCommercialHall", schema: "Summit");

        migrationBuilder.DropTable(name: "ConcourseCommercialInternalSpeaker", schema: "Summit");

        migrationBuilder.DropTable(name: "ConcourseCommercialInternationalPreviousEventLocation", schema: "Summit");

        migrationBuilder.DropTable(name: "ConcourseCommercialLocalPreviousEventLocation", schema: "Summit");

        migrationBuilder.DropTable(name: "ConcourseCommercialMediaCoverageLevel", schema: "Summit");

        migrationBuilder.DropTable(name: "ConcourseCommercialSideEvent", schema: "Summit");

        migrationBuilder.DropTable(name: "ConcourseCommercialSponsors", schema: "Summit");

        migrationBuilder.DropTable(name: "ConcourseCommercialTargetEntities", schema: "Summit");

        migrationBuilder.DropTable(name: "ConcourseCommercialTargetGroup", schema: "Summit");

        migrationBuilder.DropTable(name: "ConcourseConsumptiveExternalSpeaker", schema: "Summit");

        migrationBuilder.DropTable(name: "ConcourseConsumptiveHall", schema: "Summit");

        migrationBuilder.DropTable(name: "ConcourseConsumptiveInternalSpeaker", schema: "Summit");

        migrationBuilder.DropTable(name: "ConcourseConsumptiveLocalPreviousEventLocation", schema: "Summit");

        migrationBuilder.DropTable(name: "ConcourseConsumptiveMediaCoverageLevel", schema: "Summit");

        migrationBuilder.DropTable(name: "ConcourseConsumptiveSideEvent", schema: "Summit");

        migrationBuilder.DropTable(name: "ConcourseConsumptiveSponsors", schema: "Summit");

        migrationBuilder.DropTable(name: "ConcourseConsumptiveTargetEntities", schema: "Summit");

        migrationBuilder.DropTable(name: "ConcourseConsumptiveTargetGroup", schema: "Summit");

        migrationBuilder.DropTable(name: "ConferenceExternalSpeaker", schema: "Summit");

        migrationBuilder.DropTable(name: "ConferenceHall", schema: "Summit");

        migrationBuilder.DropTable(name: "ConferenceInternalSpeaker", schema: "Summit");

        migrationBuilder.DropTable(name: "ConferenceInternationalPreviousEventLocation", schema: "Summit");

        migrationBuilder.DropTable(name: "ConferenceLocalPreviousEventLocation", schema: "Summit");

        migrationBuilder.DropTable(name: "ConferenceMediaCoverageLevel", schema: "Summit");

        migrationBuilder.DropTable(name: "ConferenceSideEvent", schema: "Summit");

        migrationBuilder.DropTable(name: "ConferenceSponsors", schema: "Summit");

        migrationBuilder.DropTable(name: "ConferenceTargetEntities", schema: "Summit");

        migrationBuilder.DropTable(name: "ConferenceTargetGroups", schema: "Summit");

        migrationBuilder.DropTable(name: "ForumExternalSpeaker", schema: "Summit");

        migrationBuilder.DropTable(name: "ForumHall", schema: "Summit");

        migrationBuilder.DropTable(name: "ForumInternalSpeaker", schema: "Summit");

        migrationBuilder.DropTable(name: "ForumInternationalPreviousEventLocation", schema: "Summit");

        migrationBuilder.DropTable(name: "ForumLocalPreviousEventLocation", schema: "Summit");

        migrationBuilder.DropTable(name: "ForumMediaCoverageLevel", schema: "Summit");

        migrationBuilder.DropTable(name: "ForumSideEvent", schema: "Summit");

        migrationBuilder.DropTable(name: "ForumSponsors", schema: "Summit");

        migrationBuilder.DropTable(name: "ForumTargetEntities", schema: "Summit");

        migrationBuilder.DropTable(name: "ForumTargetGroups", schema: "Summit");

        migrationBuilder.DropTable(name: "SeminarHall", schema: "Summit");

        migrationBuilder.DropTable(name: "SeminarInternalSpeaker", schema: "Summit");

        migrationBuilder.DropTable(name: "SeminarInternationalPreviousEventLocation", schema: "Summit");

        migrationBuilder.DropTable(name: "SeminarLocalPreviousEventLocation", schema: "Summit");

        migrationBuilder.DropTable(name: "SeminarMediaCoverageLevel", schema: "Summit");

        migrationBuilder.DropTable(name: "SeminarSideEvent", schema: "Summit");

        migrationBuilder.DropTable(name: "SeminarSponsors", schema: "Summit");

        migrationBuilder.DropTable(name: "SeminarTargetEntities", schema: "Summit");

        migrationBuilder.DropTable(name: "SeminarTargetGroups", schema: "Summit");

        migrationBuilder.DropTable(name: "ConcourseCommercial_New", schema: "Summit");

        migrationBuilder.DropTable(name: "ConcourseConsumptive_New", schema: "Summit");

        migrationBuilder.DropTable(name: "Conference_New", schema: "Summit");

        migrationBuilder.DropTable(name: "Forum_New", schema: "Summit");

        migrationBuilder.DropTable(name: "Seminar_New", schema: "Summit");
    }
}
