using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables;

/// <inheritdoc />
public partial class changeConcourseToAccompanying : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "ConcourseCommercialExternalSpeaker", schema: "Summit");

        migrationBuilder.DropTable(name: "ConcourseCommercialHall", schema: "Summit");

        migrationBuilder.DropTable(name: "ConcourseCommercialInternalSpeaker", schema: "Summit");

        migrationBuilder.DropTable(name: "ConcourseCommercialInternationalPreviousEventLocation", schema: "Summit");

        migrationBuilder.DropTable(name: "ConcourseCommercialLocalPreviousEventLocation", schema: "Summit");

        migrationBuilder.DropTable(name: "ConcourseCommercialMediaCoverageLevel", schema: "Summit");

        migrationBuilder.DropTable(name: "ConcourseCommercialModificationHall", schema: "Summit");

        migrationBuilder.DropTable(name: "ConcourseCommercialParticipatingCountries", schema: "Summit");

        migrationBuilder.DropTable(name: "ConcourseCommercialSideEvent", schema: "Summit");

        migrationBuilder.DropTable(name: "ConcourseCommercialSponsors", schema: "Summit");

        migrationBuilder.DropTable(name: "ConcourseCommercialTargetEntities", schema: "Summit");

        migrationBuilder.DropTable(name: "ConcourseCommercialTargetGroup", schema: "Summit");

        migrationBuilder.DropTable(name: "ConcourseConsumptiveExternalSpeaker", schema: "Summit");

        migrationBuilder.DropTable(name: "ConcourseConsumptiveHall", schema: "Summit");

        migrationBuilder.DropTable(name: "ConcourseConsumptiveInternalSpeaker", schema: "Summit");

        migrationBuilder.DropTable(name: "ConcourseConsumptiveLocalPreviousEventLocation", schema: "Summit");

        migrationBuilder.DropTable(name: "ConcourseConsumptiveMediaCoverageLevel", schema: "Summit");

        migrationBuilder.DropTable(name: "ConcourseConsumptiveModificationHall", schema: "Summit");

        migrationBuilder.DropTable(name: "ConcourseConsumptiveParticipatingCountries", schema: "Summit");

        migrationBuilder.DropTable(name: "ConcourseConsumptiveSideEvent", schema: "Summit");

        migrationBuilder.DropTable(name: "ConcourseConsumptiveSponsors", schema: "Summit");

        migrationBuilder.DropTable(name: "ConcourseConsumptiveTargetEntities", schema: "Summit");

        migrationBuilder.DropTable(name: "ConcourseConsumptiveTargetGroup", schema: "Summit");

        migrationBuilder.DropTable(name: "ConcourseCommercialModification", schema: "Summit");

        migrationBuilder.DropTable(name: "ConcourseConsumptiveModification", schema: "Summit");

        migrationBuilder.DropTable(name: "ConcourseCommercial_New", schema: "Summit");

        migrationBuilder.DropTable(name: "ConcourseConsumptive_New", schema: "Summit");

        migrationBuilder.RenameColumn(
            name: "FKConcourseId",
            schema: "Summit",
            table: "SeminarTargetEntities",
            newName: "FKAccompanyingId"
        );

        migrationBuilder.RenameColumn(
            name: "ConcourseActivity",
            schema: "Summit",
            table: "Seminar_New",
            newName: "AccompanyingActivity"
        );

        migrationBuilder.RenameColumn(
            name: "FKConcourseId",
            schema: "Summit",
            table: "ForumTargetEntities",
            newName: "FKAccompanyingId"
        );

        migrationBuilder.RenameColumn(
            name: "ConcourseActivity",
            schema: "Summit",
            table: "Forum_New",
            newName: "AccompanyingActivity"
        );

        migrationBuilder.RenameColumn(
            name: "FKConcourseId",
            schema: "Summit",
            table: "ConferenceTargetEntities",
            newName: "FKAccompanyingId"
        );

        migrationBuilder.RenameColumn(
            name: "ConcourseActivity",
            schema: "Summit",
            table: "Conference_New",
            newName: "AccompanyingActivity"
        );

        migrationBuilder.CreateTable(
            name: "AccompanyingCommercial_New",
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
                TopicDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                IsRepeated = table.Column<bool>(type: "bit", nullable: true),
                OwningEntityName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                AccompanyingActivity = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                table.PrimaryKey("PK_AccompanyingCommercial_New", x => x.Id);
                table.ForeignKey(
                    name: "FK_AccompanyingCommercial_New_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_AccompanyingCommercial_New_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_AccompanyingCommercial_New_CalssificationGroup_FKClassificationGroupId",
                    column: x => x.FKClassificationGroupId,
                    principalSchema: "EconomicClassification",
                    principalTable: "CalssificationGroup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_AccompanyingCommercial_New_CapabilitiesHeadquarter_FKLocationId",
                    column: x => x.FKLocationId,
                    principalSchema: "Accounts",
                    principalTable: "CapabilitiesHeadquarter",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_AccompanyingCommercial_New_Category_FKCategoryId",
                    column: x => x.FKCategoryId,
                    principalSchema: "EconomicClassification",
                    principalTable: "Category",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_AccompanyingCommercial_New_EconomicSections_FKEconomicSectionId",
                    column: x => x.FKEconomicSectionId,
                    principalSchema: "EconomicClassification",
                    principalTable: "EconomicSections",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_AccompanyingCommercial_New_EnumValue_FKLocationCategoryId",
                    column: x => x.FKLocationCategoryId,
                    principalSchema: "Setting",
                    principalTable: "EnumValue",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_AccompanyingCommercial_New_EventManager_FKEventManagerId",
                    column: x => x.FKEventManagerId,
                    principalSchema: "Services",
                    principalTable: "EventManager",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_AccompanyingCommercial_New_Lookup_FKRegionId",
                    column: x => x.FKRegionId,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_AccompanyingCommercial_New_Service_FKServiceId",
                    column: x => x.FKServiceId,
                    principalSchema: "Master",
                    principalTable: "Service",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_AccompanyingCommercial_New_SubLookup_FKCityId",
                    column: x => x.FKCityId,
                    principalSchema: "Lookup",
                    principalTable: "SubLookup",
                    principalColumn: "Id"
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "AccompanyingConsumptive_New",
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
                TopicDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                IsRepeated = table.Column<bool>(type: "bit", nullable: true),
                OwningEntityName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                AccompanyingActivity = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                table.PrimaryKey("PK_AccompanyingConsumptive_New", x => x.Id);
                table.ForeignKey(
                    name: "FK_AccompanyingConsumptive_New_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_AccompanyingConsumptive_New_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_AccompanyingConsumptive_New_CalssificationGroup_FKClassificationGroupId",
                    column: x => x.FKClassificationGroupId,
                    principalSchema: "EconomicClassification",
                    principalTable: "CalssificationGroup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_AccompanyingConsumptive_New_CapabilitiesHeadquarter_FKLocationId",
                    column: x => x.FKLocationId,
                    principalSchema: "Accounts",
                    principalTable: "CapabilitiesHeadquarter",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_AccompanyingConsumptive_New_Category_FKCategoryId",
                    column: x => x.FKCategoryId,
                    principalSchema: "EconomicClassification",
                    principalTable: "Category",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_AccompanyingConsumptive_New_EconomicSections_FKEconomicSectionId",
                    column: x => x.FKEconomicSectionId,
                    principalSchema: "EconomicClassification",
                    principalTable: "EconomicSections",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_AccompanyingConsumptive_New_EnumValue_FKLocationCategoryId",
                    column: x => x.FKLocationCategoryId,
                    principalSchema: "Setting",
                    principalTable: "EnumValue",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_AccompanyingConsumptive_New_EventManager_FKEventManagerId",
                    column: x => x.FKEventManagerId,
                    principalSchema: "Services",
                    principalTable: "EventManager",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_AccompanyingConsumptive_New_Lookup_FKRegionId",
                    column: x => x.FKRegionId,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_AccompanyingConsumptive_New_Service_FKServiceId",
                    column: x => x.FKServiceId,
                    principalSchema: "Master",
                    principalTable: "Service",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_AccompanyingConsumptive_New_SubLookup_FKCityId",
                    column: x => x.FKCityId,
                    principalSchema: "Lookup",
                    principalTable: "SubLookup",
                    principalColumn: "Id"
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "AccompanyingCommercialExternalSpeaker",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKAccompanyingCommercialId = table.Column<int>(type: "int", nullable: false),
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
                table.PrimaryKey("PK_AccompanyingCommercialExternalSpeaker", x => x.Id);
                table.ForeignKey(
                    name: "FK_AccompanyingCommercialExternalSpeaker_AccompanyingCommercial_New_FKAccompanyingCommercialId",
                    column: x => x.FKAccompanyingCommercialId,
                    principalSchema: "Summit",
                    principalTable: "AccompanyingCommercial_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_AccompanyingCommercialExternalSpeaker_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_AccompanyingCommercialExternalSpeaker_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "AccompanyingCommercialHall",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKAccompanyingCommercialId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                FKHallId = table.Column<int>(type: "int", nullable: false),
                HallId = table.Column<int>(type: "int", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AccompanyingCommercialHall", x => x.Id);
                table.ForeignKey(
                    name: "FK_AccompanyingCommercialHall_AccompanyingCommercial_New_FKAccompanyingCommercialId",
                    column: x => x.FKAccompanyingCommercialId,
                    principalSchema: "Summit",
                    principalTable: "AccompanyingCommercial_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_AccompanyingCommercialHall_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_AccompanyingCommercialHall_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_AccompanyingCommercialHall_Hall_HallId",
                    column: x => x.HallId,
                    principalSchema: "Accounts",
                    principalTable: "Hall",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "AccompanyingCommercialInternalSpeaker",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKAccompanyingCommercialId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                SpeakerName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                FKSpeakerId = table.Column<int>(type: "int", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AccompanyingCommercialInternalSpeaker", x => x.Id);
                table.ForeignKey(
                    name: "FK_AccompanyingCommercialInternalSpeaker_AccompanyingCommercial_New_FKAccompanyingCommercialId",
                    column: x => x.FKAccompanyingCommercialId,
                    principalSchema: "Summit",
                    principalTable: "AccompanyingCommercial_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_AccompanyingCommercialInternalSpeaker_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_AccompanyingCommercialInternalSpeaker_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_AccompanyingCommercialInternalSpeaker_Speaker_FKSpeakerId",
                    column: x => x.FKSpeakerId,
                    principalSchema: "Accounts",
                    principalTable: "Speaker",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "AccompanyingCommercialInternationalPreviousEventLocation",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKAccompanyingCommercialId = table.Column<int>(type: "int", nullable: false),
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
                table.PrimaryKey("PK_AccompanyingCommercialInternationalPreviousEventLocation", x => x.Id);
                table.ForeignKey(
                    name: "FK_AccompanyingCommercialInternationalPreviousEventLocation_AccompanyingCommercial_New_FKAccompanyingCommercialId",
                    column: x => x.FKAccompanyingCommercialId,
                    principalSchema: "Summit",
                    principalTable: "AccompanyingCommercial_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_AccompanyingCommercialInternationalPreviousEventLocation_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_AccompanyingCommercialInternationalPreviousEventLocation_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_AccompanyingCommercialInternationalPreviousEventLocation_Lookup_FkCountryId",
                    column: x => x.FkCountryId,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "AccompanyingCommercialLocalPreviousEventLocation",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKAccompanyingCommercialId = table.Column<int>(type: "int", nullable: false),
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
                table.PrimaryKey("PK_AccompanyingCommercialLocalPreviousEventLocation", x => x.Id);
                table.ForeignKey(
                    name: "FK_AccompanyingCommercialLocalPreviousEventLocation_AccompanyingCommercial_New_FKAccompanyingCommercialId",
                    column: x => x.FKAccompanyingCommercialId,
                    principalSchema: "Summit",
                    principalTable: "AccompanyingCommercial_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_AccompanyingCommercialLocalPreviousEventLocation_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_AccompanyingCommercialLocalPreviousEventLocation_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_AccompanyingCommercialLocalPreviousEventLocation_Lookup_FkCityId",
                    column: x => x.FkCityId,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "AccompanyingCommercialMediaCoverageLevel",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKAccompanyingCommercialId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                FkMediaCoverageLevel = table.Column<int>(type: "int", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AccompanyingCommercialMediaCoverageLevel", x => x.Id);
                table.ForeignKey(
                    name: "FK_AccompanyingCommercialMediaCoverageLevel_AccompanyingCommercial_New_FKAccompanyingCommercialId",
                    column: x => x.FKAccompanyingCommercialId,
                    principalSchema: "Summit",
                    principalTable: "AccompanyingCommercial_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_AccompanyingCommercialMediaCoverageLevel_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_AccompanyingCommercialMediaCoverageLevel_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_AccompanyingCommercialMediaCoverageLevel_Lookup_FkMediaCoverageLevel",
                    column: x => x.FkMediaCoverageLevel,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "AccompanyingCommercialModification",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKAccompanyingCommercialId = table.Column<int>(type: "int", nullable: false),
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
                EventLayoutDocId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                MunicipalLicenseDocId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                WorkplanDocId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                BokkEventLocationDocId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ProductOwnershipDocId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                GeneralEventPlanDocId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                IsDateChanged = table.Column<bool>(type: "bit", nullable: false),
                IsPlaceChanged = table.Column<bool>(type: "bit", nullable: false),
                IsLocationCategoryPermenant = table.Column<bool>(type: "bit", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AccompanyingCommercialModification", x => x.Id);
                table.ForeignKey(
                    name: "FK_AccompanyingCommercialModification_AccompanyingCommercial_New_FKAccompanyingCommercialId",
                    column: x => x.FKAccompanyingCommercialId,
                    principalSchema: "Summit",
                    principalTable: "AccompanyingCommercial_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_AccompanyingCommercialModification_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_AccompanyingCommercialModification_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_AccompanyingCommercialModification_CapabilitiesHeadquarter_FKLocationId",
                    column: x => x.FKLocationId,
                    principalSchema: "Accounts",
                    principalTable: "CapabilitiesHeadquarter",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_AccompanyingCommercialModification_EnumValue_FKLocationCategoryId",
                    column: x => x.FKLocationCategoryId,
                    principalSchema: "Setting",
                    principalTable: "EnumValue",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_AccompanyingCommercialModification_Lookup_FKRegionId",
                    column: x => x.FKRegionId,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_AccompanyingCommercialModification_Service_FKServiceId",
                    column: x => x.FKServiceId,
                    principalSchema: "Master",
                    principalTable: "Service",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_AccompanyingCommercialModification_SubLookup_FKCityId",
                    column: x => x.FKCityId,
                    principalSchema: "Lookup",
                    principalTable: "SubLookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "AccompanyingCommercialParticipatingCountries",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKAccompanyingCommercialId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                FKCountryId = table.Column<int>(type: "int", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AccompanyingCommercialParticipatingCountries", x => x.Id);
                table.ForeignKey(
                    name: "FK_AccompanyingCommercialParticipatingCountries_AccompanyingCommercial_New_FKAccompanyingCommercialId",
                    column: x => x.FKAccompanyingCommercialId,
                    principalSchema: "Summit",
                    principalTable: "AccompanyingCommercial_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_AccompanyingCommercialParticipatingCountries_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_AccompanyingCommercialParticipatingCountries_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_AccompanyingCommercialParticipatingCountries_Lookup_FKCountryId",
                    column: x => x.FKCountryId,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "AccompanyingCommercialSideEvent",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKAccompanyingCommercialId = table.Column<int>(type: "int", nullable: false),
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
                table.PrimaryKey("PK_AccompanyingCommercialSideEvent", x => x.Id);
                table.ForeignKey(
                    name: "FK_AccompanyingCommercialSideEvent_AccompanyingCommercial_New_FKAccompanyingCommercialId",
                    column: x => x.FKAccompanyingCommercialId,
                    principalSchema: "Summit",
                    principalTable: "AccompanyingCommercial_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_AccompanyingCommercialSideEvent_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_AccompanyingCommercialSideEvent_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "AccompanyingCommercialSponsors",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKAccompanyingCommercialId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                SponsorName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                SponsorshipCategory = table.Column<string>(type: "nvarchar(max)", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AccompanyingCommercialSponsors", x => x.Id);
                table.ForeignKey(
                    name: "FK_AccompanyingCommercialSponsors_AccompanyingCommercial_New_FKAccompanyingCommercialId",
                    column: x => x.FKAccompanyingCommercialId,
                    principalSchema: "Summit",
                    principalTable: "AccompanyingCommercial_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_AccompanyingCommercialSponsors_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_AccompanyingCommercialSponsors_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "AccompanyingCommercialTargetEntities",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKAccompanyingCommercialId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                FkTargetEntity = table.Column<int>(type: "int", nullable: false),
                FKAccompanyingId = table.Column<int>(type: "int", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AccompanyingCommercialTargetEntities", x => x.Id);
                table.ForeignKey(
                    name: "FK_AccompanyingCommercialTargetEntities_AccompanyingCommercial_New_FKAccompanyingCommercialId",
                    column: x => x.FKAccompanyingCommercialId,
                    principalSchema: "Summit",
                    principalTable: "AccompanyingCommercial_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_AccompanyingCommercialTargetEntities_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_AccompanyingCommercialTargetEntities_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_AccompanyingCommercialTargetEntities_Lookup_FkTargetEntity",
                    column: x => x.FkTargetEntity,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "AccompanyingCommercialTargetGroup",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKAccompanyingCommercialId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                FkTargetGroup = table.Column<int>(type: "int", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AccompanyingCommercialTargetGroup", x => x.Id);
                table.ForeignKey(
                    name: "FK_AccompanyingCommercialTargetGroup_AccompanyingCommercial_New_FKAccompanyingCommercialId",
                    column: x => x.FKAccompanyingCommercialId,
                    principalSchema: "Summit",
                    principalTable: "AccompanyingCommercial_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_AccompanyingCommercialTargetGroup_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_AccompanyingCommercialTargetGroup_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_AccompanyingCommercialTargetGroup_Lookup_FkTargetGroup",
                    column: x => x.FkTargetGroup,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "AccompanyingConsumptiveExternalSpeaker",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKAccompanyingConsumptiveId = table.Column<int>(type: "int", nullable: false),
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
                table.PrimaryKey("PK_AccompanyingConsumptiveExternalSpeaker", x => x.Id);
                table.ForeignKey(
                    name: "FK_AccompanyingConsumptiveExternalSpeaker_AccompanyingConsumptive_New_FKAccompanyingConsumptiveId",
                    column: x => x.FKAccompanyingConsumptiveId,
                    principalSchema: "Summit",
                    principalTable: "AccompanyingConsumptive_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_AccompanyingConsumptiveExternalSpeaker_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_AccompanyingConsumptiveExternalSpeaker_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "AccompanyingConsumptiveHall",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKAccompanyingConsumptiveId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                FKHallId = table.Column<int>(type: "int", nullable: false),
                HallId = table.Column<int>(type: "int", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AccompanyingConsumptiveHall", x => x.Id);
                table.ForeignKey(
                    name: "FK_AccompanyingConsumptiveHall_AccompanyingConsumptive_New_FKAccompanyingConsumptiveId",
                    column: x => x.FKAccompanyingConsumptiveId,
                    principalSchema: "Summit",
                    principalTable: "AccompanyingConsumptive_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_AccompanyingConsumptiveHall_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_AccompanyingConsumptiveHall_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_AccompanyingConsumptiveHall_Hall_HallId",
                    column: x => x.HallId,
                    principalSchema: "Accounts",
                    principalTable: "Hall",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "AccompanyingConsumptiveInternalSpeaker",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKAccompanyingConsumptiveId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                SpeakerName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                FKSpeakerId = table.Column<int>(type: "int", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AccompanyingConsumptiveInternalSpeaker", x => x.Id);
                table.ForeignKey(
                    name: "FK_AccompanyingConsumptiveInternalSpeaker_AccompanyingConsumptive_New_FKAccompanyingConsumptiveId",
                    column: x => x.FKAccompanyingConsumptiveId,
                    principalSchema: "Summit",
                    principalTable: "AccompanyingConsumptive_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_AccompanyingConsumptiveInternalSpeaker_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_AccompanyingConsumptiveInternalSpeaker_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_AccompanyingConsumptiveInternalSpeaker_Speaker_FKSpeakerId",
                    column: x => x.FKSpeakerId,
                    principalSchema: "Accounts",
                    principalTable: "Speaker",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "AccompanyingConsumptiveLocalPreviousEventLocation",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKAccompanyingConsumptiveId = table.Column<int>(type: "int", nullable: false),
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
                table.PrimaryKey("PK_AccompanyingConsumptiveLocalPreviousEventLocation", x => x.Id);
                table.ForeignKey(
                    name: "FK_AccompanyingConsumptiveLocalPreviousEventLocation_AccompanyingConsumptive_New_FKAccompanyingConsumptiveId",
                    column: x => x.FKAccompanyingConsumptiveId,
                    principalSchema: "Summit",
                    principalTable: "AccompanyingConsumptive_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_AccompanyingConsumptiveLocalPreviousEventLocation_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_AccompanyingConsumptiveLocalPreviousEventLocation_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_AccompanyingConsumptiveLocalPreviousEventLocation_Lookup_FkCityId",
                    column: x => x.FkCityId,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "AccompanyingConsumptiveMediaCoverageLevel",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKAccompanyingConsumptiveId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                FkMediaCoverageLevel = table.Column<int>(type: "int", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AccompanyingConsumptiveMediaCoverageLevel", x => x.Id);
                table.ForeignKey(
                    name: "FK_AccompanyingConsumptiveMediaCoverageLevel_AccompanyingConsumptive_New_FKAccompanyingConsumptiveId",
                    column: x => x.FKAccompanyingConsumptiveId,
                    principalSchema: "Summit",
                    principalTable: "AccompanyingConsumptive_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_AccompanyingConsumptiveMediaCoverageLevel_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_AccompanyingConsumptiveMediaCoverageLevel_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_AccompanyingConsumptiveMediaCoverageLevel_Lookup_FkMediaCoverageLevel",
                    column: x => x.FkMediaCoverageLevel,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "AccompanyingConsumptiveModification",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                IssueDateGregorian = table.Column<DateTime>(type: "datetime2", nullable: true),
                DueDateGregorian = table.Column<DateTime>(type: "datetime2", nullable: true),
                IssueDateHijri = table.Column<string>(type: "nvarchar(max)", nullable: true),
                DueDateHijri = table.Column<string>(type: "nvarchar(max)", nullable: true),
                FKAccompanyingConsumptiveId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                RequestNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                NameEn = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                NameAr = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                FKLocationCategoryId = table.Column<int>(type: "int", nullable: true),
                FKRegionId = table.Column<int>(type: "int", nullable: true),
                FKCityId = table.Column<int>(type: "int", nullable: true),
                FKLocationId = table.Column<int>(type: "int", nullable: true),
                NumberRegions = table.Column<int>(type: "int", nullable: false),
                FKServiceId = table.Column<int>(type: "int", nullable: false),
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
                EventLayoutDocId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                MunicipalLicenseDocId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                WorkplanDocId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                BokkEventLocationDocId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ProductOwnershipDocId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                GeneralEventPlanDocId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                IsDateChanged = table.Column<bool>(type: "bit", nullable: false),
                IsPlaceChanged = table.Column<bool>(type: "bit", nullable: false),
                IsLocationCategoryPermenant = table.Column<bool>(type: "bit", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AccompanyingConsumptiveModification", x => x.Id);
                table.ForeignKey(
                    name: "FK_AccompanyingConsumptiveModification_AccompanyingConsumptive_New_FKAccompanyingConsumptiveId",
                    column: x => x.FKAccompanyingConsumptiveId,
                    principalSchema: "Summit",
                    principalTable: "AccompanyingConsumptive_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_AccompanyingConsumptiveModification_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_AccompanyingConsumptiveModification_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_AccompanyingConsumptiveModification_CapabilitiesHeadquarter_FKLocationId",
                    column: x => x.FKLocationId,
                    principalSchema: "Accounts",
                    principalTable: "CapabilitiesHeadquarter",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_AccompanyingConsumptiveModification_EnumValue_FKLocationCategoryId",
                    column: x => x.FKLocationCategoryId,
                    principalSchema: "Setting",
                    principalTable: "EnumValue",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_AccompanyingConsumptiveModification_Lookup_FKRegionId",
                    column: x => x.FKRegionId,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_AccompanyingConsumptiveModification_Service_FKServiceId",
                    column: x => x.FKServiceId,
                    principalSchema: "Master",
                    principalTable: "Service",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_AccompanyingConsumptiveModification_SubLookup_FKCityId",
                    column: x => x.FKCityId,
                    principalSchema: "Lookup",
                    principalTable: "SubLookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "AccompanyingConsumptiveParticipatingCountries",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKAccompanyingConsumptiveId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                FKCountryId = table.Column<int>(type: "int", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AccompanyingConsumptiveParticipatingCountries", x => x.Id);
                table.ForeignKey(
                    name: "FK_AccompanyingConsumptiveParticipatingCountries_AccompanyingConsumptive_New_FKAccompanyingConsumptiveId",
                    column: x => x.FKAccompanyingConsumptiveId,
                    principalSchema: "Summit",
                    principalTable: "AccompanyingConsumptive_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_AccompanyingConsumptiveParticipatingCountries_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_AccompanyingConsumptiveParticipatingCountries_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_AccompanyingConsumptiveParticipatingCountries_Lookup_FKCountryId",
                    column: x => x.FKCountryId,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "AccompanyingConsumptiveSideEvent",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKAccompanyingConsumptiveId = table.Column<int>(type: "int", nullable: false),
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
                table.PrimaryKey("PK_AccompanyingConsumptiveSideEvent", x => x.Id);
                table.ForeignKey(
                    name: "FK_AccompanyingConsumptiveSideEvent_AccompanyingConsumptive_New_FKAccompanyingConsumptiveId",
                    column: x => x.FKAccompanyingConsumptiveId,
                    principalSchema: "Summit",
                    principalTable: "AccompanyingConsumptive_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_AccompanyingConsumptiveSideEvent_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_AccompanyingConsumptiveSideEvent_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "AccompanyingConsumptiveSponsors",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKAccompanyingConsumptiveId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                SponsorName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                SponsorshipCategory = table.Column<string>(type: "nvarchar(max)", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AccompanyingConsumptiveSponsors", x => x.Id);
                table.ForeignKey(
                    name: "FK_AccompanyingConsumptiveSponsors_AccompanyingConsumptive_New_FKAccompanyingConsumptiveId",
                    column: x => x.FKAccompanyingConsumptiveId,
                    principalSchema: "Summit",
                    principalTable: "AccompanyingConsumptive_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_AccompanyingConsumptiveSponsors_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_AccompanyingConsumptiveSponsors_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "AccompanyingConsumptiveTargetEntities",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKAccompanyingConsumptiveId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                FkTargetEntity = table.Column<int>(type: "int", nullable: false),
                FKAccompanyingId = table.Column<int>(type: "int", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AccompanyingConsumptiveTargetEntities", x => x.Id);
                table.ForeignKey(
                    name: "FK_AccompanyingConsumptiveTargetEntities_AccompanyingConsumptive_New_FKAccompanyingConsumptiveId",
                    column: x => x.FKAccompanyingConsumptiveId,
                    principalSchema: "Summit",
                    principalTable: "AccompanyingConsumptive_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_AccompanyingConsumptiveTargetEntities_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_AccompanyingConsumptiveTargetEntities_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_AccompanyingConsumptiveTargetEntities_Lookup_FkTargetEntity",
                    column: x => x.FkTargetEntity,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "AccompanyingConsumptiveTargetGroup",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKAccompanyingConsumptiveId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                FkTargetGroup = table.Column<int>(type: "int", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AccompanyingConsumptiveTargetGroup", x => x.Id);
                table.ForeignKey(
                    name: "FK_AccompanyingConsumptiveTargetGroup_AccompanyingConsumptive_New_FKAccompanyingConsumptiveId",
                    column: x => x.FKAccompanyingConsumptiveId,
                    principalSchema: "Summit",
                    principalTable: "AccompanyingConsumptive_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_AccompanyingConsumptiveTargetGroup_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_AccompanyingConsumptiveTargetGroup_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_AccompanyingConsumptiveTargetGroup_Lookup_FkTargetGroup",
                    column: x => x.FkTargetGroup,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "AccompanyingCommercialModificationHall",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                AccompanyingCommercialModificationId = table.Column<int>(type: "int", nullable: false),
                FKHallId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AccompanyingCommercialModificationHall", x => x.Id);
                table.ForeignKey(
                    name: "FK_AccompanyingCommercialModificationHall_AccompanyingCommercialModification_AccompanyingCommercialModificationId",
                    column: x => x.AccompanyingCommercialModificationId,
                    principalSchema: "Summit",
                    principalTable: "AccompanyingCommercialModification",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_AccompanyingCommercialModificationHall_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_AccompanyingCommercialModificationHall_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_AccompanyingCommercialModificationHall_Hall_FKHallId",
                    column: x => x.FKHallId,
                    principalSchema: "Accounts",
                    principalTable: "Hall",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "AccompanyingConsumptiveModificationHall",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                AccompanyingConsumptiveModificationId = table.Column<int>(type: "int", nullable: false),
                FKHallId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AccompanyingConsumptiveModificationHall", x => x.Id);
                table.ForeignKey(
                    name: "FK_AccompanyingConsumptiveModificationHall_AccompanyingConsumptiveModification_AccompanyingConsumptiveModificationId",
                    column: x => x.AccompanyingConsumptiveModificationId,
                    principalSchema: "Summit",
                    principalTable: "AccompanyingConsumptiveModification",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_AccompanyingConsumptiveModificationHall_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_AccompanyingConsumptiveModificationHall_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_AccompanyingConsumptiveModificationHall_Hall_FKHallId",
                    column: x => x.FKHallId,
                    principalSchema: "Accounts",
                    principalTable: "Hall",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.UpdateData(
            schema: "Master",
            table: "Service",
            keyColumn: "Id",
            keyValue: 15,
            columns: new[] { "Name", "NameAr" },
            values: new object[] { "Forum Commercial", "ملتقى تجاري" }
        );

        migrationBuilder.InsertData(
            schema: "Master",
            table: "Service",
            columns: new[]
            {
                "Id",
                "CreationDate",
                "CreationUserId",
                "Description",
                "DescriptionAr",
                "Icon",
                "IsActive",
                "LastUpdateDate",
                "LastUpdateUserId",
                "Name",
                "NameAr",
                "ParentServiceId",
            },
            values: new object[]
            {
                19,
                new DateTime(2025, 10, 12, 17, 16, 0, 0, DateTimeKind.Unspecified),
                1,
                "Licensing for conferences to present and discuss topics at scale.",
                "ترخيص المؤتمرات لعرض ومناقشة الموضوعات على نطاق واسع.",
                "ODc0M2FjZDYtMmE4Ny00OWIwLTg3ZjctMjE3YjA3MGViZmQ1LnBuZw==",
                true,
                new DateTime(2025, 10, 12, 17, 16, 0, 0, DateTimeKind.Unspecified),
                1,
                "Forum Consumptive",
                "ملتقى إستهلاكي",
                3,
            }
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingCommercial_New_CreationUserId",
            schema: "Summit",
            table: "AccompanyingCommercial_New",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingCommercial_New_FKCategoryId",
            schema: "Summit",
            table: "AccompanyingCommercial_New",
            column: "FKCategoryId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingCommercial_New_FKCityId",
            schema: "Summit",
            table: "AccompanyingCommercial_New",
            column: "FKCityId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingCommercial_New_FKClassificationGroupId",
            schema: "Summit",
            table: "AccompanyingCommercial_New",
            column: "FKClassificationGroupId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingCommercial_New_FKEconomicSectionId",
            schema: "Summit",
            table: "AccompanyingCommercial_New",
            column: "FKEconomicSectionId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingCommercial_New_FKEventManagerId",
            schema: "Summit",
            table: "AccompanyingCommercial_New",
            column: "FKEventManagerId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingCommercial_New_FKLocationCategoryId",
            schema: "Summit",
            table: "AccompanyingCommercial_New",
            column: "FKLocationCategoryId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingCommercial_New_FKLocationId",
            schema: "Summit",
            table: "AccompanyingCommercial_New",
            column: "FKLocationId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingCommercial_New_FKRegionId",
            schema: "Summit",
            table: "AccompanyingCommercial_New",
            column: "FKRegionId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingCommercial_New_FKServiceId",
            schema: "Summit",
            table: "AccompanyingCommercial_New",
            column: "FKServiceId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingCommercial_New_LastUpdateUserId",
            schema: "Summit",
            table: "AccompanyingCommercial_New",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingCommercial_New_RequestNumber",
            schema: "Summit",
            table: "AccompanyingCommercial_New",
            column: "RequestNumber",
            unique: true
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingCommercialExternalSpeaker_CreationUserId",
            schema: "Summit",
            table: "AccompanyingCommercialExternalSpeaker",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingCommercialExternalSpeaker_FKAccompanyingCommercialId",
            schema: "Summit",
            table: "AccompanyingCommercialExternalSpeaker",
            column: "FKAccompanyingCommercialId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingCommercialExternalSpeaker_LastUpdateUserId",
            schema: "Summit",
            table: "AccompanyingCommercialExternalSpeaker",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingCommercialHall_CreationUserId",
            schema: "Summit",
            table: "AccompanyingCommercialHall",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingCommercialHall_FKAccompanyingCommercialId",
            schema: "Summit",
            table: "AccompanyingCommercialHall",
            column: "FKAccompanyingCommercialId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingCommercialHall_HallId",
            schema: "Summit",
            table: "AccompanyingCommercialHall",
            column: "HallId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingCommercialHall_LastUpdateUserId",
            schema: "Summit",
            table: "AccompanyingCommercialHall",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingCommercialInternalSpeaker_CreationUserId",
            schema: "Summit",
            table: "AccompanyingCommercialInternalSpeaker",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingCommercialInternalSpeaker_FKAccompanyingCommercialId",
            schema: "Summit",
            table: "AccompanyingCommercialInternalSpeaker",
            column: "FKAccompanyingCommercialId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingCommercialInternalSpeaker_FKSpeakerId",
            schema: "Summit",
            table: "AccompanyingCommercialInternalSpeaker",
            column: "FKSpeakerId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingCommercialInternalSpeaker_LastUpdateUserId",
            schema: "Summit",
            table: "AccompanyingCommercialInternalSpeaker",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingCommercialInternationalPreviousEventLocation_CreationUserId",
            schema: "Summit",
            table: "AccompanyingCommercialInternationalPreviousEventLocation",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingCommercialInternationalPreviousEventLocation_FKAccompanyingCommercialId",
            schema: "Summit",
            table: "AccompanyingCommercialInternationalPreviousEventLocation",
            column: "FKAccompanyingCommercialId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingCommercialInternationalPreviousEventLocation_FkCountryId",
            schema: "Summit",
            table: "AccompanyingCommercialInternationalPreviousEventLocation",
            column: "FkCountryId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingCommercialInternationalPreviousEventLocation_LastUpdateUserId",
            schema: "Summit",
            table: "AccompanyingCommercialInternationalPreviousEventLocation",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingCommercialLocalPreviousEventLocation_CreationUserId",
            schema: "Summit",
            table: "AccompanyingCommercialLocalPreviousEventLocation",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingCommercialLocalPreviousEventLocation_FKAccompanyingCommercialId",
            schema: "Summit",
            table: "AccompanyingCommercialLocalPreviousEventLocation",
            column: "FKAccompanyingCommercialId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingCommercialLocalPreviousEventLocation_FkCityId",
            schema: "Summit",
            table: "AccompanyingCommercialLocalPreviousEventLocation",
            column: "FkCityId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingCommercialLocalPreviousEventLocation_LastUpdateUserId",
            schema: "Summit",
            table: "AccompanyingCommercialLocalPreviousEventLocation",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingCommercialMediaCoverageLevel_CreationUserId",
            schema: "Summit",
            table: "AccompanyingCommercialMediaCoverageLevel",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingCommercialMediaCoverageLevel_FKAccompanyingCommercialId",
            schema: "Summit",
            table: "AccompanyingCommercialMediaCoverageLevel",
            column: "FKAccompanyingCommercialId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingCommercialMediaCoverageLevel_FkMediaCoverageLevel",
            schema: "Summit",
            table: "AccompanyingCommercialMediaCoverageLevel",
            column: "FkMediaCoverageLevel"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingCommercialMediaCoverageLevel_LastUpdateUserId",
            schema: "Summit",
            table: "AccompanyingCommercialMediaCoverageLevel",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingCommercialModification_CreationUserId",
            schema: "Summit",
            table: "AccompanyingCommercialModification",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingCommercialModification_FKAccompanyingCommercialId",
            schema: "Summit",
            table: "AccompanyingCommercialModification",
            column: "FKAccompanyingCommercialId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingCommercialModification_FKCityId",
            schema: "Summit",
            table: "AccompanyingCommercialModification",
            column: "FKCityId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingCommercialModification_FKLocationCategoryId",
            schema: "Summit",
            table: "AccompanyingCommercialModification",
            column: "FKLocationCategoryId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingCommercialModification_FKLocationId",
            schema: "Summit",
            table: "AccompanyingCommercialModification",
            column: "FKLocationId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingCommercialModification_FKRegionId",
            schema: "Summit",
            table: "AccompanyingCommercialModification",
            column: "FKRegionId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingCommercialModification_FKServiceId",
            schema: "Summit",
            table: "AccompanyingCommercialModification",
            column: "FKServiceId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingCommercialModification_LastUpdateUserId",
            schema: "Summit",
            table: "AccompanyingCommercialModification",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingCommercialModificationHall_AccompanyingCommercialModificationId",
            schema: "Summit",
            table: "AccompanyingCommercialModificationHall",
            column: "AccompanyingCommercialModificationId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingCommercialModificationHall_CreationUserId",
            schema: "Summit",
            table: "AccompanyingCommercialModificationHall",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingCommercialModificationHall_FKHallId",
            schema: "Summit",
            table: "AccompanyingCommercialModificationHall",
            column: "FKHallId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingCommercialModificationHall_LastUpdateUserId",
            schema: "Summit",
            table: "AccompanyingCommercialModificationHall",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingCommercialParticipatingCountries_CreationUserId",
            schema: "Summit",
            table: "AccompanyingCommercialParticipatingCountries",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingCommercialParticipatingCountries_FKAccompanyingCommercialId",
            schema: "Summit",
            table: "AccompanyingCommercialParticipatingCountries",
            column: "FKAccompanyingCommercialId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingCommercialParticipatingCountries_FKCountryId",
            schema: "Summit",
            table: "AccompanyingCommercialParticipatingCountries",
            column: "FKCountryId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingCommercialParticipatingCountries_LastUpdateUserId",
            schema: "Summit",
            table: "AccompanyingCommercialParticipatingCountries",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingCommercialSideEvent_CreationUserId",
            schema: "Summit",
            table: "AccompanyingCommercialSideEvent",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingCommercialSideEvent_FKAccompanyingCommercialId",
            schema: "Summit",
            table: "AccompanyingCommercialSideEvent",
            column: "FKAccompanyingCommercialId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingCommercialSideEvent_LastUpdateUserId",
            schema: "Summit",
            table: "AccompanyingCommercialSideEvent",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingCommercialSponsors_CreationUserId",
            schema: "Summit",
            table: "AccompanyingCommercialSponsors",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingCommercialSponsors_FKAccompanyingCommercialId",
            schema: "Summit",
            table: "AccompanyingCommercialSponsors",
            column: "FKAccompanyingCommercialId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingCommercialSponsors_LastUpdateUserId",
            schema: "Summit",
            table: "AccompanyingCommercialSponsors",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingCommercialTargetEntities_CreationUserId",
            schema: "Summit",
            table: "AccompanyingCommercialTargetEntities",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingCommercialTargetEntities_FKAccompanyingCommercialId",
            schema: "Summit",
            table: "AccompanyingCommercialTargetEntities",
            column: "FKAccompanyingCommercialId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingCommercialTargetEntities_FkTargetEntity",
            schema: "Summit",
            table: "AccompanyingCommercialTargetEntities",
            column: "FkTargetEntity"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingCommercialTargetEntities_LastUpdateUserId",
            schema: "Summit",
            table: "AccompanyingCommercialTargetEntities",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingCommercialTargetGroup_CreationUserId",
            schema: "Summit",
            table: "AccompanyingCommercialTargetGroup",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingCommercialTargetGroup_FKAccompanyingCommercialId",
            schema: "Summit",
            table: "AccompanyingCommercialTargetGroup",
            column: "FKAccompanyingCommercialId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingCommercialTargetGroup_FkTargetGroup",
            schema: "Summit",
            table: "AccompanyingCommercialTargetGroup",
            column: "FkTargetGroup"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingCommercialTargetGroup_LastUpdateUserId",
            schema: "Summit",
            table: "AccompanyingCommercialTargetGroup",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingConsumptive_New_CreationUserId",
            schema: "Summit",
            table: "AccompanyingConsumptive_New",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingConsumptive_New_FKCategoryId",
            schema: "Summit",
            table: "AccompanyingConsumptive_New",
            column: "FKCategoryId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingConsumptive_New_FKCityId",
            schema: "Summit",
            table: "AccompanyingConsumptive_New",
            column: "FKCityId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingConsumptive_New_FKClassificationGroupId",
            schema: "Summit",
            table: "AccompanyingConsumptive_New",
            column: "FKClassificationGroupId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingConsumptive_New_FKEconomicSectionId",
            schema: "Summit",
            table: "AccompanyingConsumptive_New",
            column: "FKEconomicSectionId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingConsumptive_New_FKEventManagerId",
            schema: "Summit",
            table: "AccompanyingConsumptive_New",
            column: "FKEventManagerId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingConsumptive_New_FKLocationCategoryId",
            schema: "Summit",
            table: "AccompanyingConsumptive_New",
            column: "FKLocationCategoryId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingConsumptive_New_FKLocationId",
            schema: "Summit",
            table: "AccompanyingConsumptive_New",
            column: "FKLocationId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingConsumptive_New_FKRegionId",
            schema: "Summit",
            table: "AccompanyingConsumptive_New",
            column: "FKRegionId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingConsumptive_New_FKServiceId",
            schema: "Summit",
            table: "AccompanyingConsumptive_New",
            column: "FKServiceId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingConsumptive_New_LastUpdateUserId",
            schema: "Summit",
            table: "AccompanyingConsumptive_New",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingConsumptive_New_RequestNumber",
            schema: "Summit",
            table: "AccompanyingConsumptive_New",
            column: "RequestNumber",
            unique: true
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingConsumptiveExternalSpeaker_CreationUserId",
            schema: "Summit",
            table: "AccompanyingConsumptiveExternalSpeaker",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingConsumptiveExternalSpeaker_FKAccompanyingConsumptiveId",
            schema: "Summit",
            table: "AccompanyingConsumptiveExternalSpeaker",
            column: "FKAccompanyingConsumptiveId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingConsumptiveExternalSpeaker_LastUpdateUserId",
            schema: "Summit",
            table: "AccompanyingConsumptiveExternalSpeaker",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingConsumptiveHall_CreationUserId",
            schema: "Summit",
            table: "AccompanyingConsumptiveHall",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingConsumptiveHall_FKAccompanyingConsumptiveId",
            schema: "Summit",
            table: "AccompanyingConsumptiveHall",
            column: "FKAccompanyingConsumptiveId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingConsumptiveHall_HallId",
            schema: "Summit",
            table: "AccompanyingConsumptiveHall",
            column: "HallId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingConsumptiveHall_LastUpdateUserId",
            schema: "Summit",
            table: "AccompanyingConsumptiveHall",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingConsumptiveInternalSpeaker_CreationUserId",
            schema: "Summit",
            table: "AccompanyingConsumptiveInternalSpeaker",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingConsumptiveInternalSpeaker_FKAccompanyingConsumptiveId",
            schema: "Summit",
            table: "AccompanyingConsumptiveInternalSpeaker",
            column: "FKAccompanyingConsumptiveId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingConsumptiveInternalSpeaker_FKSpeakerId",
            schema: "Summit",
            table: "AccompanyingConsumptiveInternalSpeaker",
            column: "FKSpeakerId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingConsumptiveInternalSpeaker_LastUpdateUserId",
            schema: "Summit",
            table: "AccompanyingConsumptiveInternalSpeaker",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingConsumptiveLocalPreviousEventLocation_CreationUserId",
            schema: "Summit",
            table: "AccompanyingConsumptiveLocalPreviousEventLocation",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingConsumptiveLocalPreviousEventLocation_FKAccompanyingConsumptiveId",
            schema: "Summit",
            table: "AccompanyingConsumptiveLocalPreviousEventLocation",
            column: "FKAccompanyingConsumptiveId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingConsumptiveLocalPreviousEventLocation_FkCityId",
            schema: "Summit",
            table: "AccompanyingConsumptiveLocalPreviousEventLocation",
            column: "FkCityId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingConsumptiveLocalPreviousEventLocation_LastUpdateUserId",
            schema: "Summit",
            table: "AccompanyingConsumptiveLocalPreviousEventLocation",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingConsumptiveMediaCoverageLevel_CreationUserId",
            schema: "Summit",
            table: "AccompanyingConsumptiveMediaCoverageLevel",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingConsumptiveMediaCoverageLevel_FKAccompanyingConsumptiveId",
            schema: "Summit",
            table: "AccompanyingConsumptiveMediaCoverageLevel",
            column: "FKAccompanyingConsumptiveId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingConsumptiveMediaCoverageLevel_FkMediaCoverageLevel",
            schema: "Summit",
            table: "AccompanyingConsumptiveMediaCoverageLevel",
            column: "FkMediaCoverageLevel"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingConsumptiveMediaCoverageLevel_LastUpdateUserId",
            schema: "Summit",
            table: "AccompanyingConsumptiveMediaCoverageLevel",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingConsumptiveModification_CreationUserId",
            schema: "Summit",
            table: "AccompanyingConsumptiveModification",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingConsumptiveModification_FKAccompanyingConsumptiveId",
            schema: "Summit",
            table: "AccompanyingConsumptiveModification",
            column: "FKAccompanyingConsumptiveId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingConsumptiveModification_FKCityId",
            schema: "Summit",
            table: "AccompanyingConsumptiveModification",
            column: "FKCityId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingConsumptiveModification_FKLocationCategoryId",
            schema: "Summit",
            table: "AccompanyingConsumptiveModification",
            column: "FKLocationCategoryId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingConsumptiveModification_FKLocationId",
            schema: "Summit",
            table: "AccompanyingConsumptiveModification",
            column: "FKLocationId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingConsumptiveModification_FKRegionId",
            schema: "Summit",
            table: "AccompanyingConsumptiveModification",
            column: "FKRegionId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingConsumptiveModification_FKServiceId",
            schema: "Summit",
            table: "AccompanyingConsumptiveModification",
            column: "FKServiceId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingConsumptiveModification_LastUpdateUserId",
            schema: "Summit",
            table: "AccompanyingConsumptiveModification",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingConsumptiveModificationHall_AccompanyingConsumptiveModificationId",
            schema: "Summit",
            table: "AccompanyingConsumptiveModificationHall",
            column: "AccompanyingConsumptiveModificationId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingConsumptiveModificationHall_CreationUserId",
            schema: "Summit",
            table: "AccompanyingConsumptiveModificationHall",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingConsumptiveModificationHall_FKHallId",
            schema: "Summit",
            table: "AccompanyingConsumptiveModificationHall",
            column: "FKHallId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingConsumptiveModificationHall_LastUpdateUserId",
            schema: "Summit",
            table: "AccompanyingConsumptiveModificationHall",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingConsumptiveParticipatingCountries_CreationUserId",
            schema: "Summit",
            table: "AccompanyingConsumptiveParticipatingCountries",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingConsumptiveParticipatingCountries_FKAccompanyingConsumptiveId",
            schema: "Summit",
            table: "AccompanyingConsumptiveParticipatingCountries",
            column: "FKAccompanyingConsumptiveId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingConsumptiveParticipatingCountries_FKCountryId",
            schema: "Summit",
            table: "AccompanyingConsumptiveParticipatingCountries",
            column: "FKCountryId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingConsumptiveParticipatingCountries_LastUpdateUserId",
            schema: "Summit",
            table: "AccompanyingConsumptiveParticipatingCountries",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingConsumptiveSideEvent_CreationUserId",
            schema: "Summit",
            table: "AccompanyingConsumptiveSideEvent",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingConsumptiveSideEvent_FKAccompanyingConsumptiveId",
            schema: "Summit",
            table: "AccompanyingConsumptiveSideEvent",
            column: "FKAccompanyingConsumptiveId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingConsumptiveSideEvent_LastUpdateUserId",
            schema: "Summit",
            table: "AccompanyingConsumptiveSideEvent",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingConsumptiveSponsors_CreationUserId",
            schema: "Summit",
            table: "AccompanyingConsumptiveSponsors",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingConsumptiveSponsors_FKAccompanyingConsumptiveId",
            schema: "Summit",
            table: "AccompanyingConsumptiveSponsors",
            column: "FKAccompanyingConsumptiveId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingConsumptiveSponsors_LastUpdateUserId",
            schema: "Summit",
            table: "AccompanyingConsumptiveSponsors",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingConsumptiveTargetEntities_CreationUserId",
            schema: "Summit",
            table: "AccompanyingConsumptiveTargetEntities",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingConsumptiveTargetEntities_FKAccompanyingConsumptiveId",
            schema: "Summit",
            table: "AccompanyingConsumptiveTargetEntities",
            column: "FKAccompanyingConsumptiveId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingConsumptiveTargetEntities_FkTargetEntity",
            schema: "Summit",
            table: "AccompanyingConsumptiveTargetEntities",
            column: "FkTargetEntity"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingConsumptiveTargetEntities_LastUpdateUserId",
            schema: "Summit",
            table: "AccompanyingConsumptiveTargetEntities",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingConsumptiveTargetGroup_CreationUserId",
            schema: "Summit",
            table: "AccompanyingConsumptiveTargetGroup",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingConsumptiveTargetGroup_FKAccompanyingConsumptiveId",
            schema: "Summit",
            table: "AccompanyingConsumptiveTargetGroup",
            column: "FKAccompanyingConsumptiveId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingConsumptiveTargetGroup_FkTargetGroup",
            schema: "Summit",
            table: "AccompanyingConsumptiveTargetGroup",
            column: "FkTargetGroup"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccompanyingConsumptiveTargetGroup_LastUpdateUserId",
            schema: "Summit",
            table: "AccompanyingConsumptiveTargetGroup",
            column: "LastUpdateUserId"
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "AccompanyingCommercialExternalSpeaker", schema: "Summit");

        migrationBuilder.DropTable(name: "AccompanyingCommercialHall", schema: "Summit");

        migrationBuilder.DropTable(name: "AccompanyingCommercialInternalSpeaker", schema: "Summit");

        migrationBuilder.DropTable(name: "AccompanyingCommercialInternationalPreviousEventLocation", schema: "Summit");

        migrationBuilder.DropTable(name: "AccompanyingCommercialLocalPreviousEventLocation", schema: "Summit");

        migrationBuilder.DropTable(name: "AccompanyingCommercialMediaCoverageLevel", schema: "Summit");

        migrationBuilder.DropTable(name: "AccompanyingCommercialModificationHall", schema: "Summit");

        migrationBuilder.DropTable(name: "AccompanyingCommercialParticipatingCountries", schema: "Summit");

        migrationBuilder.DropTable(name: "AccompanyingCommercialSideEvent", schema: "Summit");

        migrationBuilder.DropTable(name: "AccompanyingCommercialSponsors", schema: "Summit");

        migrationBuilder.DropTable(name: "AccompanyingCommercialTargetEntities", schema: "Summit");

        migrationBuilder.DropTable(name: "AccompanyingCommercialTargetGroup", schema: "Summit");

        migrationBuilder.DropTable(name: "AccompanyingConsumptiveExternalSpeaker", schema: "Summit");

        migrationBuilder.DropTable(name: "AccompanyingConsumptiveHall", schema: "Summit");

        migrationBuilder.DropTable(name: "AccompanyingConsumptiveInternalSpeaker", schema: "Summit");

        migrationBuilder.DropTable(name: "AccompanyingConsumptiveLocalPreviousEventLocation", schema: "Summit");

        migrationBuilder.DropTable(name: "AccompanyingConsumptiveMediaCoverageLevel", schema: "Summit");

        migrationBuilder.DropTable(name: "AccompanyingConsumptiveModificationHall", schema: "Summit");

        migrationBuilder.DropTable(name: "AccompanyingConsumptiveParticipatingCountries", schema: "Summit");

        migrationBuilder.DropTable(name: "AccompanyingConsumptiveSideEvent", schema: "Summit");

        migrationBuilder.DropTable(name: "AccompanyingConsumptiveSponsors", schema: "Summit");

        migrationBuilder.DropTable(name: "AccompanyingConsumptiveTargetEntities", schema: "Summit");

        migrationBuilder.DropTable(name: "AccompanyingConsumptiveTargetGroup", schema: "Summit");

        migrationBuilder.DropTable(name: "AccompanyingCommercialModification", schema: "Summit");

        migrationBuilder.DropTable(name: "AccompanyingConsumptiveModification", schema: "Summit");

        migrationBuilder.DropTable(name: "AccompanyingCommercial_New", schema: "Summit");

        migrationBuilder.DropTable(name: "AccompanyingConsumptive_New", schema: "Summit");

        migrationBuilder.DeleteData(schema: "Master", table: "Service", keyColumn: "Id", keyValue: 19);

        migrationBuilder.RenameColumn(
            name: "FKAccompanyingId",
            schema: "Summit",
            table: "SeminarTargetEntities",
            newName: "FKConcourseId"
        );

        migrationBuilder.RenameColumn(
            name: "AccompanyingActivity",
            schema: "Summit",
            table: "Seminar_New",
            newName: "ConcourseActivity"
        );

        migrationBuilder.RenameColumn(
            name: "FKAccompanyingId",
            schema: "Summit",
            table: "ForumTargetEntities",
            newName: "FKConcourseId"
        );

        migrationBuilder.RenameColumn(
            name: "AccompanyingActivity",
            schema: "Summit",
            table: "Forum_New",
            newName: "ConcourseActivity"
        );

        migrationBuilder.RenameColumn(
            name: "FKAccompanyingId",
            schema: "Summit",
            table: "ConferenceTargetEntities",
            newName: "FKConcourseId"
        );

        migrationBuilder.RenameColumn(
            name: "AccompanyingActivity",
            schema: "Summit",
            table: "Conference_New",
            newName: "ConcourseActivity"
        );

        migrationBuilder.CreateTable(
            name: "ConcourseCommercial_New",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                FKCategoryId = table.Column<int>(type: "int", nullable: false),
                FKCityId = table.Column<int>(type: "int", nullable: true),
                FKClassificationGroupId = table.Column<int>(type: "int", nullable: false),
                FKEconomicSectionId = table.Column<int>(type: "int", nullable: false),
                FKEventManagerId = table.Column<int>(type: "int", nullable: false),
                FKLocationCategoryId = table.Column<int>(type: "int", nullable: true),
                FKLocationId = table.Column<int>(type: "int", nullable: true),
                FKRegionId = table.Column<int>(type: "int", nullable: true),
                FKServiceId = table.Column<int>(type: "int", nullable: false),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                AmountOfRentedSpace = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                AuthorizationLetterAttachmentDocId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                AuthorizedPersonName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                BokkEventLocationDocId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                BusinessActivity = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ConcourseActivity = table.Column<string>(type: "nvarchar(max)", nullable: true),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                DescriptionAr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                DueDateGregorian = table.Column<DateTime>(type: "datetime2", nullable: false),
                DueDateHijri = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                EventLocalOccurrencesPerYear = table.Column<int>(type: "int", nullable: false),
                EventUInternationalOccurrencesPerYear = table.Column<int>(type: "int", nullable: false),
                EventVenueSpace = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                ExternalSpeakersDocId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                GeneralEventPlanDocId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Goals = table.Column<string>(type: "nvarchar(max)", nullable: false),
                GroupName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                HasAccompanyingEvents = table.Column<bool>(type: "bit", nullable: true),
                HasAssociatedLecturesOrWorkshops = table.Column<bool>(type: "bit", nullable: true),
                HasEventSponsors = table.Column<bool>(type: "bit", nullable: true),
                HasExternalSpeakers = table.Column<bool>(type: "bit", nullable: false),
                HasFees = table.Column<bool>(type: "bit", nullable: false),
                HasRegisteredAuthoritySpeakers = table.Column<bool>(type: "bit", nullable: false),
                HasSponsorsAndParticipantsExhibition = table.Column<bool>(type: "bit", nullable: false),
                InternationalAttendeesNumber = table.Column<int>(type: "int", nullable: false),
                InternationalExhibitorsCount = table.Column<int>(type: "int", nullable: true),
                InternationalFemaleSpeakersCount = table.Column<int>(type: "int", nullable: false),
                InternationalMaleSpeakersCount = table.Column<int>(type: "int", nullable: false),
                InternationalParticipantsCount = table.Column<int>(type: "int", nullable: false),
                IsEventOwnerGovernmentOrOther = table.Column<bool>(type: "bit", nullable: false),
                IsInsideKingdom = table.Column<bool>(type: "bit", nullable: false),
                IsLocalEvent = table.Column<bool>(type: "bit", nullable: false),
                IsLocationCategoryPermenant = table.Column<bool>(type: "bit", nullable: false),
                IsRepeated = table.Column<bool>(type: "bit", nullable: true),
                IssueDateGregorian = table.Column<DateTime>(type: "datetime2", nullable: false),
                IssueDateHijri = table.Column<string>(type: "nvarchar(max)", nullable: false),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LocalAttendeesNumber = table.Column<int>(type: "int", nullable: false),
                LocalExhibitorsCount = table.Column<int>(type: "int", nullable: true),
                LocalFemaleSpeakersCount = table.Column<int>(type: "int", nullable: false),
                LocalMaleSpeakersCount = table.Column<int>(type: "int", nullable: false),
                LocalParticipantsCount = table.Column<int>(type: "int", nullable: false),
                Message = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                MobileNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                NameAr = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                NameEn = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                NumberOfDisplayAreas = table.Column<int>(type: "int", nullable: true),
                NumberOfPermanentJobs = table.Column<int>(type: "int", nullable: true),
                NumberOfTemporaryJobs = table.Column<int>(type: "int", nullable: true),
                NumberRegions = table.Column<int>(type: "int", nullable: true),
                OtherTargetEntity = table.Column<string>(type: "nvarchar(max)", nullable: true),
                OwnerEntityName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                OwningEntityName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ParticipatingCountriesCountForSpeakerOrSponsor = table.Column<int>(type: "int", nullable: false),
                PaymentValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ProcessInstanceId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                RequestNumber = table.Column<string>(type: "nvarchar(450)", nullable: false),
                ResponsiblePersonName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ShortName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                SpeakersCount = table.Column<int>(type: "int", nullable: true),
                SummitAssociatedLecturesAndWorkshops = table.Column<string>(type: "nvarchar(max)", nullable: true),
                TimeFrom = table.Column<TimeOnly>(type: "time", nullable: false),
                TimeTo = table.Column<TimeOnly>(type: "time", nullable: false),
                TopicDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                TotalPlannedAllocatedArea = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                UnifiedNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Vision = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                Website = table.Column<string>(type: "nvarchar(max)", nullable: false),
                WorkplanDocId = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                FKCategoryId = table.Column<int>(type: "int", nullable: false),
                FKCityId = table.Column<int>(type: "int", nullable: true),
                FKClassificationGroupId = table.Column<int>(type: "int", nullable: false),
                FKEconomicSectionId = table.Column<int>(type: "int", nullable: false),
                FKEventManagerId = table.Column<int>(type: "int", nullable: false),
                FKLocationCategoryId = table.Column<int>(type: "int", nullable: true),
                FKLocationId = table.Column<int>(type: "int", nullable: true),
                FKRegionId = table.Column<int>(type: "int", nullable: true),
                FKServiceId = table.Column<int>(type: "int", nullable: false),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                AmountOfRentedSpace = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                AuthorizationLetterAttachmentDocId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                AuthorizedPersonName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                BokkEventLocationDocId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                BusinessActivity = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ConcourseActivity = table.Column<string>(type: "nvarchar(max)", nullable: true),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                DescriptionAr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                DueDateGregorian = table.Column<DateTime>(type: "datetime2", nullable: false),
                DueDateHijri = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                EventLocalOccurrencesPerYear = table.Column<int>(type: "int", nullable: false),
                EventUInternationalOccurrencesPerYear = table.Column<int>(type: "int", nullable: false),
                EventVenueSpace = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                ExternalSpeakersDocId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                GeneralEventPlanDocId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Goals = table.Column<string>(type: "nvarchar(max)", nullable: false),
                GroupName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                HasAccompanyingEvents = table.Column<bool>(type: "bit", nullable: true),
                HasAssociatedLecturesOrWorkshops = table.Column<bool>(type: "bit", nullable: true),
                HasEventSponsors = table.Column<bool>(type: "bit", nullable: true),
                HasExternalSpeakers = table.Column<bool>(type: "bit", nullable: false),
                HasFees = table.Column<bool>(type: "bit", nullable: false),
                HasRegisteredAuthoritySpeakers = table.Column<bool>(type: "bit", nullable: false),
                HasSponsorsAndParticipantsExhibition = table.Column<bool>(type: "bit", nullable: false),
                InternationalAttendeesNumber = table.Column<int>(type: "int", nullable: false),
                InternationalExhibitorsCount = table.Column<int>(type: "int", nullable: true),
                InternationalFemaleSpeakersCount = table.Column<int>(type: "int", nullable: false),
                InternationalMaleSpeakersCount = table.Column<int>(type: "int", nullable: false),
                InternationalParticipantsCount = table.Column<int>(type: "int", nullable: false),
                IsEventOwnerGovernmentOrOther = table.Column<bool>(type: "bit", nullable: false),
                IsInsideKingdom = table.Column<bool>(type: "bit", nullable: false),
                IsLocalEvent = table.Column<bool>(type: "bit", nullable: false),
                IsLocationCategoryPermenant = table.Column<bool>(type: "bit", nullable: false),
                IsRepeated = table.Column<bool>(type: "bit", nullable: true),
                IssueDateGregorian = table.Column<DateTime>(type: "datetime2", nullable: false),
                IssueDateHijri = table.Column<string>(type: "nvarchar(max)", nullable: false),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LocalAttendeesNumber = table.Column<int>(type: "int", nullable: false),
                LocalExhibitorsCount = table.Column<int>(type: "int", nullable: true),
                LocalFemaleSpeakersCount = table.Column<int>(type: "int", nullable: false),
                LocalMaleSpeakersCount = table.Column<int>(type: "int", nullable: false),
                LocalParticipantsCount = table.Column<int>(type: "int", nullable: false),
                Message = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                MobileNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                NameAr = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                NameEn = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                NumberOfDisplayAreas = table.Column<int>(type: "int", nullable: true),
                NumberOfPermanentJobs = table.Column<int>(type: "int", nullable: true),
                NumberOfTemporaryJobs = table.Column<int>(type: "int", nullable: true),
                NumberRegions = table.Column<int>(type: "int", nullable: true),
                OtherTargetEntity = table.Column<string>(type: "nvarchar(max)", nullable: true),
                OwnerEntityName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                OwningEntityName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ParticipatingCountriesCountForSpeakerOrSponsor = table.Column<int>(type: "int", nullable: false),
                PaymentValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ProcessInstanceId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                RequestNumber = table.Column<string>(type: "nvarchar(450)", nullable: false),
                ResponsiblePersonName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ShortName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                SpeakersCount = table.Column<int>(type: "int", nullable: true),
                SummitAssociatedLecturesAndWorkshops = table.Column<string>(type: "nvarchar(max)", nullable: true),
                TimeFrom = table.Column<TimeOnly>(type: "time", nullable: false),
                TimeTo = table.Column<TimeOnly>(type: "time", nullable: false),
                TopicDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                TotalPlannedAllocatedArea = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                UnifiedNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Vision = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                Website = table.Column<string>(type: "nvarchar(max)", nullable: false),
                WorkplanDocId = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
            name: "ConcourseCommercialExternalSpeaker",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                FKConcourseCommercialId = table.Column<int>(type: "int", nullable: false),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                CountryCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                CountryOfResidence = table.Column<string>(type: "nvarchar(max)", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                DocumentNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                DocumentType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                MobileNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Nationality = table.Column<string>(type: "nvarchar(max)", nullable: false),
                ParentRequestNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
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
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                FKConcourseCommercialId = table.Column<int>(type: "int", nullable: false),
                HallId = table.Column<int>(type: "int", nullable: false),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                FKHallId = table.Column<int>(type: "int", nullable: false),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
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
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                FKConcourseCommercialId = table.Column<int>(type: "int", nullable: false),
                FKSpeakerId = table.Column<int>(type: "int", nullable: false),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                SpeakerName = table.Column<string>(type: "nvarchar(max)", nullable: false),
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
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                FKConcourseCommercialId = table.Column<int>(type: "int", nullable: false),
                FkCountryId = table.Column<int>(type: "int", nullable: false),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                InternationalEventDateGregorian = table.Column<DateTime>(type: "datetime2", nullable: false),
                InternationalEventDateHijri = table.Column<string>(type: "nvarchar(max)", nullable: false),
                InternationalVersionNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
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
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                FkCityId = table.Column<int>(type: "int", nullable: false),
                FKConcourseCommercialId = table.Column<int>(type: "int", nullable: false),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LocalEventDateGregorian = table.Column<DateTime>(type: "datetime2", nullable: false),
                LocalEventDateHijri = table.Column<string>(type: "nvarchar(max)", nullable: false),
                LocalVersionNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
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
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                FKConcourseCommercialId = table.Column<int>(type: "int", nullable: false),
                FkMediaCoverageLevel = table.Column<int>(type: "int", nullable: false),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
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
            name: "ConcourseCommercialModification",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                FKCityId = table.Column<int>(type: "int", nullable: true),
                FKConcourseCommercialId = table.Column<int>(type: "int", nullable: false),
                FKLocationCategoryId = table.Column<int>(type: "int", nullable: true),
                FKLocationId = table.Column<int>(type: "int", nullable: true),
                FKRegionId = table.Column<int>(type: "int", nullable: true),
                FKServiceId = table.Column<int>(type: "int", nullable: false),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                AmountOfRentedSpace = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                BokkEventLocationDocId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                DueDateGregorian = table.Column<DateTime>(type: "datetime2", nullable: false),
                DueDateHijri = table.Column<string>(type: "nvarchar(max)", nullable: false),
                EditReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                EventLayoutDocId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                EventVenueSpace = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                GeneralEventPlanDocId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                IsCorrectInfo = table.Column<bool>(type: "bit", nullable: true),
                IsDateChanged = table.Column<bool>(type: "bit", nullable: false),
                IsFeesNonRefundable = table.Column<bool>(type: "bit", nullable: true),
                IsLocationCategoryPermenant = table.Column<bool>(type: "bit", nullable: false),
                IsPlaceChanged = table.Column<bool>(type: "bit", nullable: false),
                IsTermsAndConditions = table.Column<bool>(type: "bit", nullable: true),
                IssueDateGregorian = table.Column<DateTime>(type: "datetime2", nullable: false),
                IssueDateHijri = table.Column<string>(type: "nvarchar(max)", nullable: false),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LocationDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                LocationLink = table.Column<string>(type: "nvarchar(max)", nullable: true),
                MunicipalLicenseDocId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                NameAr = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                NameEn = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                Neighborhood = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                NumberOfDisplayAreas = table.Column<int>(type: "int", nullable: true),
                NumberRegions = table.Column<int>(type: "int", nullable: false),
                ProductOwnershipDocId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                RequestNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                ShortName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Street = table.Column<string>(type: "nvarchar(max)", nullable: true),
                TimeFrom = table.Column<TimeOnly>(type: "time", nullable: false),
                TimeTo = table.Column<TimeOnly>(type: "time", nullable: false),
                WorkplanDocId = table.Column<string>(type: "nvarchar(max)", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConcourseCommercialModification", x => x.Id);
                table.ForeignKey(
                    name: "FK_ConcourseCommercialModification_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConcourseCommercialModification_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConcourseCommercialModification_CapabilitiesHeadquarter_FKLocationId",
                    column: x => x.FKLocationId,
                    principalSchema: "Accounts",
                    principalTable: "CapabilitiesHeadquarter",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_ConcourseCommercialModification_ConcourseCommercial_New_FKConcourseCommercialId",
                    column: x => x.FKConcourseCommercialId,
                    principalSchema: "Summit",
                    principalTable: "ConcourseCommercial_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_ConcourseCommercialModification_EnumValue_FKLocationCategoryId",
                    column: x => x.FKLocationCategoryId,
                    principalSchema: "Setting",
                    principalTable: "EnumValue",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_ConcourseCommercialModification_Lookup_FKRegionId",
                    column: x => x.FKRegionId,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_ConcourseCommercialModification_Service_FKServiceId",
                    column: x => x.FKServiceId,
                    principalSchema: "Master",
                    principalTable: "Service",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_ConcourseCommercialModification_SubLookup_FKCityId",
                    column: x => x.FKCityId,
                    principalSchema: "Lookup",
                    principalTable: "SubLookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "ConcourseCommercialParticipatingCountries",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                FKConcourseCommercialId = table.Column<int>(type: "int", nullable: false),
                FKCountryId = table.Column<int>(type: "int", nullable: false),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConcourseCommercialParticipatingCountries", x => x.Id);
                table.ForeignKey(
                    name: "FK_ConcourseCommercialParticipatingCountries_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConcourseCommercialParticipatingCountries_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConcourseCommercialParticipatingCountries_ConcourseCommercial_New_FKConcourseCommercialId",
                    column: x => x.FKConcourseCommercialId,
                    principalSchema: "Summit",
                    principalTable: "ConcourseCommercial_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_ConcourseCommercialParticipatingCountries_Lookup_FKCountryId",
                    column: x => x.FKCountryId,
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
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                FKConcourseCommercialId = table.Column<int>(type: "int", nullable: false),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                Description = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                DocId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                DocName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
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
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                FKConcourseCommercialId = table.Column<int>(type: "int", nullable: false),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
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
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                FKConcourseCommercialId = table.Column<int>(type: "int", nullable: false),
                FkTargetEntity = table.Column<int>(type: "int", nullable: false),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                FKConcourseId = table.Column<int>(type: "int", nullable: false),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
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
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                FKConcourseCommercialId = table.Column<int>(type: "int", nullable: false),
                FkTargetGroup = table.Column<int>(type: "int", nullable: false),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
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
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                FKConcourseConsumptiveId = table.Column<int>(type: "int", nullable: false),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                CountryCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                CountryOfResidence = table.Column<string>(type: "nvarchar(max)", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                DocumentNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                DocumentType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                MobileNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Nationality = table.Column<string>(type: "nvarchar(max)", nullable: false),
                ParentRequestNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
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
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                FKConcourseConsumptiveId = table.Column<int>(type: "int", nullable: false),
                HallId = table.Column<int>(type: "int", nullable: false),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                FKHallId = table.Column<int>(type: "int", nullable: false),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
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
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                FKConcourseConsumptiveId = table.Column<int>(type: "int", nullable: false),
                FKSpeakerId = table.Column<int>(type: "int", nullable: false),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                SpeakerName = table.Column<string>(type: "nvarchar(max)", nullable: false),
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
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                FkCityId = table.Column<int>(type: "int", nullable: false),
                FKConcourseConsumptiveId = table.Column<int>(type: "int", nullable: false),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LocalEventDateGregorian = table.Column<DateTime>(type: "datetime2", nullable: false),
                LocalEventDateHijri = table.Column<string>(type: "nvarchar(max)", nullable: false),
                LocalVersionNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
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
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                FKConcourseConsumptiveId = table.Column<int>(type: "int", nullable: false),
                FkMediaCoverageLevel = table.Column<int>(type: "int", nullable: false),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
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
            name: "ConcourseConsumptiveModification",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                FKCityId = table.Column<int>(type: "int", nullable: true),
                FKConcourseConsumptiveId = table.Column<int>(type: "int", nullable: false),
                FKLocationCategoryId = table.Column<int>(type: "int", nullable: true),
                FKLocationId = table.Column<int>(type: "int", nullable: true),
                FKRegionId = table.Column<int>(type: "int", nullable: true),
                FKServiceId = table.Column<int>(type: "int", nullable: false),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                AmountOfRentedSpace = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                BokkEventLocationDocId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                DueDateGregorian = table.Column<DateTime>(type: "datetime2", nullable: true),
                DueDateHijri = table.Column<string>(type: "nvarchar(max)", nullable: true),
                EditReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                EventLayoutDocId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                EventVenueSpace = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                GeneralEventPlanDocId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                IsCorrectInfo = table.Column<bool>(type: "bit", nullable: true),
                IsDateChanged = table.Column<bool>(type: "bit", nullable: false),
                IsFeesNonRefundable = table.Column<bool>(type: "bit", nullable: true),
                IsLocationCategoryPermenant = table.Column<bool>(type: "bit", nullable: false),
                IsPlaceChanged = table.Column<bool>(type: "bit", nullable: false),
                IsTermsAndConditions = table.Column<bool>(type: "bit", nullable: true),
                IssueDateGregorian = table.Column<DateTime>(type: "datetime2", nullable: true),
                IssueDateHijri = table.Column<string>(type: "nvarchar(max)", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LocationDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                LocationLink = table.Column<string>(type: "nvarchar(max)", nullable: true),
                MunicipalLicenseDocId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                NameAr = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                NameEn = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                Neighborhood = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                NumberOfDisplayAreas = table.Column<int>(type: "int", nullable: true),
                NumberRegions = table.Column<int>(type: "int", nullable: false),
                ProductOwnershipDocId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                RequestNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                ShortName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Street = table.Column<string>(type: "nvarchar(max)", nullable: true),
                TimeFrom = table.Column<TimeOnly>(type: "time", nullable: false),
                TimeTo = table.Column<TimeOnly>(type: "time", nullable: false),
                WorkplanDocId = table.Column<string>(type: "nvarchar(max)", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConcourseConsumptiveModification", x => x.Id);
                table.ForeignKey(
                    name: "FK_ConcourseConsumptiveModification_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConcourseConsumptiveModification_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConcourseConsumptiveModification_CapabilitiesHeadquarter_FKLocationId",
                    column: x => x.FKLocationId,
                    principalSchema: "Accounts",
                    principalTable: "CapabilitiesHeadquarter",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_ConcourseConsumptiveModification_ConcourseConsumptive_New_FKConcourseConsumptiveId",
                    column: x => x.FKConcourseConsumptiveId,
                    principalSchema: "Summit",
                    principalTable: "ConcourseConsumptive_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_ConcourseConsumptiveModification_EnumValue_FKLocationCategoryId",
                    column: x => x.FKLocationCategoryId,
                    principalSchema: "Setting",
                    principalTable: "EnumValue",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_ConcourseConsumptiveModification_Lookup_FKRegionId",
                    column: x => x.FKRegionId,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_ConcourseConsumptiveModification_Service_FKServiceId",
                    column: x => x.FKServiceId,
                    principalSchema: "Master",
                    principalTable: "Service",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_ConcourseConsumptiveModification_SubLookup_FKCityId",
                    column: x => x.FKCityId,
                    principalSchema: "Lookup",
                    principalTable: "SubLookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "ConcourseConsumptiveParticipatingCountries",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                FKConcourseConsumptiveId = table.Column<int>(type: "int", nullable: false),
                FKCountryId = table.Column<int>(type: "int", nullable: false),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConcourseConsumptiveParticipatingCountries", x => x.Id);
                table.ForeignKey(
                    name: "FK_ConcourseConsumptiveParticipatingCountries_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConcourseConsumptiveParticipatingCountries_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConcourseConsumptiveParticipatingCountries_ConcourseConsumptive_New_FKConcourseConsumptiveId",
                    column: x => x.FKConcourseConsumptiveId,
                    principalSchema: "Summit",
                    principalTable: "ConcourseConsumptive_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_ConcourseConsumptiveParticipatingCountries_Lookup_FKCountryId",
                    column: x => x.FKCountryId,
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
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                FKConcourseConsumptiveId = table.Column<int>(type: "int", nullable: false),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                Description = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                DocId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                DocName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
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
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                FKConcourseConsumptiveId = table.Column<int>(type: "int", nullable: false),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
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
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                FKConcourseConsumptiveId = table.Column<int>(type: "int", nullable: false),
                FkTargetEntity = table.Column<int>(type: "int", nullable: false),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                FKConcourseId = table.Column<int>(type: "int", nullable: false),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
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
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                FKConcourseConsumptiveId = table.Column<int>(type: "int", nullable: false),
                FkTargetGroup = table.Column<int>(type: "int", nullable: false),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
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
            name: "ConcourseCommercialModificationHall",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                ConcourseCommercialModificationId = table.Column<int>(type: "int", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                FKHallId = table.Column<int>(type: "int", nullable: false),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConcourseCommercialModificationHall", x => x.Id);
                table.ForeignKey(
                    name: "FK_ConcourseCommercialModificationHall_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConcourseCommercialModificationHall_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConcourseCommercialModificationHall_ConcourseCommercialModification_ConcourseCommercialModificationId",
                    column: x => x.ConcourseCommercialModificationId,
                    principalSchema: "Summit",
                    principalTable: "ConcourseCommercialModification",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_ConcourseCommercialModificationHall_Hall_FKHallId",
                    column: x => x.FKHallId,
                    principalSchema: "Accounts",
                    principalTable: "Hall",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "ConcourseConsumptiveModificationHall",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                ConcourseConsumptiveModificationId = table.Column<int>(type: "int", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                FKHallId = table.Column<int>(type: "int", nullable: false),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConcourseConsumptiveModificationHall", x => x.Id);
                table.ForeignKey(
                    name: "FK_ConcourseConsumptiveModificationHall_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConcourseConsumptiveModificationHall_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConcourseConsumptiveModificationHall_ConcourseConsumptiveModification_ConcourseConsumptiveModificationId",
                    column: x => x.ConcourseConsumptiveModificationId,
                    principalSchema: "Summit",
                    principalTable: "ConcourseConsumptiveModification",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_ConcourseConsumptiveModificationHall_Hall_FKHallId",
                    column: x => x.FKHallId,
                    principalSchema: "Accounts",
                    principalTable: "Hall",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.UpdateData(
            schema: "Master",
            table: "Service",
            keyColumn: "Id",
            keyValue: 15,
            columns: new[] { "Name", "NameAr" },
            values: new object[] { "Forum Gathering", "ملتقى" }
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
            name: "IX_ConcourseCommercialModification_CreationUserId",
            schema: "Summit",
            table: "ConcourseCommercialModification",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseCommercialModification_FKCityId",
            schema: "Summit",
            table: "ConcourseCommercialModification",
            column: "FKCityId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseCommercialModification_FKConcourseCommercialId",
            schema: "Summit",
            table: "ConcourseCommercialModification",
            column: "FKConcourseCommercialId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseCommercialModification_FKLocationCategoryId",
            schema: "Summit",
            table: "ConcourseCommercialModification",
            column: "FKLocationCategoryId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseCommercialModification_FKLocationId",
            schema: "Summit",
            table: "ConcourseCommercialModification",
            column: "FKLocationId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseCommercialModification_FKRegionId",
            schema: "Summit",
            table: "ConcourseCommercialModification",
            column: "FKRegionId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseCommercialModification_FKServiceId",
            schema: "Summit",
            table: "ConcourseCommercialModification",
            column: "FKServiceId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseCommercialModification_LastUpdateUserId",
            schema: "Summit",
            table: "ConcourseCommercialModification",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseCommercialModificationHall_ConcourseCommercialModificationId",
            schema: "Summit",
            table: "ConcourseCommercialModificationHall",
            column: "ConcourseCommercialModificationId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseCommercialModificationHall_CreationUserId",
            schema: "Summit",
            table: "ConcourseCommercialModificationHall",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseCommercialModificationHall_FKHallId",
            schema: "Summit",
            table: "ConcourseCommercialModificationHall",
            column: "FKHallId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseCommercialModificationHall_LastUpdateUserId",
            schema: "Summit",
            table: "ConcourseCommercialModificationHall",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseCommercialParticipatingCountries_CreationUserId",
            schema: "Summit",
            table: "ConcourseCommercialParticipatingCountries",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseCommercialParticipatingCountries_FKConcourseCommercialId",
            schema: "Summit",
            table: "ConcourseCommercialParticipatingCountries",
            column: "FKConcourseCommercialId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseCommercialParticipatingCountries_FKCountryId",
            schema: "Summit",
            table: "ConcourseCommercialParticipatingCountries",
            column: "FKCountryId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseCommercialParticipatingCountries_LastUpdateUserId",
            schema: "Summit",
            table: "ConcourseCommercialParticipatingCountries",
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
            name: "IX_ConcourseConsumptiveModification_CreationUserId",
            schema: "Summit",
            table: "ConcourseConsumptiveModification",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseConsumptiveModification_FKCityId",
            schema: "Summit",
            table: "ConcourseConsumptiveModification",
            column: "FKCityId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseConsumptiveModification_FKConcourseConsumptiveId",
            schema: "Summit",
            table: "ConcourseConsumptiveModification",
            column: "FKConcourseConsumptiveId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseConsumptiveModification_FKLocationCategoryId",
            schema: "Summit",
            table: "ConcourseConsumptiveModification",
            column: "FKLocationCategoryId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseConsumptiveModification_FKLocationId",
            schema: "Summit",
            table: "ConcourseConsumptiveModification",
            column: "FKLocationId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseConsumptiveModification_FKRegionId",
            schema: "Summit",
            table: "ConcourseConsumptiveModification",
            column: "FKRegionId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseConsumptiveModification_FKServiceId",
            schema: "Summit",
            table: "ConcourseConsumptiveModification",
            column: "FKServiceId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseConsumptiveModification_LastUpdateUserId",
            schema: "Summit",
            table: "ConcourseConsumptiveModification",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseConsumptiveModificationHall_ConcourseConsumptiveModificationId",
            schema: "Summit",
            table: "ConcourseConsumptiveModificationHall",
            column: "ConcourseConsumptiveModificationId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseConsumptiveModificationHall_CreationUserId",
            schema: "Summit",
            table: "ConcourseConsumptiveModificationHall",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseConsumptiveModificationHall_FKHallId",
            schema: "Summit",
            table: "ConcourseConsumptiveModificationHall",
            column: "FKHallId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseConsumptiveModificationHall_LastUpdateUserId",
            schema: "Summit",
            table: "ConcourseConsumptiveModificationHall",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseConsumptiveParticipatingCountries_CreationUserId",
            schema: "Summit",
            table: "ConcourseConsumptiveParticipatingCountries",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseConsumptiveParticipatingCountries_FKConcourseConsumptiveId",
            schema: "Summit",
            table: "ConcourseConsumptiveParticipatingCountries",
            column: "FKConcourseConsumptiveId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseConsumptiveParticipatingCountries_FKCountryId",
            schema: "Summit",
            table: "ConcourseConsumptiveParticipatingCountries",
            column: "FKCountryId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseConsumptiveParticipatingCountries_LastUpdateUserId",
            schema: "Summit",
            table: "ConcourseConsumptiveParticipatingCountries",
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
    }
}
