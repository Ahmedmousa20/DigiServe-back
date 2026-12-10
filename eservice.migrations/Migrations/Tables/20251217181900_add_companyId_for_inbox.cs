using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables;

/// <inheritdoc />
public partial class add_companyId_for_inbox : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "FkCompanyId",
            schema: "Services",
            table: "ApplicationInboxRequest",
            type: "int",
            nullable: false,
            defaultValue: 48
        );

        migrationBuilder.CreateTable(
            name: "Conference_Modification",
            schema: "Meetings",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FkConferenceId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                RequestNumber = table.Column<string>(type: "nvarchar(450)", nullable: false),
                ApplicationNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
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
                InformationCorrectApproval = table.Column<bool>(type: "bit", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Conference_Modification", x => x.Id);
                table.ForeignKey(
                    name: "FK_Conference_Modification_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_Conference_Modification_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_Conference_Modification_CapabilitiesHeadquarter_FKLocationId",
                    column: x => x.FKLocationId,
                    principalSchema: "Accounts",
                    principalTable: "CapabilitiesHeadquarter",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_Conference_Modification_Conference_New_FkConferenceId",
                    column: x => x.FkConferenceId,
                    principalSchema: "Meetings",
                    principalTable: "Conference_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_Conference_Modification_EnumValue_FKLocationCategoryId",
                    column: x => x.FKLocationCategoryId,
                    principalSchema: "Setting",
                    principalTable: "EnumValue",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_Conference_Modification_Lookup_FKRegionId",
                    column: x => x.FKRegionId,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_Conference_Modification_SubLookup_FKCityId",
                    column: x => x.FKCityId,
                    principalSchema: "Lookup",
                    principalTable: "SubLookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "ConferenceModificationHall",
            schema: "Meetings",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKHallId = table.Column<int>(type: "int", nullable: false),
                FKConferenceModificationId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConferenceModificationHall", x => x.Id);
                table.ForeignKey(
                    name: "FK_ConferenceModificationHall_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConferenceModificationHall_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConferenceModificationHall_Conference_Modification_FKConferenceModificationId",
                    column: x => x.FKConferenceModificationId,
                    principalSchema: "Meetings",
                    principalTable: "Conference_Modification",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_ConferenceModificationHall_Hall_FKHallId",
                    column: x => x.FKHallId,
                    principalSchema: "Accounts",
                    principalTable: "Hall",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateIndex(
            name: "IX_ApplicationInboxRequest_FkCompanyId",
            schema: "Services",
            table: "ApplicationInboxRequest",
            column: "FkCompanyId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Conference_Modification_CreationUserId",
            schema: "Meetings",
            table: "Conference_Modification",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Conference_Modification_FKCityId",
            schema: "Meetings",
            table: "Conference_Modification",
            column: "FKCityId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Conference_Modification_FkConferenceId",
            schema: "Meetings",
            table: "Conference_Modification",
            column: "FkConferenceId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Conference_Modification_FKLocationCategoryId",
            schema: "Meetings",
            table: "Conference_Modification",
            column: "FKLocationCategoryId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Conference_Modification_FKLocationId",
            schema: "Meetings",
            table: "Conference_Modification",
            column: "FKLocationId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Conference_Modification_FKRegionId",
            schema: "Meetings",
            table: "Conference_Modification",
            column: "FKRegionId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Conference_Modification_LastUpdateUserId",
            schema: "Meetings",
            table: "Conference_Modification",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Conference_Modification_RequestNumber",
            schema: "Meetings",
            table: "Conference_Modification",
            column: "RequestNumber",
            unique: true
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConferenceModificationHall_CreationUserId",
            schema: "Meetings",
            table: "ConferenceModificationHall",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConferenceModificationHall_FKConferenceModificationId",
            schema: "Meetings",
            table: "ConferenceModificationHall",
            column: "FKConferenceModificationId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConferenceModificationHall_FKHallId",
            schema: "Meetings",
            table: "ConferenceModificationHall",
            column: "FKHallId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConferenceModificationHall_LastUpdateUserId",
            schema: "Meetings",
            table: "ConferenceModificationHall",
            column: "LastUpdateUserId"
        );

        migrationBuilder.AddForeignKey(
            name: "FK_ApplicationInboxRequest_Companies_FkCompanyId",
            schema: "Services",
            table: "ApplicationInboxRequest",
            column: "FkCompanyId",
            principalSchema: "Accounts",
            principalTable: "Companies",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_ApplicationInboxRequest_Companies_FkCompanyId",
            schema: "Services",
            table: "ApplicationInboxRequest"
        );

        migrationBuilder.DropTable(name: "ConferenceModificationHall", schema: "Meetings");

        migrationBuilder.DropTable(name: "Conference_Modification", schema: "Meetings");

        migrationBuilder.DropIndex(
            name: "IX_ApplicationInboxRequest_FkCompanyId",
            schema: "Services",
            table: "ApplicationInboxRequest"
        );

        migrationBuilder.DropColumn(name: "FkCompanyId", schema: "Services", table: "ApplicationInboxRequest");
    }
}
