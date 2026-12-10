using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class summitModificationTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ConcourseCommercialModification",
                schema: "Summit",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FKConcourseCommercialId = table.Column<int>(type: "int", nullable: false),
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
                    IsLocationCategoryPermenant = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConcourseCommercialModification", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConcourseCommercialModification_AspNetUserProfiles_CreationUserId",
                        column: x => x.CreationUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ConcourseCommercialModification_AspNetUserProfiles_LastUpdateUserId",
                        column: x => x.LastUpdateUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ConcourseCommercialModification_CapabilitiesHeadquarter_FKLocationId",
                        column: x => x.FKLocationId,
                        principalSchema: "Accounts",
                        principalTable: "CapabilitiesHeadquarter",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ConcourseCommercialModification_ConcourseCommercial_New_FKConcourseCommercialId",
                        column: x => x.FKConcourseCommercialId,
                        principalSchema: "Summit",
                        principalTable: "ConcourseCommercial_New",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ConcourseCommercialModification_EnumValue_FKLocationCategoryId",
                        column: x => x.FKLocationCategoryId,
                        principalSchema: "Setting",
                        principalTable: "EnumValue",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ConcourseCommercialModification_Lookup_FKRegionId",
                        column: x => x.FKRegionId,
                        principalSchema: "Lookup",
                        principalTable: "Lookup",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ConcourseCommercialModification_Service_FKServiceId",
                        column: x => x.FKServiceId,
                        principalSchema: "Master",
                        principalTable: "Service",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ConcourseCommercialModification_SubLookup_FKCityId",
                        column: x => x.FKCityId,
                        principalSchema: "Lookup",
                        principalTable: "SubLookup",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ConcourseConsumptiveModification",
                schema: "Summit",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IssueDateGregorian = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DueDateGregorian = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IssueDateHijri = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DueDateHijri = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FKConcourseConsumptiveId = table.Column<int>(type: "int", nullable: false),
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
                    IsLocationCategoryPermenant = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConcourseConsumptiveModification", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConcourseConsumptiveModification_AspNetUserProfiles_CreationUserId",
                        column: x => x.CreationUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ConcourseConsumptiveModification_AspNetUserProfiles_LastUpdateUserId",
                        column: x => x.LastUpdateUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ConcourseConsumptiveModification_CapabilitiesHeadquarter_FKLocationId",
                        column: x => x.FKLocationId,
                        principalSchema: "Accounts",
                        principalTable: "CapabilitiesHeadquarter",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ConcourseConsumptiveModification_ConcourseConsumptive_New_FKConcourseConsumptiveId",
                        column: x => x.FKConcourseConsumptiveId,
                        principalSchema: "Summit",
                        principalTable: "ConcourseConsumptive_New",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ConcourseConsumptiveModification_EnumValue_FKLocationCategoryId",
                        column: x => x.FKLocationCategoryId,
                        principalSchema: "Setting",
                        principalTable: "EnumValue",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ConcourseConsumptiveModification_Lookup_FKRegionId",
                        column: x => x.FKRegionId,
                        principalSchema: "Lookup",
                        principalTable: "Lookup",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ConcourseConsumptiveModification_Service_FKServiceId",
                        column: x => x.FKServiceId,
                        principalSchema: "Master",
                        principalTable: "Service",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ConcourseConsumptiveModification_SubLookup_FKCityId",
                        column: x => x.FKCityId,
                        principalSchema: "Lookup",
                        principalTable: "SubLookup",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ConferenceModification",
                schema: "Summit",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FKConferenceId = table.Column<int>(type: "int", nullable: false),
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
                    IsLocationCategoryPermenant = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConferenceModification", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConferenceModification_AspNetUserProfiles_CreationUserId",
                        column: x => x.CreationUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ConferenceModification_AspNetUserProfiles_LastUpdateUserId",
                        column: x => x.LastUpdateUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ConferenceModification_CapabilitiesHeadquarter_FKLocationId",
                        column: x => x.FKLocationId,
                        principalSchema: "Accounts",
                        principalTable: "CapabilitiesHeadquarter",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ConferenceModification_Conference_New_FKConferenceId",
                        column: x => x.FKConferenceId,
                        principalSchema: "Summit",
                        principalTable: "Conference_New",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ConferenceModification_EnumValue_FKLocationCategoryId",
                        column: x => x.FKLocationCategoryId,
                        principalSchema: "Setting",
                        principalTable: "EnumValue",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ConferenceModification_Lookup_FKRegionId",
                        column: x => x.FKRegionId,
                        principalSchema: "Lookup",
                        principalTable: "Lookup",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ConferenceModification_Service_FKServiceId",
                        column: x => x.FKServiceId,
                        principalSchema: "Master",
                        principalTable: "Service",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ConferenceModification_SubLookup_FKCityId",
                        column: x => x.FKCityId,
                        principalSchema: "Lookup",
                        principalTable: "SubLookup",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ForumModification",
                schema: "Summit",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FKForumId = table.Column<int>(type: "int", nullable: false),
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
                    IsLocationCategoryPermenant = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ForumModification", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ForumModification_AspNetUserProfiles_CreationUserId",
                        column: x => x.CreationUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ForumModification_AspNetUserProfiles_LastUpdateUserId",
                        column: x => x.LastUpdateUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ForumModification_CapabilitiesHeadquarter_FKLocationId",
                        column: x => x.FKLocationId,
                        principalSchema: "Accounts",
                        principalTable: "CapabilitiesHeadquarter",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ForumModification_EnumValue_FKLocationCategoryId",
                        column: x => x.FKLocationCategoryId,
                        principalSchema: "Setting",
                        principalTable: "EnumValue",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ForumModification_Forum_New_FKForumId",
                        column: x => x.FKForumId,
                        principalSchema: "Summit",
                        principalTable: "Forum_New",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ForumModification_Lookup_FKRegionId",
                        column: x => x.FKRegionId,
                        principalSchema: "Lookup",
                        principalTable: "Lookup",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ForumModification_Service_FKServiceId",
                        column: x => x.FKServiceId,
                        principalSchema: "Master",
                        principalTable: "Service",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ForumModification_SubLookup_FKCityId",
                        column: x => x.FKCityId,
                        principalSchema: "Lookup",
                        principalTable: "SubLookup",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SeminarModification",
                schema: "Summit",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FKSeminarId = table.Column<int>(type: "int", nullable: false),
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
                    IsLocationCategoryPermenant = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SeminarModification", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SeminarModification_AspNetUserProfiles_CreationUserId",
                        column: x => x.CreationUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SeminarModification_AspNetUserProfiles_LastUpdateUserId",
                        column: x => x.LastUpdateUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SeminarModification_CapabilitiesHeadquarter_FKLocationId",
                        column: x => x.FKLocationId,
                        principalSchema: "Accounts",
                        principalTable: "CapabilitiesHeadquarter",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SeminarModification_EnumValue_FKLocationCategoryId",
                        column: x => x.FKLocationCategoryId,
                        principalSchema: "Setting",
                        principalTable: "EnumValue",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SeminarModification_Lookup_FKRegionId",
                        column: x => x.FKRegionId,
                        principalSchema: "Lookup",
                        principalTable: "Lookup",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SeminarModification_Seminar_New_FKSeminarId",
                        column: x => x.FKSeminarId,
                        principalSchema: "Summit",
                        principalTable: "Seminar_New",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SeminarModification_Service_FKServiceId",
                        column: x => x.FKServiceId,
                        principalSchema: "Master",
                        principalTable: "Service",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SeminarModification_SubLookup_FKCityId",
                        column: x => x.FKCityId,
                        principalSchema: "Lookup",
                        principalTable: "SubLookup",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ConcourseCommercialModificationHall",
                schema: "Summit",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ConcourseCommercialModificationId = table.Column<int>(type: "int", nullable: false),
                    FKHallId = table.Column<int>(type: "int", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreationUserId = table.Column<int>(type: "int", nullable: true),
                    LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastUpdateUserId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConcourseCommercialModificationHall", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConcourseCommercialModificationHall_AspNetUserProfiles_CreationUserId",
                        column: x => x.CreationUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ConcourseCommercialModificationHall_AspNetUserProfiles_LastUpdateUserId",
                        column: x => x.LastUpdateUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ConcourseCommercialModificationHall_ConcourseCommercialModification_ConcourseCommercialModificationId",
                        column: x => x.ConcourseCommercialModificationId,
                        principalSchema: "Summit",
                        principalTable: "ConcourseCommercialModification",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ConcourseCommercialModificationHall_Hall_FKHallId",
                        column: x => x.FKHallId,
                        principalSchema: "Accounts",
                        principalTable: "Hall",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ConcourseConsumptiveModificationHall",
                schema: "Summit",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ConcourseConsumptiveModificationId = table.Column<int>(type: "int", nullable: false),
                    FKHallId = table.Column<int>(type: "int", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreationUserId = table.Column<int>(type: "int", nullable: true),
                    LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastUpdateUserId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConcourseConsumptiveModificationHall", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConcourseConsumptiveModificationHall_AspNetUserProfiles_CreationUserId",
                        column: x => x.CreationUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ConcourseConsumptiveModificationHall_AspNetUserProfiles_LastUpdateUserId",
                        column: x => x.LastUpdateUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ConcourseConsumptiveModificationHall_ConcourseConsumptiveModification_ConcourseConsumptiveModificationId",
                        column: x => x.ConcourseConsumptiveModificationId,
                        principalSchema: "Summit",
                        principalTable: "ConcourseConsumptiveModification",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ConcourseConsumptiveModificationHall_Hall_FKHallId",
                        column: x => x.FKHallId,
                        principalSchema: "Accounts",
                        principalTable: "Hall",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ConferenceModificationHall",
                schema: "Summit",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ConferenceModificationId = table.Column<int>(type: "int", nullable: false),
                    FKHallId = table.Column<int>(type: "int", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreationUserId = table.Column<int>(type: "int", nullable: true),
                    LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastUpdateUserId = table.Column<int>(type: "int", nullable: true)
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
                        name: "FK_ConferenceModificationHall_ConferenceModification_ConferenceModificationId",
                        column: x => x.ConferenceModificationId,
                        principalSchema: "Summit",
                        principalTable: "ConferenceModification",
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

            migrationBuilder.CreateTable(
                name: "ForumModificationHall",
                schema: "Summit",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ForumModificationId = table.Column<int>(type: "int", nullable: false),
                    FKHallId = table.Column<int>(type: "int", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreationUserId = table.Column<int>(type: "int", nullable: true),
                    LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastUpdateUserId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ForumModificationHall", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ForumModificationHall_AspNetUserProfiles_CreationUserId",
                        column: x => x.CreationUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ForumModificationHall_AspNetUserProfiles_LastUpdateUserId",
                        column: x => x.LastUpdateUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ForumModificationHall_ForumModification_ForumModificationId",
                        column: x => x.ForumModificationId,
                        principalSchema: "Summit",
                        principalTable: "ForumModification",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ForumModificationHall_Hall_FKHallId",
                        column: x => x.FKHallId,
                        principalSchema: "Accounts",
                        principalTable: "Hall",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SeminarModificationHall",
                schema: "Summit",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SeminarModificationId = table.Column<int>(type: "int", nullable: false),
                    FKHallId = table.Column<int>(type: "int", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreationUserId = table.Column<int>(type: "int", nullable: true),
                    LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastUpdateUserId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SeminarModificationHall", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SeminarModificationHall_AspNetUserProfiles_CreationUserId",
                        column: x => x.CreationUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SeminarModificationHall_AspNetUserProfiles_LastUpdateUserId",
                        column: x => x.LastUpdateUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SeminarModificationHall_Hall_FKHallId",
                        column: x => x.FKHallId,
                        principalSchema: "Accounts",
                        principalTable: "Hall",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SeminarModificationHall_SeminarModification_SeminarModificationId",
                        column: x => x.SeminarModificationId,
                        principalSchema: "Summit",
                        principalTable: "SeminarModification",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ConcourseCommercialModification_CreationUserId",
                schema: "Summit",
                table: "ConcourseCommercialModification",
                column: "CreationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ConcourseCommercialModification_FKCityId",
                schema: "Summit",
                table: "ConcourseCommercialModification",
                column: "FKCityId");

            migrationBuilder.CreateIndex(
                name: "IX_ConcourseCommercialModification_FKConcourseCommercialId",
                schema: "Summit",
                table: "ConcourseCommercialModification",
                column: "FKConcourseCommercialId");

            migrationBuilder.CreateIndex(
                name: "IX_ConcourseCommercialModification_FKLocationCategoryId",
                schema: "Summit",
                table: "ConcourseCommercialModification",
                column: "FKLocationCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_ConcourseCommercialModification_FKLocationId",
                schema: "Summit",
                table: "ConcourseCommercialModification",
                column: "FKLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_ConcourseCommercialModification_FKRegionId",
                schema: "Summit",
                table: "ConcourseCommercialModification",
                column: "FKRegionId");

            migrationBuilder.CreateIndex(
                name: "IX_ConcourseCommercialModification_FKServiceId",
                schema: "Summit",
                table: "ConcourseCommercialModification",
                column: "FKServiceId");

            migrationBuilder.CreateIndex(
                name: "IX_ConcourseCommercialModification_LastUpdateUserId",
                schema: "Summit",
                table: "ConcourseCommercialModification",
                column: "LastUpdateUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ConcourseCommercialModificationHall_ConcourseCommercialModificationId",
                schema: "Summit",
                table: "ConcourseCommercialModificationHall",
                column: "ConcourseCommercialModificationId");

            migrationBuilder.CreateIndex(
                name: "IX_ConcourseCommercialModificationHall_CreationUserId",
                schema: "Summit",
                table: "ConcourseCommercialModificationHall",
                column: "CreationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ConcourseCommercialModificationHall_FKHallId",
                schema: "Summit",
                table: "ConcourseCommercialModificationHall",
                column: "FKHallId");

            migrationBuilder.CreateIndex(
                name: "IX_ConcourseCommercialModificationHall_LastUpdateUserId",
                schema: "Summit",
                table: "ConcourseCommercialModificationHall",
                column: "LastUpdateUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ConcourseConsumptiveModification_CreationUserId",
                schema: "Summit",
                table: "ConcourseConsumptiveModification",
                column: "CreationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ConcourseConsumptiveModification_FKCityId",
                schema: "Summit",
                table: "ConcourseConsumptiveModification",
                column: "FKCityId");

            migrationBuilder.CreateIndex(
                name: "IX_ConcourseConsumptiveModification_FKConcourseConsumptiveId",
                schema: "Summit",
                table: "ConcourseConsumptiveModification",
                column: "FKConcourseConsumptiveId");

            migrationBuilder.CreateIndex(
                name: "IX_ConcourseConsumptiveModification_FKLocationCategoryId",
                schema: "Summit",
                table: "ConcourseConsumptiveModification",
                column: "FKLocationCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_ConcourseConsumptiveModification_FKLocationId",
                schema: "Summit",
                table: "ConcourseConsumptiveModification",
                column: "FKLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_ConcourseConsumptiveModification_FKRegionId",
                schema: "Summit",
                table: "ConcourseConsumptiveModification",
                column: "FKRegionId");

            migrationBuilder.CreateIndex(
                name: "IX_ConcourseConsumptiveModification_FKServiceId",
                schema: "Summit",
                table: "ConcourseConsumptiveModification",
                column: "FKServiceId");

            migrationBuilder.CreateIndex(
                name: "IX_ConcourseConsumptiveModification_LastUpdateUserId",
                schema: "Summit",
                table: "ConcourseConsumptiveModification",
                column: "LastUpdateUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ConcourseConsumptiveModificationHall_ConcourseConsumptiveModificationId",
                schema: "Summit",
                table: "ConcourseConsumptiveModificationHall",
                column: "ConcourseConsumptiveModificationId");

            migrationBuilder.CreateIndex(
                name: "IX_ConcourseConsumptiveModificationHall_CreationUserId",
                schema: "Summit",
                table: "ConcourseConsumptiveModificationHall",
                column: "CreationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ConcourseConsumptiveModificationHall_FKHallId",
                schema: "Summit",
                table: "ConcourseConsumptiveModificationHall",
                column: "FKHallId");

            migrationBuilder.CreateIndex(
                name: "IX_ConcourseConsumptiveModificationHall_LastUpdateUserId",
                schema: "Summit",
                table: "ConcourseConsumptiveModificationHall",
                column: "LastUpdateUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ConferenceModification_CreationUserId",
                schema: "Summit",
                table: "ConferenceModification",
                column: "CreationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ConferenceModification_FKCityId",
                schema: "Summit",
                table: "ConferenceModification",
                column: "FKCityId");

            migrationBuilder.CreateIndex(
                name: "IX_ConferenceModification_FKConferenceId",
                schema: "Summit",
                table: "ConferenceModification",
                column: "FKConferenceId");

            migrationBuilder.CreateIndex(
                name: "IX_ConferenceModification_FKLocationCategoryId",
                schema: "Summit",
                table: "ConferenceModification",
                column: "FKLocationCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_ConferenceModification_FKLocationId",
                schema: "Summit",
                table: "ConferenceModification",
                column: "FKLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_ConferenceModification_FKRegionId",
                schema: "Summit",
                table: "ConferenceModification",
                column: "FKRegionId");

            migrationBuilder.CreateIndex(
                name: "IX_ConferenceModification_FKServiceId",
                schema: "Summit",
                table: "ConferenceModification",
                column: "FKServiceId");

            migrationBuilder.CreateIndex(
                name: "IX_ConferenceModification_LastUpdateUserId",
                schema: "Summit",
                table: "ConferenceModification",
                column: "LastUpdateUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ConferenceModificationHall_ConferenceModificationId",
                schema: "Summit",
                table: "ConferenceModificationHall",
                column: "ConferenceModificationId");

            migrationBuilder.CreateIndex(
                name: "IX_ConferenceModificationHall_CreationUserId",
                schema: "Summit",
                table: "ConferenceModificationHall",
                column: "CreationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ConferenceModificationHall_FKHallId",
                schema: "Summit",
                table: "ConferenceModificationHall",
                column: "FKHallId");

            migrationBuilder.CreateIndex(
                name: "IX_ConferenceModificationHall_LastUpdateUserId",
                schema: "Summit",
                table: "ConferenceModificationHall",
                column: "LastUpdateUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ForumModification_CreationUserId",
                schema: "Summit",
                table: "ForumModification",
                column: "CreationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ForumModification_FKCityId",
                schema: "Summit",
                table: "ForumModification",
                column: "FKCityId");

            migrationBuilder.CreateIndex(
                name: "IX_ForumModification_FKForumId",
                schema: "Summit",
                table: "ForumModification",
                column: "FKForumId");

            migrationBuilder.CreateIndex(
                name: "IX_ForumModification_FKLocationCategoryId",
                schema: "Summit",
                table: "ForumModification",
                column: "FKLocationCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_ForumModification_FKLocationId",
                schema: "Summit",
                table: "ForumModification",
                column: "FKLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_ForumModification_FKRegionId",
                schema: "Summit",
                table: "ForumModification",
                column: "FKRegionId");

            migrationBuilder.CreateIndex(
                name: "IX_ForumModification_FKServiceId",
                schema: "Summit",
                table: "ForumModification",
                column: "FKServiceId");

            migrationBuilder.CreateIndex(
                name: "IX_ForumModification_LastUpdateUserId",
                schema: "Summit",
                table: "ForumModification",
                column: "LastUpdateUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ForumModificationHall_CreationUserId",
                schema: "Summit",
                table: "ForumModificationHall",
                column: "CreationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ForumModificationHall_FKHallId",
                schema: "Summit",
                table: "ForumModificationHall",
                column: "FKHallId");

            migrationBuilder.CreateIndex(
                name: "IX_ForumModificationHall_ForumModificationId",
                schema: "Summit",
                table: "ForumModificationHall",
                column: "ForumModificationId");

            migrationBuilder.CreateIndex(
                name: "IX_ForumModificationHall_LastUpdateUserId",
                schema: "Summit",
                table: "ForumModificationHall",
                column: "LastUpdateUserId");

            migrationBuilder.CreateIndex(
                name: "IX_SeminarModification_CreationUserId",
                schema: "Summit",
                table: "SeminarModification",
                column: "CreationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_SeminarModification_FKCityId",
                schema: "Summit",
                table: "SeminarModification",
                column: "FKCityId");

            migrationBuilder.CreateIndex(
                name: "IX_SeminarModification_FKLocationCategoryId",
                schema: "Summit",
                table: "SeminarModification",
                column: "FKLocationCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_SeminarModification_FKLocationId",
                schema: "Summit",
                table: "SeminarModification",
                column: "FKLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_SeminarModification_FKRegionId",
                schema: "Summit",
                table: "SeminarModification",
                column: "FKRegionId");

            migrationBuilder.CreateIndex(
                name: "IX_SeminarModification_FKSeminarId",
                schema: "Summit",
                table: "SeminarModification",
                column: "FKSeminarId");

            migrationBuilder.CreateIndex(
                name: "IX_SeminarModification_FKServiceId",
                schema: "Summit",
                table: "SeminarModification",
                column: "FKServiceId");

            migrationBuilder.CreateIndex(
                name: "IX_SeminarModification_LastUpdateUserId",
                schema: "Summit",
                table: "SeminarModification",
                column: "LastUpdateUserId");

            migrationBuilder.CreateIndex(
                name: "IX_SeminarModificationHall_CreationUserId",
                schema: "Summit",
                table: "SeminarModificationHall",
                column: "CreationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_SeminarModificationHall_FKHallId",
                schema: "Summit",
                table: "SeminarModificationHall",
                column: "FKHallId");

            migrationBuilder.CreateIndex(
                name: "IX_SeminarModificationHall_LastUpdateUserId",
                schema: "Summit",
                table: "SeminarModificationHall",
                column: "LastUpdateUserId");

            migrationBuilder.CreateIndex(
                name: "IX_SeminarModificationHall_SeminarModificationId",
                schema: "Summit",
                table: "SeminarModificationHall",
                column: "SeminarModificationId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ConcourseCommercialModificationHall",
                schema: "Summit");

            migrationBuilder.DropTable(
                name: "ConcourseConsumptiveModificationHall",
                schema: "Summit");

            migrationBuilder.DropTable(
                name: "ConferenceModificationHall",
                schema: "Summit");

            migrationBuilder.DropTable(
                name: "ForumModificationHall",
                schema: "Summit");

            migrationBuilder.DropTable(
                name: "SeminarModificationHall",
                schema: "Summit");

            migrationBuilder.DropTable(
                name: "ConcourseCommercialModification",
                schema: "Summit");

            migrationBuilder.DropTable(
                name: "ConcourseConsumptiveModification",
                schema: "Summit");

            migrationBuilder.DropTable(
                name: "ConferenceModification",
                schema: "Summit");

            migrationBuilder.DropTable(
                name: "ForumModification",
                schema: "Summit");

            migrationBuilder.DropTable(
                name: "SeminarModification",
                schema: "Summit");
        }
    }
}
