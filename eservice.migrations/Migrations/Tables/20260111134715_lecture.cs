using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class lecture : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "Service");

            migrationBuilder.CreateSequence(
                name: "LectureSequence");

            migrationBuilder.CreateTable(
                name: "Lecture_New",
                schema: "Meetings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, defaultValueSql: "NEXT VALUE FOR [LectureSequence]"),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreationUserId = table.Column<int>(type: "int", nullable: true),
                    LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                    RequestNumber = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LicenceNumber = table.Column<long>(type: "bigint", nullable: false),
                    FKLinkedAccountId = table.Column<int>(type: "int", nullable: false),
                    FKServiceId = table.Column<int>(type: "int", nullable: false),
                    FKEconomicSectionId = table.Column<int>(type: "int", nullable: false),
                    FKGroupId = table.Column<int>(type: "int", nullable: false),
                    FKCategoryId = table.Column<int>(type: "int", nullable: false),
                    FKActiveParticipantId = table.Column<int>(type: "int", nullable: true),
                    FKParticipantTypeId = table.Column<int>(type: "int", nullable: false),
                    ActiveParticipantName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    LocalAttendeesNumber = table.Column<int>(type: "int", nullable: false),
                    InternationalAttendeesNumber = table.Column<int>(type: "int", nullable: false),
                    IssueDateGregorian = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DueDateGregorian = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IssueDateHijri = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DueDateHijri = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NameEn = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    ShortName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    IssueAppointment = table.Column<TimeOnly>(type: "time", nullable: false),
                    DueAppointment = table.Column<TimeOnly>(type: "time", nullable: false),
                    IsGovernmentAgency = table.Column<bool>(type: "bit", nullable: false),
                    InsideTheKingdom = table.Column<bool>(type: "bit", nullable: false),
                    OwnerName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CommercialActivityName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OfficialAssigneeName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UnifiedNumber = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    AttachmentUrl = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    FKEventManagerId = table.Column<int>(type: "int", nullable: false),
                    FKRegionId = table.Column<int>(type: "int", nullable: false),
                    FKCityId = table.Column<int>(type: "int", nullable: false),
                    FKLocationCategoryId = table.Column<int>(type: "int", nullable: false),
                    FKLocationId = table.Column<int>(type: "int", nullable: false),
                    NumberRegions = table.Column<double>(type: "float", nullable: false),
                    AmountOfRentedArea = table.Column<double>(type: "float", nullable: false),
                    FinancialFeesApproval = table.Column<bool>(type: "bit", nullable: false),
                    InformationCorrectApproval = table.Column<bool>(type: "bit", nullable: false),
                    ConditionsAndTermsApproval = table.Column<bool>(type: "bit", nullable: false),
                    ElectronicPortalApproval = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Lecture_New", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Lecture_New_AspNetUserProfiles_CreationUserId",
                        column: x => x.CreationUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Lecture_New_AspNetUserProfiles_LastUpdateUserId",
                        column: x => x.LastUpdateUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Lecture_New_CalssificationGroup_FKGroupId",
                        column: x => x.FKGroupId,
                        principalSchema: "EconomicClassification",
                        principalTable: "CalssificationGroup",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Lecture_New_CapabilitiesHeadquarter_FKLocationId",
                        column: x => x.FKLocationId,
                        principalSchema: "Accounts",
                        principalTable: "CapabilitiesHeadquarter",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Lecture_New_Category_FKCategoryId",
                        column: x => x.FKCategoryId,
                        principalSchema: "EconomicClassification",
                        principalTable: "Category",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Lecture_New_EconomicSections_FKEconomicSectionId",
                        column: x => x.FKEconomicSectionId,
                        principalSchema: "EconomicClassification",
                        principalTable: "EconomicSections",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Lecture_New_EnumValue_FKLocationCategoryId",
                        column: x => x.FKLocationCategoryId,
                        principalSchema: "Setting",
                        principalTable: "EnumValue",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Lecture_New_EventManager_FKEventManagerId",
                        column: x => x.FKEventManagerId,
                        principalSchema: "Services",
                        principalTable: "EventManager",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Lecture_New_LinkedAccount_FKLinkedAccountId",
                        column: x => x.FKLinkedAccountId,
                        principalSchema: "Accounts",
                        principalTable: "LinkedAccount",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Lecture_New_Lookup_FKActiveParticipantId",
                        column: x => x.FKActiveParticipantId,
                        principalSchema: "Lookup",
                        principalTable: "Lookup",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Lecture_New_Lookup_FKParticipantTypeId",
                        column: x => x.FKParticipantTypeId,
                        principalSchema: "Lookup",
                        principalTable: "Lookup",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Lecture_New_Lookup_FKRegionId",
                        column: x => x.FKRegionId,
                        principalSchema: "Lookup",
                        principalTable: "Lookup",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Lecture_New_Service_FKServiceId",
                        column: x => x.FKServiceId,
                        principalSchema: "Master",
                        principalTable: "Service",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Lecture_New_SubLookup_FKCityId",
                        column: x => x.FKCityId,
                        principalSchema: "Lookup",
                        principalTable: "SubLookup",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ExternalSpeaker",
                schema: "Service",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LectureId = table.Column<int>(type: "int", nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    NameEn = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    CountryCodeNumber = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    NationalityId = table.Column<int>(type: "int", nullable: false),
                    LookupId = table.Column<int>(type: "int", nullable: false),
                    CountryId = table.Column<int>(type: "int", nullable: false),
                    SpeakerDocumentNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    HasSpeaker = table.Column<bool>(type: "bit", nullable: false),
                    SpeakerPhoneNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreationUserId = table.Column<int>(type: "int", nullable: true),
                    LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastUpdateUserId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExternalSpeaker", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ExternalSpeaker_AspNetUserProfiles_CreationUserId",
                        column: x => x.CreationUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ExternalSpeaker_AspNetUserProfiles_LastUpdateUserId",
                        column: x => x.LastUpdateUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ExternalSpeaker_Country_CountryId",
                        column: x => x.CountryId,
                        principalSchema: "Lookup",
                        principalTable: "Country",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ExternalSpeaker_Lecture_New_LectureId",
                        column: x => x.LectureId,
                        principalSchema: "Meetings",
                        principalTable: "Lecture_New",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ExternalSpeaker_Lookup_LookupId",
                        column: x => x.LookupId,
                        principalSchema: "Lookup",
                        principalTable: "Lookup",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ExternalSpeaker_Nationality_NationalityId",
                        column: x => x.NationalityId,
                        principalSchema: "Lookup",
                        principalTable: "Nationality",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Lecture_Modification",
                schema: "Meetings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FkLectureId = table.Column<int>(type: "int", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreationUserId = table.Column<int>(type: "int", nullable: true),
                    LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                    RequestNumber = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    FKRegionId = table.Column<int>(type: "int", nullable: true),
                    FKCityId = table.Column<int>(type: "int", nullable: true),
                    FKLocationCategoryId = table.Column<int>(type: "int", nullable: true),
                    FKLocationId = table.Column<int>(type: "int", nullable: true),
                    NumberRegions = table.Column<double>(type: "float", nullable: true),
                    AmountOfRentedArea = table.Column<double>(type: "float", nullable: true),
                    IssueDateGregorian = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DueDateGregorian = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IssueDateHijri = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DueDateHijri = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NameEn = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    ShortName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    EditReason = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    IssueAppointment = table.Column<TimeOnly>(type: "time", nullable: true),
                    DueAppointment = table.Column<TimeOnly>(type: "time", nullable: true),
                    BookingAttachmentDocId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GeneralEventPlanDocId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDateChanged = table.Column<bool>(type: "bit", nullable: false),
                    IsPlaceChanged = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    ConditionsAndTermsApproval = table.Column<bool>(type: "bit", nullable: false),
                    FinancialFeesApproval = table.Column<bool>(type: "bit", nullable: false),
                    InformationCorrectApproval = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Lecture_Modification", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Lecture_Modification_AspNetUserProfiles_CreationUserId",
                        column: x => x.CreationUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Lecture_Modification_AspNetUserProfiles_LastUpdateUserId",
                        column: x => x.LastUpdateUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Lecture_Modification_CapabilitiesHeadquarter_FKLocationId",
                        column: x => x.FKLocationId,
                        principalSchema: "Accounts",
                        principalTable: "CapabilitiesHeadquarter",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Lecture_Modification_EnumValue_FKLocationCategoryId",
                        column: x => x.FKLocationCategoryId,
                        principalSchema: "Setting",
                        principalTable: "EnumValue",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Lecture_Modification_Lecture_New_FkLectureId",
                        column: x => x.FkLectureId,
                        principalSchema: "Meetings",
                        principalTable: "Lecture_New",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Lecture_Modification_Lookup_FKRegionId",
                        column: x => x.FKRegionId,
                        principalSchema: "Lookup",
                        principalTable: "Lookup",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Lecture_Modification_SubLookup_FKCityId",
                        column: x => x.FKCityId,
                        principalSchema: "Lookup",
                        principalTable: "SubLookup",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LectureHall",
                schema: "Meetings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FKHallId = table.Column<int>(type: "int", nullable: false),
                    FKLectureId = table.Column<int>(type: "int", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreationUserId = table.Column<int>(type: "int", nullable: true),
                    LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastUpdateUserId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LectureHall", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LectureHall_AspNetUserProfiles_CreationUserId",
                        column: x => x.CreationUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_LectureHall_AspNetUserProfiles_LastUpdateUserId",
                        column: x => x.LastUpdateUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_LectureHall_Hall_FKHallId",
                        column: x => x.FKHallId,
                        principalSchema: "Accounts",
                        principalTable: "Hall",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LectureHall_Lecture_New_FKLectureId",
                        column: x => x.FKLectureId,
                        principalSchema: "Meetings",
                        principalTable: "Lecture_New",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LectureLevelOfMediaCoverage",
                schema: "Meetings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FKServiceOfMediaCoveragId = table.Column<int>(type: "int", nullable: false),
                    FKLectureId = table.Column<int>(type: "int", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreationUserId = table.Column<int>(type: "int", nullable: true),
                    LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastUpdateUserId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LectureLevelOfMediaCoverage", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LectureLevelOfMediaCoverage_AspNetUserProfiles_CreationUserId",
                        column: x => x.CreationUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_LectureLevelOfMediaCoverage_AspNetUserProfiles_LastUpdateUserId",
                        column: x => x.LastUpdateUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_LectureLevelOfMediaCoverage_Lecture_New_FKLectureId",
                        column: x => x.FKLectureId,
                        principalSchema: "Meetings",
                        principalTable: "Lecture_New",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LectureLevelOfMediaCoverage_Lookup_FKServiceOfMediaCoveragId",
                        column: x => x.FKServiceOfMediaCoveragId,
                        principalSchema: "Lookup",
                        principalTable: "Lookup",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LectureModificationHall",
                schema: "Meetings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FKHallId = table.Column<int>(type: "int", nullable: false),
                    FKLectureModificationId = table.Column<int>(type: "int", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreationUserId = table.Column<int>(type: "int", nullable: true),
                    LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastUpdateUserId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LectureModificationHall", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LectureModificationHall_AspNetUserProfiles_CreationUserId",
                        column: x => x.CreationUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_LectureModificationHall_AspNetUserProfiles_LastUpdateUserId",
                        column: x => x.LastUpdateUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_LectureModificationHall_Hall_FKHallId",
                        column: x => x.FKHallId,
                        principalSchema: "Accounts",
                        principalTable: "Hall",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LectureModificationHall_Lecture_Modification_FKLectureModificationId",
                        column: x => x.FKLectureModificationId,
                        principalSchema: "Meetings",
                        principalTable: "Lecture_Modification",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ExternalSpeaker_CountryId",
                schema: "Service",
                table: "ExternalSpeaker",
                column: "CountryId");

            migrationBuilder.CreateIndex(
                name: "IX_ExternalSpeaker_CreationUserId",
                schema: "Service",
                table: "ExternalSpeaker",
                column: "CreationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ExternalSpeaker_LastUpdateUserId",
                schema: "Service",
                table: "ExternalSpeaker",
                column: "LastUpdateUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ExternalSpeaker_LectureId",
                schema: "Service",
                table: "ExternalSpeaker",
                column: "LectureId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ExternalSpeaker_LookupId",
                schema: "Service",
                table: "ExternalSpeaker",
                column: "LookupId");

            migrationBuilder.CreateIndex(
                name: "IX_ExternalSpeaker_NationalityId",
                schema: "Service",
                table: "ExternalSpeaker",
                column: "NationalityId");

            migrationBuilder.CreateIndex(
                name: "IX_Lecture_Modification_CreationUserId",
                schema: "Meetings",
                table: "Lecture_Modification",
                column: "CreationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Lecture_Modification_FKCityId",
                schema: "Meetings",
                table: "Lecture_Modification",
                column: "FKCityId");

            migrationBuilder.CreateIndex(
                name: "IX_Lecture_Modification_FkLectureId",
                schema: "Meetings",
                table: "Lecture_Modification",
                column: "FkLectureId");

            migrationBuilder.CreateIndex(
                name: "IX_Lecture_Modification_FKLocationCategoryId",
                schema: "Meetings",
                table: "Lecture_Modification",
                column: "FKLocationCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Lecture_Modification_FKLocationId",
                schema: "Meetings",
                table: "Lecture_Modification",
                column: "FKLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_Lecture_Modification_FKRegionId",
                schema: "Meetings",
                table: "Lecture_Modification",
                column: "FKRegionId");

            migrationBuilder.CreateIndex(
                name: "IX_Lecture_Modification_LastUpdateUserId",
                schema: "Meetings",
                table: "Lecture_Modification",
                column: "LastUpdateUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Lecture_Modification_RequestNumber",
                schema: "Meetings",
                table: "Lecture_Modification",
                column: "RequestNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Lecture_New_CreationUserId",
                schema: "Meetings",
                table: "Lecture_New",
                column: "CreationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Lecture_New_FKActiveParticipantId",
                schema: "Meetings",
                table: "Lecture_New",
                column: "FKActiveParticipantId");

            migrationBuilder.CreateIndex(
                name: "IX_Lecture_New_FKCategoryId",
                schema: "Meetings",
                table: "Lecture_New",
                column: "FKCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Lecture_New_FKCityId",
                schema: "Meetings",
                table: "Lecture_New",
                column: "FKCityId");

            migrationBuilder.CreateIndex(
                name: "IX_Lecture_New_FKEconomicSectionId",
                schema: "Meetings",
                table: "Lecture_New",
                column: "FKEconomicSectionId");

            migrationBuilder.CreateIndex(
                name: "IX_Lecture_New_FKEventManagerId",
                schema: "Meetings",
                table: "Lecture_New",
                column: "FKEventManagerId");

            migrationBuilder.CreateIndex(
                name: "IX_Lecture_New_FKGroupId",
                schema: "Meetings",
                table: "Lecture_New",
                column: "FKGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_Lecture_New_FKLinkedAccountId",
                schema: "Meetings",
                table: "Lecture_New",
                column: "FKLinkedAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_Lecture_New_FKLocationCategoryId",
                schema: "Meetings",
                table: "Lecture_New",
                column: "FKLocationCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Lecture_New_FKLocationId",
                schema: "Meetings",
                table: "Lecture_New",
                column: "FKLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_Lecture_New_FKParticipantTypeId",
                schema: "Meetings",
                table: "Lecture_New",
                column: "FKParticipantTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Lecture_New_FKRegionId",
                schema: "Meetings",
                table: "Lecture_New",
                column: "FKRegionId");

            migrationBuilder.CreateIndex(
                name: "IX_Lecture_New_FKServiceId",
                schema: "Meetings",
                table: "Lecture_New",
                column: "FKServiceId");

            migrationBuilder.CreateIndex(
                name: "IX_Lecture_New_LastUpdateUserId",
                schema: "Meetings",
                table: "Lecture_New",
                column: "LastUpdateUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Lecture_New_RequestNumber",
                schema: "Meetings",
                table: "Lecture_New",
                column: "RequestNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LectureHall_CreationUserId",
                schema: "Meetings",
                table: "LectureHall",
                column: "CreationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_LectureHall_FKHallId",
                schema: "Meetings",
                table: "LectureHall",
                column: "FKHallId");

            migrationBuilder.CreateIndex(
                name: "IX_LectureHall_FKLectureId",
                schema: "Meetings",
                table: "LectureHall",
                column: "FKLectureId");

            migrationBuilder.CreateIndex(
                name: "IX_LectureHall_LastUpdateUserId",
                schema: "Meetings",
                table: "LectureHall",
                column: "LastUpdateUserId");

            migrationBuilder.CreateIndex(
                name: "IX_LectureLevelOfMediaCoverage_CreationUserId",
                schema: "Meetings",
                table: "LectureLevelOfMediaCoverage",
                column: "CreationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_LectureLevelOfMediaCoverage_FKLectureId",
                schema: "Meetings",
                table: "LectureLevelOfMediaCoverage",
                column: "FKLectureId");

            migrationBuilder.CreateIndex(
                name: "IX_LectureLevelOfMediaCoverage_FKServiceOfMediaCoveragId",
                schema: "Meetings",
                table: "LectureLevelOfMediaCoverage",
                column: "FKServiceOfMediaCoveragId");

            migrationBuilder.CreateIndex(
                name: "IX_LectureLevelOfMediaCoverage_LastUpdateUserId",
                schema: "Meetings",
                table: "LectureLevelOfMediaCoverage",
                column: "LastUpdateUserId");

            migrationBuilder.CreateIndex(
                name: "IX_LectureModificationHall_CreationUserId",
                schema: "Meetings",
                table: "LectureModificationHall",
                column: "CreationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_LectureModificationHall_FKHallId",
                schema: "Meetings",
                table: "LectureModificationHall",
                column: "FKHallId");

            migrationBuilder.CreateIndex(
                name: "IX_LectureModificationHall_FKLectureModificationId",
                schema: "Meetings",
                table: "LectureModificationHall",
                column: "FKLectureModificationId");

            migrationBuilder.CreateIndex(
                name: "IX_LectureModificationHall_LastUpdateUserId",
                schema: "Meetings",
                table: "LectureModificationHall",
                column: "LastUpdateUserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ExternalSpeaker",
                schema: "Service");

            migrationBuilder.DropTable(
                name: "LectureHall",
                schema: "Meetings");

            migrationBuilder.DropTable(
                name: "LectureLevelOfMediaCoverage",
                schema: "Meetings");

            migrationBuilder.DropTable(
                name: "LectureModificationHall",
                schema: "Meetings");

            migrationBuilder.DropTable(
                name: "Lecture_Modification",
                schema: "Meetings");

            migrationBuilder.DropTable(
                name: "Lecture_New",
                schema: "Meetings");

            migrationBuilder.DropSequence(
                name: "LectureSequence");
        }
    }
}
