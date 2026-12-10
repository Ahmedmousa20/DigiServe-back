using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables;

/// <inheritdoc />
public partial class ApplicationInboxRequest_Migrations : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(name: "Services");

        migrationBuilder.EnsureSchema(name: "Meetings");

        migrationBuilder.CreateSequence(name: "WorkshopSequence");

        migrationBuilder.CreateTable(
            name: "ApplicantDraft",
            schema: "Services",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKLinkedAccountId = table.Column<int>(type: "int", nullable: false),
                ServiceType = table.Column<int>(type: "int", nullable: false),
                JsonValue = table.Column<string>(type: "nvarchar(max)", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ApplicantDraft", x => x.Id);
                table.ForeignKey(
                    name: "FK_ApplicantDraft_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ApplicantDraft_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ApplicantDraft_LinkedAccount_FKLinkedAccountId",
                    column: x => x.FKLinkedAccountId,
                    principalSchema: "Orders",
                    principalTable: "LinkedAccount",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "ApplicationInboxRequest",
            schema: "Services",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                RequestNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                ShortName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                ServiceName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                FKServiceId = table.Column<int>(type: "int", nullable: false),
                FKStatusId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ApplicationInboxRequest", x => x.Id);
                table.ForeignKey(
                    name: "FK_ApplicationInboxRequest_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ApplicationInboxRequest_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ApplicationInboxRequest_Service_FKServiceId",
                    column: x => x.FKServiceId,
                    principalSchema: "Master",
                    principalTable: "Service",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_ApplicationInboxRequest_Status_FKStatusId",
                    column: x => x.FKStatusId,
                    principalSchema: "Lookup",
                    principalTable: "Status",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "Category",
            schema: "EconomicClassification",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                NameAr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                NameEn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                FKClassificationGroupId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Category", x => x.Id);
                table.ForeignKey(
                    name: "FK_Category_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_Category_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_Category_CalssificationGroup_FKClassificationGroupId",
                    column: x => x.FKClassificationGroupId,
                    principalSchema: "EconomicClassification",
                    principalTable: "CalssificationGroup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "EventManager",
            schema: "Services",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKUserProfileId = table.Column<int>(type: "int", nullable: false),
                FKDocumentTypeId = table.Column<int>(type: "int", nullable: false),
                DocumentNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                NameAr = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                FKGanderId = table.Column<int>(type: "int", nullable: false),
                FKNationalityId = table.Column<int>(type: "int", nullable: false),
                PhoneNumber = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                ReplacementPhoneNumber = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                FKEducationLevelId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_EventManager", x => x.Id);
                table.ForeignKey(
                    name: "FK_EventManager_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_EventManager_AspNetUserProfiles_FKUserProfileId",
                    column: x => x.FKUserProfileId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_EventManager_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_EventManager_EnumValue_FKGanderId",
                    column: x => x.FKGanderId,
                    principalSchema: "Setting",
                    principalTable: "EnumValue",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_EventManager_Lookup_FKDocumentTypeId",
                    column: x => x.FKDocumentTypeId,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_EventManager_Lookup_FKEducationLevelId",
                    column: x => x.FKEducationLevelId,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_EventManager_Lookup_FKNationalityId",
                    column: x => x.FKNationalityId,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "Hall",
            schema: "Services",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                NameAr = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                NameEn = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Capacity = table.Column<int>(type: "int", nullable: false),
                TotalArea = table.Column<double>(type: "float", nullable: false),
                RegisterArea = table.Column<double>(type: "float", nullable: false),
                PriceForRentPerDay = table.Column<double>(type: "float", nullable: false),
                IsPriceIncludesProvidedServices = table.Column<bool>(type: "bit", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Hall", x => x.Id);
                table.ForeignKey(
                    name: "FK_Hall_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_Hall_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "LevelOfMmediaCoverage",
            schema: "Services",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                NameAr = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                NameEn = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_LevelOfMmediaCoverage", x => x.Id);
                table.ForeignKey(
                    name: "FK_LevelOfMmediaCoverage_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_LevelOfMmediaCoverage_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "Workshop",
            schema: "Meetings",
            columns: table => new
            {
                Id = table.Column<int>(
                    type: "int",
                    nullable: false,
                    defaultValueSql: "NEXT VALUE FOR [WorkshopSequence]"
                ),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                ApplicationNumber = table.Column<long>(type: "bigint", nullable: false),
                LicenceNumber = table.Column<long>(type: "bigint", nullable: false),
                FKParentRequestId = table.Column<int>(type: "int", nullable: true),
                FKCompanyId = table.Column<int>(type: "int", nullable: false),
                FKServiceId = table.Column<int>(type: "int", nullable: false),
                FKEconomicSectionId = table.Column<int>(type: "int", nullable: false),
                GroupId = table.Column<int>(type: "int", nullable: false),
                FKCategoryId = table.Column<int>(type: "int", nullable: false),
                FKActiveParticipantId = table.Column<int>(type: "int", nullable: true),
                ActiveParticipantName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Description = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                LocalAttendeesNumber = table.Column<int>(type: "int", nullable: false),
                InternationalAttendeesNumber = table.Column<int>(type: "int", nullable: false),
                IssueDateGregorian = table.Column<DateTime>(type: "datetime2", nullable: false),
                IssueDateHijri = table.Column<DateTime>(type: "datetime2", nullable: false),
                DueDateGregorian = table.Column<DateTime>(type: "datetime2", nullable: false),
                DueDateHijri = table.Column<DateTime>(type: "datetime2", nullable: false),
                NameEn = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                NameAr = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                ShortName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                IssueAppointment = table.Column<DateTime>(type: "datetime2", nullable: false),
                DueAppointment = table.Column<DateTime>(type: "datetime2", nullable: false),
                IsGovernmentAgency = table.Column<bool>(type: "bit", nullable: false),
                InsideTheKingdom = table.Column<bool>(type: "bit", nullable: false),
                UnifiedNumber = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                AttachmentUrl = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                FKEventManagerId = table.Column<int>(type: "int", nullable: false),
                FKRegionId = table.Column<int>(type: "int", nullable: false),
                FKCityId = table.Column<int>(type: "int", nullable: false),
                FKLocationCategoryId = table.Column<int>(type: "int", nullable: false),
                FKLocationId = table.Column<int>(type: "int", nullable: false),
                NumberRegions = table.Column<int>(type: "int", nullable: false),
                AmountOfRentedArea = table.Column<int>(type: "int", nullable: false),
                FinancialFeesApproval = table.Column<bool>(type: "bit", nullable: false),
                InformationCorrectApproval = table.Column<bool>(type: "bit", nullable: false),
                ConditionsAndTermsApproval = table.Column<bool>(type: "bit", nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Workshop", x => x.Id);
                table.ForeignKey(
                    name: "FK_Workshop_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_Workshop_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_Workshop_Category_FKCategoryId",
                    column: x => x.FKCategoryId,
                    principalSchema: "EconomicClassification",
                    principalTable: "Category",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_Workshop_Companies_FKCompanyId",
                    column: x => x.FKCompanyId,
                    principalSchema: "Orders",
                    principalTable: "Companies",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_Workshop_EconomicSections_FKEconomicSectionId",
                    column: x => x.FKEconomicSectionId,
                    principalSchema: "EconomicClassification",
                    principalTable: "EconomicSections",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_Workshop_EventManager_FKEventManagerId",
                    column: x => x.FKEventManagerId,
                    principalSchema: "Services",
                    principalTable: "EventManager",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_Workshop_Lookup_FKActiveParticipantId",
                    column: x => x.FKActiveParticipantId,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_Workshop_Lookup_FKCityId",
                    column: x => x.FKCityId,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_Workshop_Lookup_FKLocationCategoryId",
                    column: x => x.FKLocationCategoryId,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_Workshop_Lookup_FKLocationId",
                    column: x => x.FKLocationId,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_Workshop_Lookup_FKRegionId",
                    column: x => x.FKRegionId,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_Workshop_Service_FKServiceId",
                    column: x => x.FKServiceId,
                    principalSchema: "Master",
                    principalTable: "Service",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "HallService",
            schema: "Services",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Price = table.Column<double>(type: "float", nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                FKHallId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_HallService", x => x.Id);
                table.ForeignKey(
                    name: "FK_HallService_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_HallService_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_HallService_Hall_FKHallId",
                    column: x => x.FKHallId,
                    principalSchema: "Services",
                    principalTable: "Hall",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "WorkshopHall",
            schema: "Meetings",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKHallId = table.Column<int>(type: "int", nullable: false),
                FKWorkshopId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_WorkshopHall", x => x.Id);
                table.ForeignKey(
                    name: "FK_WorkshopHall_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_WorkshopHall_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_WorkshopHall_Hall_FKHallId",
                    column: x => x.FKHallId,
                    principalSchema: "Services",
                    principalTable: "Hall",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_WorkshopHall_Workshop_FKWorkshopId",
                    column: x => x.FKWorkshopId,
                    principalSchema: "Meetings",
                    principalTable: "Workshop",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "WorkshopLevelOfMmediaCoverage",
            schema: "Meetings",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKServiceOfMediaCoveragId = table.Column<int>(type: "int", nullable: false),
                FKWorkshopId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_WorkshopLevelOfMmediaCoverage", x => x.Id);
                table.ForeignKey(
                    name: "FK_WorkshopLevelOfMmediaCoverage_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_WorkshopLevelOfMmediaCoverage_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_WorkshopLevelOfMmediaCoverage_LevelOfMmediaCoverage_FKServiceOfMediaCoveragId",
                    column: x => x.FKServiceOfMediaCoveragId,
                    principalSchema: "Services",
                    principalTable: "LevelOfMmediaCoverage",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_WorkshopLevelOfMmediaCoverage_Workshop_FKWorkshopId",
                    column: x => x.FKWorkshopId,
                    principalSchema: "Meetings",
                    principalTable: "Workshop",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateIndex(
            name: "IX_ApplicantDraft_CreationUserId",
            schema: "Services",
            table: "ApplicantDraft",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ApplicantDraft_FKLinkedAccountId",
            schema: "Services",
            table: "ApplicantDraft",
            column: "FKLinkedAccountId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ApplicantDraft_LastUpdateUserId",
            schema: "Services",
            table: "ApplicantDraft",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ApplicationInboxRequest_CreationUserId",
            schema: "Services",
            table: "ApplicationInboxRequest",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ApplicationInboxRequest_FKServiceId",
            schema: "Services",
            table: "ApplicationInboxRequest",
            column: "FKServiceId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ApplicationInboxRequest_FKStatusId",
            schema: "Services",
            table: "ApplicationInboxRequest",
            column: "FKStatusId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ApplicationInboxRequest_LastUpdateUserId",
            schema: "Services",
            table: "ApplicationInboxRequest",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Category_CreationUserId",
            schema: "EconomicClassification",
            table: "Category",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Category_FKClassificationGroupId",
            schema: "EconomicClassification",
            table: "Category",
            column: "FKClassificationGroupId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Category_LastUpdateUserId",
            schema: "EconomicClassification",
            table: "Category",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_EventManager_CreationUserId",
            schema: "Services",
            table: "EventManager",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_EventManager_FKDocumentTypeId",
            schema: "Services",
            table: "EventManager",
            column: "FKDocumentTypeId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_EventManager_FKEducationLevelId",
            schema: "Services",
            table: "EventManager",
            column: "FKEducationLevelId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_EventManager_FKGanderId",
            schema: "Services",
            table: "EventManager",
            column: "FKGanderId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_EventManager_FKNationalityId",
            schema: "Services",
            table: "EventManager",
            column: "FKNationalityId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_EventManager_FKUserProfileId",
            schema: "Services",
            table: "EventManager",
            column: "FKUserProfileId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_EventManager_LastUpdateUserId",
            schema: "Services",
            table: "EventManager",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Hall_CreationUserId",
            schema: "Services",
            table: "Hall",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Hall_LastUpdateUserId",
            schema: "Services",
            table: "Hall",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_HallService_CreationUserId",
            schema: "Services",
            table: "HallService",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_HallService_FKHallId",
            schema: "Services",
            table: "HallService",
            column: "FKHallId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_HallService_LastUpdateUserId",
            schema: "Services",
            table: "HallService",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_LevelOfMmediaCoverage_CreationUserId",
            schema: "Services",
            table: "LevelOfMmediaCoverage",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_LevelOfMmediaCoverage_LastUpdateUserId",
            schema: "Services",
            table: "LevelOfMmediaCoverage",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Workshop_CreationUserId",
            schema: "Meetings",
            table: "Workshop",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Workshop_FKActiveParticipantId",
            schema: "Meetings",
            table: "Workshop",
            column: "FKActiveParticipantId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Workshop_FKCategoryId",
            schema: "Meetings",
            table: "Workshop",
            column: "FKCategoryId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Workshop_FKCityId",
            schema: "Meetings",
            table: "Workshop",
            column: "FKCityId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Workshop_FKCompanyId",
            schema: "Meetings",
            table: "Workshop",
            column: "FKCompanyId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Workshop_FKEconomicSectionId",
            schema: "Meetings",
            table: "Workshop",
            column: "FKEconomicSectionId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Workshop_FKEventManagerId",
            schema: "Meetings",
            table: "Workshop",
            column: "FKEventManagerId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Workshop_FKLocationCategoryId",
            schema: "Meetings",
            table: "Workshop",
            column: "FKLocationCategoryId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Workshop_FKLocationId",
            schema: "Meetings",
            table: "Workshop",
            column: "FKLocationId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Workshop_FKRegionId",
            schema: "Meetings",
            table: "Workshop",
            column: "FKRegionId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Workshop_FKServiceId",
            schema: "Meetings",
            table: "Workshop",
            column: "FKServiceId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Workshop_LastUpdateUserId",
            schema: "Meetings",
            table: "Workshop",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_WorkshopHall_CreationUserId",
            schema: "Meetings",
            table: "WorkshopHall",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_WorkshopHall_FKHallId",
            schema: "Meetings",
            table: "WorkshopHall",
            column: "FKHallId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_WorkshopHall_FKWorkshopId",
            schema: "Meetings",
            table: "WorkshopHall",
            column: "FKWorkshopId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_WorkshopHall_LastUpdateUserId",
            schema: "Meetings",
            table: "WorkshopHall",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_WorkshopLevelOfMmediaCoverage_CreationUserId",
            schema: "Meetings",
            table: "WorkshopLevelOfMmediaCoverage",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_WorkshopLevelOfMmediaCoverage_FKServiceOfMediaCoveragId",
            schema: "Meetings",
            table: "WorkshopLevelOfMmediaCoverage",
            column: "FKServiceOfMediaCoveragId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_WorkshopLevelOfMmediaCoverage_FKWorkshopId",
            schema: "Meetings",
            table: "WorkshopLevelOfMmediaCoverage",
            column: "FKWorkshopId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_WorkshopLevelOfMmediaCoverage_LastUpdateUserId",
            schema: "Meetings",
            table: "WorkshopLevelOfMmediaCoverage",
            column: "LastUpdateUserId"
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "ApplicantDraft", schema: "Services");

        migrationBuilder.DropTable(name: "ApplicationInboxRequest", schema: "Services");

        migrationBuilder.DropTable(name: "HallService", schema: "Services");

        migrationBuilder.DropTable(name: "WorkshopHall", schema: "Meetings");

        migrationBuilder.DropTable(name: "WorkshopLevelOfMmediaCoverage", schema: "Meetings");

        migrationBuilder.DropTable(name: "Hall", schema: "Services");

        migrationBuilder.DropTable(name: "LevelOfMmediaCoverage", schema: "Services");

        migrationBuilder.DropTable(name: "Workshop", schema: "Meetings");

        migrationBuilder.DropTable(name: "Category", schema: "EconomicClassification");

        migrationBuilder.DropTable(name: "EventManager", schema: "Services");

        migrationBuilder.DropSequence(name: "WorkshopSequence");
    }
}
