using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class Internship_modifications_tables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Message",
                schema: "Exhibition",
                table: "Commercial",
                newName: "message");

            migrationBuilder.CreateSequence(
                name: "InternshipSequence");

            migrationBuilder.CreateTable(
                name: "Internship_New",
                schema: "Meetings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, defaultValueSql: "NEXT VALUE FOR [InternshipSequence]"),
                    FKInternshipTypeId = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_Internship_New", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Internship_New_AspNetUserProfiles_CreationUserId",
                        column: x => x.CreationUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Internship_New_AspNetUserProfiles_LastUpdateUserId",
                        column: x => x.LastUpdateUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Internship_New_CalssificationGroup_FKGroupId",
                        column: x => x.FKGroupId,
                        principalSchema: "EconomicClassification",
                        principalTable: "CalssificationGroup",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Internship_New_CapabilitiesHeadquarter_FKLocationId",
                        column: x => x.FKLocationId,
                        principalSchema: "Accounts",
                        principalTable: "CapabilitiesHeadquarter",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Internship_New_Category_FKCategoryId",
                        column: x => x.FKCategoryId,
                        principalSchema: "EconomicClassification",
                        principalTable: "Category",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Internship_New_EconomicSections_FKEconomicSectionId",
                        column: x => x.FKEconomicSectionId,
                        principalSchema: "EconomicClassification",
                        principalTable: "EconomicSections",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Internship_New_EnumValue_FKLocationCategoryId",
                        column: x => x.FKLocationCategoryId,
                        principalSchema: "Setting",
                        principalTable: "EnumValue",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Internship_New_EventManager_FKEventManagerId",
                        column: x => x.FKEventManagerId,
                        principalSchema: "Services",
                        principalTable: "EventManager",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Internship_New_LinkedAccount_FKLinkedAccountId",
                        column: x => x.FKLinkedAccountId,
                        principalSchema: "Accounts",
                        principalTable: "LinkedAccount",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Internship_New_Lookup_FKActiveParticipantId",
                        column: x => x.FKActiveParticipantId,
                        principalSchema: "Lookup",
                        principalTable: "Lookup",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Internship_New_Lookup_FKInternshipTypeId",
                        column: x => x.FKInternshipTypeId,
                        principalSchema: "Lookup",
                        principalTable: "Lookup",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Internship_New_Lookup_FKParticipantTypeId",
                        column: x => x.FKParticipantTypeId,
                        principalSchema: "Lookup",
                        principalTable: "Lookup",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Internship_New_Lookup_FKRegionId",
                        column: x => x.FKRegionId,
                        principalSchema: "Lookup",
                        principalTable: "Lookup",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Internship_New_Service_FKServiceId",
                        column: x => x.FKServiceId,
                        principalSchema: "Master",
                        principalTable: "Service",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Internship_New_SubLookup_FKCityId",
                        column: x => x.FKCityId,
                        principalSchema: "Lookup",
                        principalTable: "SubLookup",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Internship_Modification",
                schema: "Meetings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FkInternshipId = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_Internship_Modification", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Internship_Modification_AspNetUserProfiles_CreationUserId",
                        column: x => x.CreationUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Internship_Modification_AspNetUserProfiles_LastUpdateUserId",
                        column: x => x.LastUpdateUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Internship_Modification_CapabilitiesHeadquarter_FKLocationId",
                        column: x => x.FKLocationId,
                        principalSchema: "Accounts",
                        principalTable: "CapabilitiesHeadquarter",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Internship_Modification_EnumValue_FKLocationCategoryId",
                        column: x => x.FKLocationCategoryId,
                        principalSchema: "Setting",
                        principalTable: "EnumValue",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Internship_Modification_Internship_New_FkInternshipId",
                        column: x => x.FkInternshipId,
                        principalSchema: "Meetings",
                        principalTable: "Internship_New",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Internship_Modification_Lookup_FKRegionId",
                        column: x => x.FKRegionId,
                        principalSchema: "Lookup",
                        principalTable: "Lookup",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Internship_Modification_SubLookup_FKCityId",
                        column: x => x.FKCityId,
                        principalSchema: "Lookup",
                        principalTable: "SubLookup",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "InternshipHall",
                schema: "Meetings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FKHallId = table.Column<int>(type: "int", nullable: false),
                    FKInternshipId = table.Column<int>(type: "int", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreationUserId = table.Column<int>(type: "int", nullable: true),
                    LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastUpdateUserId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InternshipHall", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InternshipHall_AspNetUserProfiles_CreationUserId",
                        column: x => x.CreationUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_InternshipHall_AspNetUserProfiles_LastUpdateUserId",
                        column: x => x.LastUpdateUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_InternshipHall_Hall_FKHallId",
                        column: x => x.FKHallId,
                        principalSchema: "Accounts",
                        principalTable: "Hall",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_InternshipHall_Internship_New_FKInternshipId",
                        column: x => x.FKInternshipId,
                        principalSchema: "Meetings",
                        principalTable: "Internship_New",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "InternshipLevelOfMediaCoverage",
                schema: "Meetings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FKServiceOfMediaCoveragId = table.Column<int>(type: "int", nullable: false),
                    FKInternshipId = table.Column<int>(type: "int", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreationUserId = table.Column<int>(type: "int", nullable: true),
                    LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastUpdateUserId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InternshipLevelOfMediaCoverage", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InternshipLevelOfMediaCoverage_AspNetUserProfiles_CreationUserId",
                        column: x => x.CreationUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_InternshipLevelOfMediaCoverage_AspNetUserProfiles_LastUpdateUserId",
                        column: x => x.LastUpdateUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_InternshipLevelOfMediaCoverage_Internship_New_FKInternshipId",
                        column: x => x.FKInternshipId,
                        principalSchema: "Meetings",
                        principalTable: "Internship_New",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_InternshipLevelOfMediaCoverage_Lookup_FKServiceOfMediaCoveragId",
                        column: x => x.FKServiceOfMediaCoveragId,
                        principalSchema: "Lookup",
                        principalTable: "Lookup",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "InternshipModificationHall",
                schema: "Meetings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FKHallId = table.Column<int>(type: "int", nullable: false),
                    FKInternshipModificationId = table.Column<int>(type: "int", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreationUserId = table.Column<int>(type: "int", nullable: true),
                    LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastUpdateUserId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InternshipModificationHall", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InternshipModificationHall_AspNetUserProfiles_CreationUserId",
                        column: x => x.CreationUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_InternshipModificationHall_AspNetUserProfiles_LastUpdateUserId",
                        column: x => x.LastUpdateUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_InternshipModificationHall_Hall_FKHallId",
                        column: x => x.FKHallId,
                        principalSchema: "Accounts",
                        principalTable: "Hall",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_InternshipModificationHall_Internship_Modification_FKInternshipModificationId",
                        column: x => x.FKInternshipModificationId,
                        principalSchema: "Meetings",
                        principalTable: "Internship_Modification",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Internship_Modification_CreationUserId",
                schema: "Meetings",
                table: "Internship_Modification",
                column: "CreationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Internship_Modification_FKCityId",
                schema: "Meetings",
                table: "Internship_Modification",
                column: "FKCityId");

            migrationBuilder.CreateIndex(
                name: "IX_Internship_Modification_FkInternshipId",
                schema: "Meetings",
                table: "Internship_Modification",
                column: "FkInternshipId");

            migrationBuilder.CreateIndex(
                name: "IX_Internship_Modification_FKLocationCategoryId",
                schema: "Meetings",
                table: "Internship_Modification",
                column: "FKLocationCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Internship_Modification_FKLocationId",
                schema: "Meetings",
                table: "Internship_Modification",
                column: "FKLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_Internship_Modification_FKRegionId",
                schema: "Meetings",
                table: "Internship_Modification",
                column: "FKRegionId");

            migrationBuilder.CreateIndex(
                name: "IX_Internship_Modification_LastUpdateUserId",
                schema: "Meetings",
                table: "Internship_Modification",
                column: "LastUpdateUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Internship_Modification_RequestNumber",
                schema: "Meetings",
                table: "Internship_Modification",
                column: "RequestNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Internship_New_CreationUserId",
                schema: "Meetings",
                table: "Internship_New",
                column: "CreationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Internship_New_FKActiveParticipantId",
                schema: "Meetings",
                table: "Internship_New",
                column: "FKActiveParticipantId");

            migrationBuilder.CreateIndex(
                name: "IX_Internship_New_FKCategoryId",
                schema: "Meetings",
                table: "Internship_New",
                column: "FKCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Internship_New_FKCityId",
                schema: "Meetings",
                table: "Internship_New",
                column: "FKCityId");

            migrationBuilder.CreateIndex(
                name: "IX_Internship_New_FKEconomicSectionId",
                schema: "Meetings",
                table: "Internship_New",
                column: "FKEconomicSectionId");

            migrationBuilder.CreateIndex(
                name: "IX_Internship_New_FKEventManagerId",
                schema: "Meetings",
                table: "Internship_New",
                column: "FKEventManagerId");

            migrationBuilder.CreateIndex(
                name: "IX_Internship_New_FKGroupId",
                schema: "Meetings",
                table: "Internship_New",
                column: "FKGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_Internship_New_FKInternshipTypeId",
                schema: "Meetings",
                table: "Internship_New",
                column: "FKInternshipTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Internship_New_FKLinkedAccountId",
                schema: "Meetings",
                table: "Internship_New",
                column: "FKLinkedAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_Internship_New_FKLocationCategoryId",
                schema: "Meetings",
                table: "Internship_New",
                column: "FKLocationCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Internship_New_FKLocationId",
                schema: "Meetings",
                table: "Internship_New",
                column: "FKLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_Internship_New_FKParticipantTypeId",
                schema: "Meetings",
                table: "Internship_New",
                column: "FKParticipantTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Internship_New_FKRegionId",
                schema: "Meetings",
                table: "Internship_New",
                column: "FKRegionId");

            migrationBuilder.CreateIndex(
                name: "IX_Internship_New_FKServiceId",
                schema: "Meetings",
                table: "Internship_New",
                column: "FKServiceId");

            migrationBuilder.CreateIndex(
                name: "IX_Internship_New_LastUpdateUserId",
                schema: "Meetings",
                table: "Internship_New",
                column: "LastUpdateUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Internship_New_RequestNumber",
                schema: "Meetings",
                table: "Internship_New",
                column: "RequestNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_InternshipHall_CreationUserId",
                schema: "Meetings",
                table: "InternshipHall",
                column: "CreationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_InternshipHall_FKHallId",
                schema: "Meetings",
                table: "InternshipHall",
                column: "FKHallId");

            migrationBuilder.CreateIndex(
                name: "IX_InternshipHall_FKInternshipId",
                schema: "Meetings",
                table: "InternshipHall",
                column: "FKInternshipId");

            migrationBuilder.CreateIndex(
                name: "IX_InternshipHall_LastUpdateUserId",
                schema: "Meetings",
                table: "InternshipHall",
                column: "LastUpdateUserId");

            migrationBuilder.CreateIndex(
                name: "IX_InternshipLevelOfMediaCoverage_CreationUserId",
                schema: "Meetings",
                table: "InternshipLevelOfMediaCoverage",
                column: "CreationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_InternshipLevelOfMediaCoverage_FKInternshipId",
                schema: "Meetings",
                table: "InternshipLevelOfMediaCoverage",
                column: "FKInternshipId");

            migrationBuilder.CreateIndex(
                name: "IX_InternshipLevelOfMediaCoverage_FKServiceOfMediaCoveragId",
                schema: "Meetings",
                table: "InternshipLevelOfMediaCoverage",
                column: "FKServiceOfMediaCoveragId");

            migrationBuilder.CreateIndex(
                name: "IX_InternshipLevelOfMediaCoverage_LastUpdateUserId",
                schema: "Meetings",
                table: "InternshipLevelOfMediaCoverage",
                column: "LastUpdateUserId");

            migrationBuilder.CreateIndex(
                name: "IX_InternshipModificationHall_CreationUserId",
                schema: "Meetings",
                table: "InternshipModificationHall",
                column: "CreationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_InternshipModificationHall_FKHallId",
                schema: "Meetings",
                table: "InternshipModificationHall",
                column: "FKHallId");

            migrationBuilder.CreateIndex(
                name: "IX_InternshipModificationHall_FKInternshipModificationId",
                schema: "Meetings",
                table: "InternshipModificationHall",
                column: "FKInternshipModificationId");

            migrationBuilder.CreateIndex(
                name: "IX_InternshipModificationHall_LastUpdateUserId",
                schema: "Meetings",
                table: "InternshipModificationHall",
                column: "LastUpdateUserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "InternshipHall",
                schema: "Meetings");

            migrationBuilder.DropTable(
                name: "InternshipLevelOfMediaCoverage",
                schema: "Meetings");

            migrationBuilder.DropTable(
                name: "InternshipModificationHall",
                schema: "Meetings");

            migrationBuilder.DropTable(
                name: "Internship_Modification",
                schema: "Meetings");

            migrationBuilder.DropTable(
                name: "Internship_New",
                schema: "Meetings");

            migrationBuilder.DropSequence(
                name: "InternshipSequence");

            migrationBuilder.RenameColumn(
                name: "message",
                schema: "Exhibition",
                table: "Commercial",
                newName: "Message");
        }
    }
}
