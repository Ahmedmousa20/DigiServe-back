using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class UpdatePendingChanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ConferenceHall",
                schema: "Meetings");

            migrationBuilder.DropTable(
                name: "ConferenceLevelOfMediaCoverage",
                schema: "Meetings");

            migrationBuilder.DropTable(
                name: "ConferenceModificationHall",
                schema: "Meetings");

            migrationBuilder.DropTable(
                name: "Conference_Modification",
                schema: "Meetings");

            migrationBuilder.DropTable(
                name: "Conference_New",
                schema: "Meetings");

            migrationBuilder.DropSequence(
                name: "ConferenceSequence");

            migrationBuilder.RenameColumn(
                name: "message",
                schema: "Exhibition",
                table: "Commercial",
                newName: "Message");

            migrationBuilder.CreateSequence(
                name: "GatheringSequence");

            migrationBuilder.CreateTable(
                name: "Gathering_New",
                schema: "Meetings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, defaultValueSql: "NEXT VALUE FOR [GatheringSequence]"),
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
                    table.PrimaryKey("PK_Gathering_New", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Gathering_New_AspNetUserProfiles_CreationUserId",
                        column: x => x.CreationUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Gathering_New_AspNetUserProfiles_LastUpdateUserId",
                        column: x => x.LastUpdateUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Gathering_New_CalssificationGroup_FKGroupId",
                        column: x => x.FKGroupId,
                        principalSchema: "EconomicClassification",
                        principalTable: "CalssificationGroup",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Gathering_New_CapabilitiesHeadquarter_FKLocationId",
                        column: x => x.FKLocationId,
                        principalSchema: "Accounts",
                        principalTable: "CapabilitiesHeadquarter",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Gathering_New_Category_FKCategoryId",
                        column: x => x.FKCategoryId,
                        principalSchema: "EconomicClassification",
                        principalTable: "Category",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Gathering_New_EconomicSections_FKEconomicSectionId",
                        column: x => x.FKEconomicSectionId,
                        principalSchema: "EconomicClassification",
                        principalTable: "EconomicSections",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Gathering_New_EnumValue_FKLocationCategoryId",
                        column: x => x.FKLocationCategoryId,
                        principalSchema: "Setting",
                        principalTable: "EnumValue",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Gathering_New_EventManager_FKEventManagerId",
                        column: x => x.FKEventManagerId,
                        principalSchema: "Services",
                        principalTable: "EventManager",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Gathering_New_LinkedAccount_FKLinkedAccountId",
                        column: x => x.FKLinkedAccountId,
                        principalSchema: "Accounts",
                        principalTable: "LinkedAccount",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Gathering_New_Lookup_FKActiveParticipantId",
                        column: x => x.FKActiveParticipantId,
                        principalSchema: "Lookup",
                        principalTable: "Lookup",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Gathering_New_Lookup_FKParticipantTypeId",
                        column: x => x.FKParticipantTypeId,
                        principalSchema: "Lookup",
                        principalTable: "Lookup",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Gathering_New_Lookup_FKRegionId",
                        column: x => x.FKRegionId,
                        principalSchema: "Lookup",
                        principalTable: "Lookup",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Gathering_New_Service_FKServiceId",
                        column: x => x.FKServiceId,
                        principalSchema: "Master",
                        principalTable: "Service",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Gathering_New_SubLookup_FKCityId",
                        column: x => x.FKCityId,
                        principalSchema: "Lookup",
                        principalTable: "SubLookup",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Gathering_Modification",
                schema: "Meetings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FkGatheringId = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_Gathering_Modification", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Gathering_Modification_AspNetUserProfiles_CreationUserId",
                        column: x => x.CreationUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Gathering_Modification_AspNetUserProfiles_LastUpdateUserId",
                        column: x => x.LastUpdateUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Gathering_Modification_CapabilitiesHeadquarter_FKLocationId",
                        column: x => x.FKLocationId,
                        principalSchema: "Accounts",
                        principalTable: "CapabilitiesHeadquarter",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Gathering_Modification_EnumValue_FKLocationCategoryId",
                        column: x => x.FKLocationCategoryId,
                        principalSchema: "Setting",
                        principalTable: "EnumValue",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Gathering_Modification_Gathering_New_FkGatheringId",
                        column: x => x.FkGatheringId,
                        principalSchema: "Meetings",
                        principalTable: "Gathering_New",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Gathering_Modification_Lookup_FKRegionId",
                        column: x => x.FKRegionId,
                        principalSchema: "Lookup",
                        principalTable: "Lookup",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Gathering_Modification_SubLookup_FKCityId",
                        column: x => x.FKCityId,
                        principalSchema: "Lookup",
                        principalTable: "SubLookup",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GatheringHall",
                schema: "Meetings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FKHallId = table.Column<int>(type: "int", nullable: false),
                    FKGatheringId = table.Column<int>(type: "int", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreationUserId = table.Column<int>(type: "int", nullable: true),
                    LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastUpdateUserId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GatheringHall", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GatheringHall_AspNetUserProfiles_CreationUserId",
                        column: x => x.CreationUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_GatheringHall_AspNetUserProfiles_LastUpdateUserId",
                        column: x => x.LastUpdateUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_GatheringHall_Gathering_New_FKGatheringId",
                        column: x => x.FKGatheringId,
                        principalSchema: "Meetings",
                        principalTable: "Gathering_New",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GatheringHall_Hall_FKHallId",
                        column: x => x.FKHallId,
                        principalSchema: "Accounts",
                        principalTable: "Hall",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "GatheringLevelOfMediaCoverage",
                schema: "Meetings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FKServiceOfMediaCoverageId = table.Column<int>(type: "int", nullable: false),
                    FKGatheringId = table.Column<int>(type: "int", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreationUserId = table.Column<int>(type: "int", nullable: true),
                    LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastUpdateUserId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GatheringLevelOfMediaCoverage", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GatheringLevelOfMediaCoverage_AspNetUserProfiles_CreationUserId",
                        column: x => x.CreationUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_GatheringLevelOfMediaCoverage_AspNetUserProfiles_LastUpdateUserId",
                        column: x => x.LastUpdateUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_GatheringLevelOfMediaCoverage_Gathering_New_FKGatheringId",
                        column: x => x.FKGatheringId,
                        principalSchema: "Meetings",
                        principalTable: "Gathering_New",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GatheringLevelOfMediaCoverage_Lookup_FKServiceOfMediaCoverageId",
                        column: x => x.FKServiceOfMediaCoverageId,
                        principalSchema: "Lookup",
                        principalTable: "Lookup",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "GatheringModificationHall",
                schema: "Meetings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FKHallId = table.Column<int>(type: "int", nullable: false),
                    FKGatheringModificationId = table.Column<int>(type: "int", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreationUserId = table.Column<int>(type: "int", nullable: true),
                    LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastUpdateUserId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GatheringModificationHall", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GatheringModificationHall_AspNetUserProfiles_CreationUserId",
                        column: x => x.CreationUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_GatheringModificationHall_AspNetUserProfiles_LastUpdateUserId",
                        column: x => x.LastUpdateUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_GatheringModificationHall_Gathering_Modification_FKGatheringModificationId",
                        column: x => x.FKGatheringModificationId,
                        principalSchema: "Meetings",
                        principalTable: "Gathering_Modification",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GatheringModificationHall_Hall_FKHallId",
                        column: x => x.FKHallId,
                        principalSchema: "Accounts",
                        principalTable: "Hall",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Gathering_Modification_CreationUserId",
                schema: "Meetings",
                table: "Gathering_Modification",
                column: "CreationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Gathering_Modification_FKCityId",
                schema: "Meetings",
                table: "Gathering_Modification",
                column: "FKCityId");

            migrationBuilder.CreateIndex(
                name: "IX_Gathering_Modification_FkGatheringId",
                schema: "Meetings",
                table: "Gathering_Modification",
                column: "FkGatheringId");

            migrationBuilder.CreateIndex(
                name: "IX_Gathering_Modification_FKLocationCategoryId",
                schema: "Meetings",
                table: "Gathering_Modification",
                column: "FKLocationCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Gathering_Modification_FKLocationId",
                schema: "Meetings",
                table: "Gathering_Modification",
                column: "FKLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_Gathering_Modification_FKRegionId",
                schema: "Meetings",
                table: "Gathering_Modification",
                column: "FKRegionId");

            migrationBuilder.CreateIndex(
                name: "IX_Gathering_Modification_LastUpdateUserId",
                schema: "Meetings",
                table: "Gathering_Modification",
                column: "LastUpdateUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Gathering_Modification_RequestNumber",
                schema: "Meetings",
                table: "Gathering_Modification",
                column: "RequestNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Gathering_New_CreationUserId",
                schema: "Meetings",
                table: "Gathering_New",
                column: "CreationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Gathering_New_FKActiveParticipantId",
                schema: "Meetings",
                table: "Gathering_New",
                column: "FKActiveParticipantId");

            migrationBuilder.CreateIndex(
                name: "IX_Gathering_New_FKCategoryId",
                schema: "Meetings",
                table: "Gathering_New",
                column: "FKCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Gathering_New_FKCityId",
                schema: "Meetings",
                table: "Gathering_New",
                column: "FKCityId");

            migrationBuilder.CreateIndex(
                name: "IX_Gathering_New_FKEconomicSectionId",
                schema: "Meetings",
                table: "Gathering_New",
                column: "FKEconomicSectionId");

            migrationBuilder.CreateIndex(
                name: "IX_Gathering_New_FKEventManagerId",
                schema: "Meetings",
                table: "Gathering_New",
                column: "FKEventManagerId");

            migrationBuilder.CreateIndex(
                name: "IX_Gathering_New_FKGroupId",
                schema: "Meetings",
                table: "Gathering_New",
                column: "FKGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_Gathering_New_FKLinkedAccountId",
                schema: "Meetings",
                table: "Gathering_New",
                column: "FKLinkedAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_Gathering_New_FKLocationCategoryId",
                schema: "Meetings",
                table: "Gathering_New",
                column: "FKLocationCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Gathering_New_FKLocationId",
                schema: "Meetings",
                table: "Gathering_New",
                column: "FKLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_Gathering_New_FKParticipantTypeId",
                schema: "Meetings",
                table: "Gathering_New",
                column: "FKParticipantTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Gathering_New_FKRegionId",
                schema: "Meetings",
                table: "Gathering_New",
                column: "FKRegionId");

            migrationBuilder.CreateIndex(
                name: "IX_Gathering_New_FKServiceId",
                schema: "Meetings",
                table: "Gathering_New",
                column: "FKServiceId");

            migrationBuilder.CreateIndex(
                name: "IX_Gathering_New_LastUpdateUserId",
                schema: "Meetings",
                table: "Gathering_New",
                column: "LastUpdateUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Gathering_New_RequestNumber",
                schema: "Meetings",
                table: "Gathering_New",
                column: "RequestNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_GatheringHall_CreationUserId",
                schema: "Meetings",
                table: "GatheringHall",
                column: "CreationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_GatheringHall_FKGatheringId",
                schema: "Meetings",
                table: "GatheringHall",
                column: "FKGatheringId");

            migrationBuilder.CreateIndex(
                name: "IX_GatheringHall_FKHallId",
                schema: "Meetings",
                table: "GatheringHall",
                column: "FKHallId");

            migrationBuilder.CreateIndex(
                name: "IX_GatheringHall_LastUpdateUserId",
                schema: "Meetings",
                table: "GatheringHall",
                column: "LastUpdateUserId");

            migrationBuilder.CreateIndex(
                name: "IX_GatheringLevelOfMediaCoverage_CreationUserId",
                schema: "Meetings",
                table: "GatheringLevelOfMediaCoverage",
                column: "CreationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_GatheringLevelOfMediaCoverage_FKGatheringId",
                schema: "Meetings",
                table: "GatheringLevelOfMediaCoverage",
                column: "FKGatheringId");

            migrationBuilder.CreateIndex(
                name: "IX_GatheringLevelOfMediaCoverage_FKServiceOfMediaCoverageId",
                schema: "Meetings",
                table: "GatheringLevelOfMediaCoverage",
                column: "FKServiceOfMediaCoverageId");

            migrationBuilder.CreateIndex(
                name: "IX_GatheringLevelOfMediaCoverage_LastUpdateUserId",
                schema: "Meetings",
                table: "GatheringLevelOfMediaCoverage",
                column: "LastUpdateUserId");

            migrationBuilder.CreateIndex(
                name: "IX_GatheringModificationHall_CreationUserId",
                schema: "Meetings",
                table: "GatheringModificationHall",
                column: "CreationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_GatheringModificationHall_FKGatheringModificationId",
                schema: "Meetings",
                table: "GatheringModificationHall",
                column: "FKGatheringModificationId");

            migrationBuilder.CreateIndex(
                name: "IX_GatheringModificationHall_FKHallId",
                schema: "Meetings",
                table: "GatheringModificationHall",
                column: "FKHallId");

            migrationBuilder.CreateIndex(
                name: "IX_GatheringModificationHall_LastUpdateUserId",
                schema: "Meetings",
                table: "GatheringModificationHall",
                column: "LastUpdateUserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GatheringHall",
                schema: "Meetings");

            migrationBuilder.DropTable(
                name: "GatheringLevelOfMediaCoverage",
                schema: "Meetings");

            migrationBuilder.DropTable(
                name: "GatheringModificationHall",
                schema: "Meetings");

            migrationBuilder.DropTable(
                name: "Gathering_Modification",
                schema: "Meetings");

            migrationBuilder.DropTable(
                name: "Gathering_New",
                schema: "Meetings");

            migrationBuilder.DropSequence(
                name: "GatheringSequence");

            migrationBuilder.RenameColumn(
                name: "Message",
                schema: "Exhibition",
                table: "Commercial",
                newName: "message");

            migrationBuilder.CreateSequence(
                name: "ConferenceSequence");

            migrationBuilder.CreateTable(
                name: "Conference_New",
                schema: "Meetings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, defaultValueSql: "NEXT VALUE FOR [ConferenceSequence]"),
                    CreationUserId = table.Column<int>(type: "int", nullable: true),
                    FKActiveParticipantId = table.Column<int>(type: "int", nullable: true),
                    FKCategoryId = table.Column<int>(type: "int", nullable: false),
                    FKCityId = table.Column<int>(type: "int", nullable: false),
                    FKEconomicSectionId = table.Column<int>(type: "int", nullable: false),
                    FKEventManagerId = table.Column<int>(type: "int", nullable: false),
                    FKGroupId = table.Column<int>(type: "int", nullable: false),
                    FKLinkedAccountId = table.Column<int>(type: "int", nullable: false),
                    FKLocationCategoryId = table.Column<int>(type: "int", nullable: false),
                    FKLocationId = table.Column<int>(type: "int", nullable: false),
                    FKParticipantTypeId = table.Column<int>(type: "int", nullable: false),
                    FKRegionId = table.Column<int>(type: "int", nullable: false),
                    FKServiceId = table.Column<int>(type: "int", nullable: false),
                    LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                    ActiveParticipantName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AmountOfRentedArea = table.Column<double>(type: "float", nullable: false),
                    AttachmentUrl = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    CommercialActivityName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConditionsAndTermsApproval = table.Column<bool>(type: "bit", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    DueAppointment = table.Column<TimeOnly>(type: "time", nullable: false),
                    DueDateGregorian = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DueDateHijri = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ElectronicPortalApproval = table.Column<bool>(type: "bit", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FinancialFeesApproval = table.Column<bool>(type: "bit", nullable: false),
                    InformationCorrectApproval = table.Column<bool>(type: "bit", nullable: false),
                    InsideTheKingdom = table.Column<bool>(type: "bit", nullable: false),
                    InternationalAttendeesNumber = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsGovernmentAgency = table.Column<bool>(type: "bit", nullable: false),
                    IssueAppointment = table.Column<TimeOnly>(type: "time", nullable: false),
                    IssueDateGregorian = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IssueDateHijri = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LicenceNumber = table.Column<long>(type: "bigint", nullable: false),
                    LocalAttendeesNumber = table.Column<int>(type: "int", nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    NameEn = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    NumberRegions = table.Column<double>(type: "float", nullable: false),
                    OfficialAssigneeName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OwnerName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RequestNumber = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ShortName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    UnifiedNumber = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Conference_New", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Conference_New_AspNetUserProfiles_CreationUserId",
                        column: x => x.CreationUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Conference_New_AspNetUserProfiles_LastUpdateUserId",
                        column: x => x.LastUpdateUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Conference_New_CalssificationGroup_FKGroupId",
                        column: x => x.FKGroupId,
                        principalSchema: "EconomicClassification",
                        principalTable: "CalssificationGroup",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Conference_New_CapabilitiesHeadquarter_FKLocationId",
                        column: x => x.FKLocationId,
                        principalSchema: "Accounts",
                        principalTable: "CapabilitiesHeadquarter",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Conference_New_Category_FKCategoryId",
                        column: x => x.FKCategoryId,
                        principalSchema: "EconomicClassification",
                        principalTable: "Category",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Conference_New_EconomicSections_FKEconomicSectionId",
                        column: x => x.FKEconomicSectionId,
                        principalSchema: "EconomicClassification",
                        principalTable: "EconomicSections",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Conference_New_EnumValue_FKLocationCategoryId",
                        column: x => x.FKLocationCategoryId,
                        principalSchema: "Setting",
                        principalTable: "EnumValue",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Conference_New_EventManager_FKEventManagerId",
                        column: x => x.FKEventManagerId,
                        principalSchema: "Services",
                        principalTable: "EventManager",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Conference_New_LinkedAccount_FKLinkedAccountId",
                        column: x => x.FKLinkedAccountId,
                        principalSchema: "Accounts",
                        principalTable: "LinkedAccount",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Conference_New_Lookup_FKActiveParticipantId",
                        column: x => x.FKActiveParticipantId,
                        principalSchema: "Lookup",
                        principalTable: "Lookup",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Conference_New_Lookup_FKParticipantTypeId",
                        column: x => x.FKParticipantTypeId,
                        principalSchema: "Lookup",
                        principalTable: "Lookup",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Conference_New_Lookup_FKRegionId",
                        column: x => x.FKRegionId,
                        principalSchema: "Lookup",
                        principalTable: "Lookup",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Conference_New_Service_FKServiceId",
                        column: x => x.FKServiceId,
                        principalSchema: "Master",
                        principalTable: "Service",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Conference_New_SubLookup_FKCityId",
                        column: x => x.FKCityId,
                        principalSchema: "Lookup",
                        principalTable: "SubLookup",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Conference_Modification",
                schema: "Meetings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreationUserId = table.Column<int>(type: "int", nullable: true),
                    FKCityId = table.Column<int>(type: "int", nullable: true),
                    FkConferenceId = table.Column<int>(type: "int", nullable: false),
                    FKLocationCategoryId = table.Column<int>(type: "int", nullable: true),
                    FKLocationId = table.Column<int>(type: "int", nullable: true),
                    FKRegionId = table.Column<int>(type: "int", nullable: true),
                    LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                    AmountOfRentedArea = table.Column<double>(type: "float", nullable: true),
                    BookingAttachmentDocId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConditionsAndTermsApproval = table.Column<bool>(type: "bit", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DueAppointment = table.Column<TimeOnly>(type: "time", nullable: true),
                    DueDateGregorian = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DueDateHijri = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EditReason = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    FinancialFeesApproval = table.Column<bool>(type: "bit", nullable: false),
                    GeneralEventPlanDocId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InformationCorrectApproval = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDateChanged = table.Column<bool>(type: "bit", nullable: false),
                    IsPlaceChanged = table.Column<bool>(type: "bit", nullable: false),
                    IssueAppointment = table.Column<TimeOnly>(type: "time", nullable: true),
                    IssueDateGregorian = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IssueDateHijri = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NameAr = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    NameEn = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    NumberRegions = table.Column<double>(type: "float", nullable: true),
                    RequestNumber = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ShortName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Conference_Modification", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Conference_Modification_AspNetUserProfiles_CreationUserId",
                        column: x => x.CreationUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Conference_Modification_AspNetUserProfiles_LastUpdateUserId",
                        column: x => x.LastUpdateUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Conference_Modification_CapabilitiesHeadquarter_FKLocationId",
                        column: x => x.FKLocationId,
                        principalSchema: "Accounts",
                        principalTable: "CapabilitiesHeadquarter",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Conference_Modification_Conference_New_FkConferenceId",
                        column: x => x.FkConferenceId,
                        principalSchema: "Meetings",
                        principalTable: "Conference_New",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Conference_Modification_EnumValue_FKLocationCategoryId",
                        column: x => x.FKLocationCategoryId,
                        principalSchema: "Setting",
                        principalTable: "EnumValue",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Conference_Modification_Lookup_FKRegionId",
                        column: x => x.FKRegionId,
                        principalSchema: "Lookup",
                        principalTable: "Lookup",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Conference_Modification_SubLookup_FKCityId",
                        column: x => x.FKCityId,
                        principalSchema: "Lookup",
                        principalTable: "SubLookup",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ConferenceHall",
                schema: "Meetings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreationUserId = table.Column<int>(type: "int", nullable: true),
                    FKConferenceId = table.Column<int>(type: "int", nullable: false),
                    FKHallId = table.Column<int>(type: "int", nullable: false),
                    LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConferenceHall", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConferenceHall_AspNetUserProfiles_CreationUserId",
                        column: x => x.CreationUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ConferenceHall_AspNetUserProfiles_LastUpdateUserId",
                        column: x => x.LastUpdateUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ConferenceHall_Conference_New_FKConferenceId",
                        column: x => x.FKConferenceId,
                        principalSchema: "Meetings",
                        principalTable: "Conference_New",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ConferenceHall_Hall_FKHallId",
                        column: x => x.FKHallId,
                        principalSchema: "Accounts",
                        principalTable: "Hall",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ConferenceLevelOfMediaCoverage",
                schema: "Meetings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreationUserId = table.Column<int>(type: "int", nullable: true),
                    FKConferenceId = table.Column<int>(type: "int", nullable: false),
                    FKServiceOfMediaCoveragId = table.Column<int>(type: "int", nullable: false),
                    LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConferenceLevelOfMediaCoverage", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConferenceLevelOfMediaCoverage_AspNetUserProfiles_CreationUserId",
                        column: x => x.CreationUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ConferenceLevelOfMediaCoverage_AspNetUserProfiles_LastUpdateUserId",
                        column: x => x.LastUpdateUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ConferenceLevelOfMediaCoverage_Conference_New_FKConferenceId",
                        column: x => x.FKConferenceId,
                        principalSchema: "Meetings",
                        principalTable: "Conference_New",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ConferenceLevelOfMediaCoverage_Lookup_FKServiceOfMediaCoveragId",
                        column: x => x.FKServiceOfMediaCoveragId,
                        principalSchema: "Lookup",
                        principalTable: "Lookup",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ConferenceModificationHall",
                schema: "Meetings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreationUserId = table.Column<int>(type: "int", nullable: true),
                    FKConferenceModificationId = table.Column<int>(type: "int", nullable: false),
                    FKHallId = table.Column<int>(type: "int", nullable: false),
                    LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConferenceModificationHall", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConferenceModificationHall_AspNetUserProfiles_CreationUserId",
                        column: x => x.CreationUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ConferenceModificationHall_AspNetUserProfiles_LastUpdateUserId",
                        column: x => x.LastUpdateUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ConferenceModificationHall_Conference_Modification_FKConferenceModificationId",
                        column: x => x.FKConferenceModificationId,
                        principalSchema: "Meetings",
                        principalTable: "Conference_Modification",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ConferenceModificationHall_Hall_FKHallId",
                        column: x => x.FKHallId,
                        principalSchema: "Accounts",
                        principalTable: "Hall",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Conference_Modification_CreationUserId",
                schema: "Meetings",
                table: "Conference_Modification",
                column: "CreationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Conference_Modification_FKCityId",
                schema: "Meetings",
                table: "Conference_Modification",
                column: "FKCityId");

            migrationBuilder.CreateIndex(
                name: "IX_Conference_Modification_FkConferenceId",
                schema: "Meetings",
                table: "Conference_Modification",
                column: "FkConferenceId");

            migrationBuilder.CreateIndex(
                name: "IX_Conference_Modification_FKLocationCategoryId",
                schema: "Meetings",
                table: "Conference_Modification",
                column: "FKLocationCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Conference_Modification_FKLocationId",
                schema: "Meetings",
                table: "Conference_Modification",
                column: "FKLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_Conference_Modification_FKRegionId",
                schema: "Meetings",
                table: "Conference_Modification",
                column: "FKRegionId");

            migrationBuilder.CreateIndex(
                name: "IX_Conference_Modification_LastUpdateUserId",
                schema: "Meetings",
                table: "Conference_Modification",
                column: "LastUpdateUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Conference_Modification_RequestNumber",
                schema: "Meetings",
                table: "Conference_Modification",
                column: "RequestNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Conference_New_CreationUserId",
                schema: "Meetings",
                table: "Conference_New",
                column: "CreationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Conference_New_FKActiveParticipantId",
                schema: "Meetings",
                table: "Conference_New",
                column: "FKActiveParticipantId");

            migrationBuilder.CreateIndex(
                name: "IX_Conference_New_FKCategoryId",
                schema: "Meetings",
                table: "Conference_New",
                column: "FKCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Conference_New_FKCityId",
                schema: "Meetings",
                table: "Conference_New",
                column: "FKCityId");

            migrationBuilder.CreateIndex(
                name: "IX_Conference_New_FKEconomicSectionId",
                schema: "Meetings",
                table: "Conference_New",
                column: "FKEconomicSectionId");

            migrationBuilder.CreateIndex(
                name: "IX_Conference_New_FKEventManagerId",
                schema: "Meetings",
                table: "Conference_New",
                column: "FKEventManagerId");

            migrationBuilder.CreateIndex(
                name: "IX_Conference_New_FKGroupId",
                schema: "Meetings",
                table: "Conference_New",
                column: "FKGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_Conference_New_FKLinkedAccountId",
                schema: "Meetings",
                table: "Conference_New",
                column: "FKLinkedAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_Conference_New_FKLocationCategoryId",
                schema: "Meetings",
                table: "Conference_New",
                column: "FKLocationCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Conference_New_FKLocationId",
                schema: "Meetings",
                table: "Conference_New",
                column: "FKLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_Conference_New_FKParticipantTypeId",
                schema: "Meetings",
                table: "Conference_New",
                column: "FKParticipantTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Conference_New_FKRegionId",
                schema: "Meetings",
                table: "Conference_New",
                column: "FKRegionId");

            migrationBuilder.CreateIndex(
                name: "IX_Conference_New_FKServiceId",
                schema: "Meetings",
                table: "Conference_New",
                column: "FKServiceId");

            migrationBuilder.CreateIndex(
                name: "IX_Conference_New_LastUpdateUserId",
                schema: "Meetings",
                table: "Conference_New",
                column: "LastUpdateUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Conference_New_RequestNumber",
                schema: "Meetings",
                table: "Conference_New",
                column: "RequestNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ConferenceHall_CreationUserId",
                schema: "Meetings",
                table: "ConferenceHall",
                column: "CreationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ConferenceHall_FKConferenceId",
                schema: "Meetings",
                table: "ConferenceHall",
                column: "FKConferenceId");

            migrationBuilder.CreateIndex(
                name: "IX_ConferenceHall_FKHallId",
                schema: "Meetings",
                table: "ConferenceHall",
                column: "FKHallId");

            migrationBuilder.CreateIndex(
                name: "IX_ConferenceHall_LastUpdateUserId",
                schema: "Meetings",
                table: "ConferenceHall",
                column: "LastUpdateUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ConferenceLevelOfMediaCoverage_CreationUserId",
                schema: "Meetings",
                table: "ConferenceLevelOfMediaCoverage",
                column: "CreationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ConferenceLevelOfMediaCoverage_FKConferenceId",
                schema: "Meetings",
                table: "ConferenceLevelOfMediaCoverage",
                column: "FKConferenceId");

            migrationBuilder.CreateIndex(
                name: "IX_ConferenceLevelOfMediaCoverage_FKServiceOfMediaCoveragId",
                schema: "Meetings",
                table: "ConferenceLevelOfMediaCoverage",
                column: "FKServiceOfMediaCoveragId");

            migrationBuilder.CreateIndex(
                name: "IX_ConferenceLevelOfMediaCoverage_LastUpdateUserId",
                schema: "Meetings",
                table: "ConferenceLevelOfMediaCoverage",
                column: "LastUpdateUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ConferenceModificationHall_CreationUserId",
                schema: "Meetings",
                table: "ConferenceModificationHall",
                column: "CreationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ConferenceModificationHall_FKConferenceModificationId",
                schema: "Meetings",
                table: "ConferenceModificationHall",
                column: "FKConferenceModificationId");

            migrationBuilder.CreateIndex(
                name: "IX_ConferenceModificationHall_FKHallId",
                schema: "Meetings",
                table: "ConferenceModificationHall",
                column: "FKHallId");

            migrationBuilder.CreateIndex(
                name: "IX_ConferenceModificationHall_LastUpdateUserId",
                schema: "Meetings",
                table: "ConferenceModificationHall",
                column: "LastUpdateUserId");
        }
    }
}
