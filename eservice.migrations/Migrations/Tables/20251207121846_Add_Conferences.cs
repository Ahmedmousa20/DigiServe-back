using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables;

/// <inheritdoc />
public partial class Add_Conferences : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateSequence(name: "ConferenceSequence");

        migrationBuilder.AddColumn<int>(
            name: "ConferenceId",
            schema: "Meetings",
            table: "WorkshopLevelOfMediaCoverage",
            type: "int",
            nullable: true
        );

        migrationBuilder.AddColumn<int>(
            name: "ConferenceId",
            schema: "Meetings",
            table: "WorkshopHall",
            type: "int",
            nullable: true
        );

        migrationBuilder.AddColumn<int>(
            name: "FKParticipantTypeId",
            schema: "Meetings",
            table: "Workshop_New",
            type: "int",
            nullable: false,
            defaultValue: 0
        );

        migrationBuilder.CreateTable(
            name: "Conference_New",
            schema: "Meetings",
            columns: table => new
            {
                Id = table.Column<int>(
                    type: "int",
                    nullable: false,
                    defaultValueSql: "NEXT VALUE FOR [ConferenceSequence]"
                ),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                ApplicationNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                ProcessInstanceId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                RequestNumber = table.Column<string>(type: "nvarchar(450)", nullable: false),
                LicenceNumber = table.Column<long>(type: "bigint", nullable: false),
                FKParentRequestId = table.Column<int>(type: "int", nullable: true),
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
                NameEn = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                NameAr = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                ShortName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                IssueAppointment = table.Column<DateTime>(type: "datetime2", nullable: false),
                DueAppointment = table.Column<DateTime>(type: "datetime2", nullable: false),
                IsGovernmentAgency = table.Column<bool>(type: "bit", nullable: false),
                InsideTheKingdom = table.Column<bool>(type: "bit", nullable: false),
                OwnerName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                CommercialActivityName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                OfficialAssigneeName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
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
                IsActive = table.Column<bool>(type: "bit", nullable: false),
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
                    name: "FK_Conference_New_CalssificationGroup_FKGroupId",
                    column: x => x.FKGroupId,
                    principalSchema: "EconomicClassification",
                    principalTable: "CalssificationGroup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_Conference_New_CapabilitiesHeadquarter_FKLocationId",
                    column: x => x.FKLocationId,
                    principalSchema: "Accounts",
                    principalTable: "CapabilitiesHeadquarter",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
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
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_Conference_New_EventManager_FKEventManagerId",
                    column: x => x.FKEventManagerId,
                    principalSchema: "Services",
                    principalTable: "EventManager",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_Conference_New_LinkedAccount_FKLinkedAccountId",
                    column: x => x.FKLinkedAccountId,
                    principalSchema: "Accounts",
                    principalTable: "LinkedAccount",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_Conference_New_Lookup_FKActiveParticipantId",
                    column: x => x.FKActiveParticipantId,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_Conference_New_Lookup_FKCityId",
                    column: x => x.FKCityId,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_Conference_New_Lookup_FKParticipantTypeId",
                    column: x => x.FKParticipantTypeId,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_Conference_New_Lookup_FKRegionId",
                    column: x => x.FKRegionId,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_Conference_New_Service_FKServiceId",
                    column: x => x.FKServiceId,
                    principalSchema: "Master",
                    principalTable: "Service",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
            }
        );

        migrationBuilder.CreateIndex(
            name: "IX_WorkshopLevelOfMediaCoverage_ConferenceId",
            schema: "Meetings",
            table: "WorkshopLevelOfMediaCoverage",
            column: "ConferenceId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_WorkshopHall_ConferenceId",
            schema: "Meetings",
            table: "WorkshopHall",
            column: "ConferenceId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Workshop_New_FKParticipantTypeId",
            schema: "Meetings",
            table: "Workshop_New",
            column: "FKParticipantTypeId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Conference_New_CreationUserId",
            schema: "Meetings",
            table: "Conference_New",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Conference_New_FKActiveParticipantId",
            schema: "Meetings",
            table: "Conference_New",
            column: "FKActiveParticipantId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Conference_New_FKCategoryId",
            schema: "Meetings",
            table: "Conference_New",
            column: "FKCategoryId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Conference_New_FKCityId",
            schema: "Meetings",
            table: "Conference_New",
            column: "FKCityId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Conference_New_FKEconomicSectionId",
            schema: "Meetings",
            table: "Conference_New",
            column: "FKEconomicSectionId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Conference_New_FKEventManagerId",
            schema: "Meetings",
            table: "Conference_New",
            column: "FKEventManagerId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Conference_New_FKGroupId",
            schema: "Meetings",
            table: "Conference_New",
            column: "FKGroupId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Conference_New_FKLinkedAccountId",
            schema: "Meetings",
            table: "Conference_New",
            column: "FKLinkedAccountId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Conference_New_FKLocationCategoryId",
            schema: "Meetings",
            table: "Conference_New",
            column: "FKLocationCategoryId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Conference_New_FKLocationId",
            schema: "Meetings",
            table: "Conference_New",
            column: "FKLocationId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Conference_New_FKParticipantTypeId",
            schema: "Meetings",
            table: "Conference_New",
            column: "FKParticipantTypeId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Conference_New_FKRegionId",
            schema: "Meetings",
            table: "Conference_New",
            column: "FKRegionId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Conference_New_FKServiceId",
            schema: "Meetings",
            table: "Conference_New",
            column: "FKServiceId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Conference_New_LastUpdateUserId",
            schema: "Meetings",
            table: "Conference_New",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Conference_New_RequestNumber",
            schema: "Meetings",
            table: "Conference_New",
            column: "RequestNumber",
            unique: true
        );

        migrationBuilder.AddForeignKey(
            name: "FK_Workshop_New_Lookup_FKParticipantTypeId",
            schema: "Meetings",
            table: "Workshop_New",
            column: "FKParticipantTypeId",
            principalSchema: "Lookup",
            principalTable: "Lookup",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict
        );

        migrationBuilder.AddForeignKey(
            name: "FK_WorkshopHall_Conference_New_ConferenceId",
            schema: "Meetings",
            table: "WorkshopHall",
            column: "ConferenceId",
            principalSchema: "Meetings",
            principalTable: "Conference_New",
            principalColumn: "Id"
        );

        migrationBuilder.AddForeignKey(
            name: "FK_WorkshopLevelOfMediaCoverage_Conference_New_ConferenceId",
            schema: "Meetings",
            table: "WorkshopLevelOfMediaCoverage",
            column: "ConferenceId",
            principalSchema: "Meetings",
            principalTable: "Conference_New",
            principalColumn: "Id"
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Workshop_New_Lookup_FKParticipantTypeId",
            schema: "Meetings",
            table: "Workshop_New"
        );

        migrationBuilder.DropForeignKey(
            name: "FK_WorkshopHall_Conference_New_ConferenceId",
            schema: "Meetings",
            table: "WorkshopHall"
        );

        migrationBuilder.DropForeignKey(
            name: "FK_WorkshopLevelOfMediaCoverage_Conference_New_ConferenceId",
            schema: "Meetings",
            table: "WorkshopLevelOfMediaCoverage"
        );

        migrationBuilder.DropTable(name: "Conference_New", schema: "Meetings");

        migrationBuilder.DropIndex(
            name: "IX_WorkshopLevelOfMediaCoverage_ConferenceId",
            schema: "Meetings",
            table: "WorkshopLevelOfMediaCoverage"
        );

        migrationBuilder.DropIndex(name: "IX_WorkshopHall_ConferenceId", schema: "Meetings", table: "WorkshopHall");

        migrationBuilder.DropIndex(
            name: "IX_Workshop_New_FKParticipantTypeId",
            schema: "Meetings",
            table: "Workshop_New"
        );

        migrationBuilder.DropColumn(
            name: "ConferenceId",
            schema: "Meetings",
            table: "WorkshopLevelOfMediaCoverage"
        );

        migrationBuilder.DropColumn(name: "ConferenceId", schema: "Meetings", table: "WorkshopHall");

        migrationBuilder.DropColumn(name: "FKParticipantTypeId", schema: "Meetings", table: "Workshop_New");

        migrationBuilder.DropSequence(name: "ConferenceSequence");
    }
}
