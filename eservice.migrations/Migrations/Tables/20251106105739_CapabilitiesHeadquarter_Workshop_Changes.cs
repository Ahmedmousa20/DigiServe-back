using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class CapabilitiesHeadquarter_Workshop_Changes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Workshop_AspNetUserProfiles_CreationUserId",
                schema: "Meetings",
                table: "Workshop");

            migrationBuilder.DropForeignKey(
                name: "FK_Workshop_AspNetUserProfiles_LastUpdateUserId",
                schema: "Meetings",
                table: "Workshop");

            migrationBuilder.DropForeignKey(
                name: "FK_Workshop_CalssificationGroup_FKGroupId",
                schema: "Meetings",
                table: "Workshop");

            migrationBuilder.DropForeignKey(
                name: "FK_Workshop_CapabilitiesHeadquarter_FKLocationId",
                schema: "Meetings",
                table: "Workshop");

            migrationBuilder.DropForeignKey(
                name: "FK_Workshop_Category_FKCategoryId",
                schema: "Meetings",
                table: "Workshop");

            migrationBuilder.DropForeignKey(
                name: "FK_Workshop_EconomicSections_FKEconomicSectionId",
                schema: "Meetings",
                table: "Workshop");

            migrationBuilder.DropForeignKey(
                name: "FK_Workshop_EventManager_FKEventManagerId",
                schema: "Meetings",
                table: "Workshop");

            migrationBuilder.DropForeignKey(
                name: "FK_Workshop_LinkedAccount_FKLinkedAccountId",
                schema: "Meetings",
                table: "Workshop");

            migrationBuilder.DropForeignKey(
                name: "FK_Workshop_Lookup_FKActiveParticipantId",
                schema: "Meetings",
                table: "Workshop");

            migrationBuilder.DropForeignKey(
                name: "FK_Workshop_Lookup_FKCityId",
                schema: "Meetings",
                table: "Workshop");

            migrationBuilder.DropForeignKey(
                name: "FK_Workshop_Lookup_FKLocationCategoryId",
                schema: "Meetings",
                table: "Workshop");

            migrationBuilder.DropForeignKey(
                name: "FK_Workshop_Lookup_FKRegionId",
                schema: "Meetings",
                table: "Workshop");

            migrationBuilder.DropForeignKey(
                name: "FK_Workshop_Service_FKServiceId",
                schema: "Meetings",
                table: "Workshop");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkshopHall_Workshop_FKWorkshopId",
                schema: "Meetings",
                table: "WorkshopHall");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkshopLevelOfMediaCoverage_Workshop_FKWorkshopId",
                schema: "Meetings",
                table: "WorkshopLevelOfMediaCoverage");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Workshop",
                schema: "Meetings",
                table: "Workshop");

            migrationBuilder.DropColumn(
                name: "CityAr",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter");

            migrationBuilder.DropColumn(
                name: "CityEn",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter");

            migrationBuilder.RenameTable(
                name: "Workshop",
                schema: "Meetings",
                newName: "Workshop_New",
                newSchema: "Meetings");

            migrationBuilder.RenameIndex(
                name: "IX_Workshop_RequestNumber",
                schema: "Meetings",
                table: "Workshop_New",
                newName: "IX_Workshop_New_RequestNumber");

            migrationBuilder.RenameIndex(
                name: "IX_Workshop_LastUpdateUserId",
                schema: "Meetings",
                table: "Workshop_New",
                newName: "IX_Workshop_New_LastUpdateUserId");

            migrationBuilder.RenameIndex(
                name: "IX_Workshop_FKServiceId",
                schema: "Meetings",
                table: "Workshop_New",
                newName: "IX_Workshop_New_FKServiceId");

            migrationBuilder.RenameIndex(
                name: "IX_Workshop_FKRegionId",
                schema: "Meetings",
                table: "Workshop_New",
                newName: "IX_Workshop_New_FKRegionId");

            migrationBuilder.RenameIndex(
                name: "IX_Workshop_FKLocationId",
                schema: "Meetings",
                table: "Workshop_New",
                newName: "IX_Workshop_New_FKLocationId");

            migrationBuilder.RenameIndex(
                name: "IX_Workshop_FKLocationCategoryId",
                schema: "Meetings",
                table: "Workshop_New",
                newName: "IX_Workshop_New_FKLocationCategoryId");

            migrationBuilder.RenameIndex(
                name: "IX_Workshop_FKLinkedAccountId",
                schema: "Meetings",
                table: "Workshop_New",
                newName: "IX_Workshop_New_FKLinkedAccountId");

            migrationBuilder.RenameIndex(
                name: "IX_Workshop_FKGroupId",
                schema: "Meetings",
                table: "Workshop_New",
                newName: "IX_Workshop_New_FKGroupId");

            migrationBuilder.RenameIndex(
                name: "IX_Workshop_FKEventManagerId",
                schema: "Meetings",
                table: "Workshop_New",
                newName: "IX_Workshop_New_FKEventManagerId");

            migrationBuilder.RenameIndex(
                name: "IX_Workshop_FKEconomicSectionId",
                schema: "Meetings",
                table: "Workshop_New",
                newName: "IX_Workshop_New_FKEconomicSectionId");

            migrationBuilder.RenameIndex(
                name: "IX_Workshop_FKCityId",
                schema: "Meetings",
                table: "Workshop_New",
                newName: "IX_Workshop_New_FKCityId");

            migrationBuilder.RenameIndex(
                name: "IX_Workshop_FKCategoryId",
                schema: "Meetings",
                table: "Workshop_New",
                newName: "IX_Workshop_New_FKCategoryId");

            migrationBuilder.RenameIndex(
                name: "IX_Workshop_FKActiveParticipantId",
                schema: "Meetings",
                table: "Workshop_New",
                newName: "IX_Workshop_New_FKActiveParticipantId");

            migrationBuilder.RenameIndex(
                name: "IX_Workshop_CreationUserId",
                schema: "Meetings",
                table: "Workshop_New",
                newName: "IX_Workshop_New_CreationUserId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Workshop_New",
                schema: "Meetings",
                table: "Workshop_New",
                column: "Id");

            migrationBuilder.UpdateData(
                schema: "Setting",
                table: "EntityTypes",
                keyColumn: "Id",
                keyValue: 2,
                column: "Link",
                value: "private-sector-company");

            migrationBuilder.AddForeignKey(
                name: "FK_Workshop_New_AspNetUserProfiles_CreationUserId",
                schema: "Meetings",
                table: "Workshop_New",
                column: "CreationUserId",
                principalTable: "AspNetUserProfiles",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Workshop_New_AspNetUserProfiles_LastUpdateUserId",
                schema: "Meetings",
                table: "Workshop_New",
                column: "LastUpdateUserId",
                principalTable: "AspNetUserProfiles",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Workshop_New_CalssificationGroup_FKGroupId",
                schema: "Meetings",
                table: "Workshop_New",
                column: "FKGroupId",
                principalSchema: "EconomicClassification",
                principalTable: "CalssificationGroup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Workshop_New_CapabilitiesHeadquarter_FKLocationId",
                schema: "Meetings",
                table: "Workshop_New",
                column: "FKLocationId",
                principalSchema: "Accounts",
                principalTable: "CapabilitiesHeadquarter",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Workshop_New_Category_FKCategoryId",
                schema: "Meetings",
                table: "Workshop_New",
                column: "FKCategoryId",
                principalSchema: "EconomicClassification",
                principalTable: "Category",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Workshop_New_EconomicSections_FKEconomicSectionId",
                schema: "Meetings",
                table: "Workshop_New",
                column: "FKEconomicSectionId",
                principalSchema: "EconomicClassification",
                principalTable: "EconomicSections",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Workshop_New_EventManager_FKEventManagerId",
                schema: "Meetings",
                table: "Workshop_New",
                column: "FKEventManagerId",
                principalSchema: "Services",
                principalTable: "EventManager",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Workshop_New_LinkedAccount_FKLinkedAccountId",
                schema: "Meetings",
                table: "Workshop_New",
                column: "FKLinkedAccountId",
                principalSchema: "Accounts",
                principalTable: "LinkedAccount",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Workshop_New_Lookup_FKActiveParticipantId",
                schema: "Meetings",
                table: "Workshop_New",
                column: "FKActiveParticipantId",
                principalSchema: "Lookup",
                principalTable: "Lookup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Workshop_New_Lookup_FKCityId",
                schema: "Meetings",
                table: "Workshop_New",
                column: "FKCityId",
                principalSchema: "Lookup",
                principalTable: "Lookup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Workshop_New_Lookup_FKLocationCategoryId",
                schema: "Meetings",
                table: "Workshop_New",
                column: "FKLocationCategoryId",
                principalSchema: "Lookup",
                principalTable: "Lookup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Workshop_New_Lookup_FKRegionId",
                schema: "Meetings",
                table: "Workshop_New",
                column: "FKRegionId",
                principalSchema: "Lookup",
                principalTable: "Lookup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Workshop_New_Service_FKServiceId",
                schema: "Meetings",
                table: "Workshop_New",
                column: "FKServiceId",
                principalSchema: "Master",
                principalTable: "Service",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkshopHall_Workshop_New_FKWorkshopId",
                schema: "Meetings",
                table: "WorkshopHall",
                column: "FKWorkshopId",
                principalSchema: "Meetings",
                principalTable: "Workshop_New",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkshopLevelOfMediaCoverage_Workshop_New_FKWorkshopId",
                schema: "Meetings",
                table: "WorkshopLevelOfMediaCoverage",
                column: "FKWorkshopId",
                principalSchema: "Meetings",
                principalTable: "Workshop_New",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Workshop_New_AspNetUserProfiles_CreationUserId",
                schema: "Meetings",
                table: "Workshop_New");

            migrationBuilder.DropForeignKey(
                name: "FK_Workshop_New_AspNetUserProfiles_LastUpdateUserId",
                schema: "Meetings",
                table: "Workshop_New");

            migrationBuilder.DropForeignKey(
                name: "FK_Workshop_New_CalssificationGroup_FKGroupId",
                schema: "Meetings",
                table: "Workshop_New");

            migrationBuilder.DropForeignKey(
                name: "FK_Workshop_New_CapabilitiesHeadquarter_FKLocationId",
                schema: "Meetings",
                table: "Workshop_New");

            migrationBuilder.DropForeignKey(
                name: "FK_Workshop_New_Category_FKCategoryId",
                schema: "Meetings",
                table: "Workshop_New");

            migrationBuilder.DropForeignKey(
                name: "FK_Workshop_New_EconomicSections_FKEconomicSectionId",
                schema: "Meetings",
                table: "Workshop_New");

            migrationBuilder.DropForeignKey(
                name: "FK_Workshop_New_EventManager_FKEventManagerId",
                schema: "Meetings",
                table: "Workshop_New");

            migrationBuilder.DropForeignKey(
                name: "FK_Workshop_New_LinkedAccount_FKLinkedAccountId",
                schema: "Meetings",
                table: "Workshop_New");

            migrationBuilder.DropForeignKey(
                name: "FK_Workshop_New_Lookup_FKActiveParticipantId",
                schema: "Meetings",
                table: "Workshop_New");

            migrationBuilder.DropForeignKey(
                name: "FK_Workshop_New_Lookup_FKCityId",
                schema: "Meetings",
                table: "Workshop_New");

            migrationBuilder.DropForeignKey(
                name: "FK_Workshop_New_Lookup_FKLocationCategoryId",
                schema: "Meetings",
                table: "Workshop_New");

            migrationBuilder.DropForeignKey(
                name: "FK_Workshop_New_Lookup_FKRegionId",
                schema: "Meetings",
                table: "Workshop_New");

            migrationBuilder.DropForeignKey(
                name: "FK_Workshop_New_Service_FKServiceId",
                schema: "Meetings",
                table: "Workshop_New");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkshopHall_Workshop_New_FKWorkshopId",
                schema: "Meetings",
                table: "WorkshopHall");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkshopLevelOfMediaCoverage_Workshop_New_FKWorkshopId",
                schema: "Meetings",
                table: "WorkshopLevelOfMediaCoverage");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Workshop_New",
                schema: "Meetings",
                table: "Workshop_New");

            migrationBuilder.RenameTable(
                name: "Workshop_New",
                schema: "Meetings",
                newName: "Workshop",
                newSchema: "Meetings");

            migrationBuilder.RenameIndex(
                name: "IX_Workshop_New_RequestNumber",
                schema: "Meetings",
                table: "Workshop",
                newName: "IX_Workshop_RequestNumber");

            migrationBuilder.RenameIndex(
                name: "IX_Workshop_New_LastUpdateUserId",
                schema: "Meetings",
                table: "Workshop",
                newName: "IX_Workshop_LastUpdateUserId");

            migrationBuilder.RenameIndex(
                name: "IX_Workshop_New_FKServiceId",
                schema: "Meetings",
                table: "Workshop",
                newName: "IX_Workshop_FKServiceId");

            migrationBuilder.RenameIndex(
                name: "IX_Workshop_New_FKRegionId",
                schema: "Meetings",
                table: "Workshop",
                newName: "IX_Workshop_FKRegionId");

            migrationBuilder.RenameIndex(
                name: "IX_Workshop_New_FKLocationId",
                schema: "Meetings",
                table: "Workshop",
                newName: "IX_Workshop_FKLocationId");

            migrationBuilder.RenameIndex(
                name: "IX_Workshop_New_FKLocationCategoryId",
                schema: "Meetings",
                table: "Workshop",
                newName: "IX_Workshop_FKLocationCategoryId");

            migrationBuilder.RenameIndex(
                name: "IX_Workshop_New_FKLinkedAccountId",
                schema: "Meetings",
                table: "Workshop",
                newName: "IX_Workshop_FKLinkedAccountId");

            migrationBuilder.RenameIndex(
                name: "IX_Workshop_New_FKGroupId",
                schema: "Meetings",
                table: "Workshop",
                newName: "IX_Workshop_FKGroupId");

            migrationBuilder.RenameIndex(
                name: "IX_Workshop_New_FKEventManagerId",
                schema: "Meetings",
                table: "Workshop",
                newName: "IX_Workshop_FKEventManagerId");

            migrationBuilder.RenameIndex(
                name: "IX_Workshop_New_FKEconomicSectionId",
                schema: "Meetings",
                table: "Workshop",
                newName: "IX_Workshop_FKEconomicSectionId");

            migrationBuilder.RenameIndex(
                name: "IX_Workshop_New_FKCityId",
                schema: "Meetings",
                table: "Workshop",
                newName: "IX_Workshop_FKCityId");

            migrationBuilder.RenameIndex(
                name: "IX_Workshop_New_FKCategoryId",
                schema: "Meetings",
                table: "Workshop",
                newName: "IX_Workshop_FKCategoryId");

            migrationBuilder.RenameIndex(
                name: "IX_Workshop_New_FKActiveParticipantId",
                schema: "Meetings",
                table: "Workshop",
                newName: "IX_Workshop_FKActiveParticipantId");

            migrationBuilder.RenameIndex(
                name: "IX_Workshop_New_CreationUserId",
                schema: "Meetings",
                table: "Workshop",
                newName: "IX_Workshop_CreationUserId");

            migrationBuilder.AddColumn<string>(
                name: "CityAr",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "CityEn",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Workshop",
                schema: "Meetings",
                table: "Workshop",
                column: "Id");

            migrationBuilder.UpdateData(
                schema: "Setting",
                table: "EntityTypes",
                keyColumn: "Id",
                keyValue: 2,
                column: "Link",
                value: "/");

            migrationBuilder.AddForeignKey(
                name: "FK_Workshop_AspNetUserProfiles_CreationUserId",
                schema: "Meetings",
                table: "Workshop",
                column: "CreationUserId",
                principalTable: "AspNetUserProfiles",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Workshop_AspNetUserProfiles_LastUpdateUserId",
                schema: "Meetings",
                table: "Workshop",
                column: "LastUpdateUserId",
                principalTable: "AspNetUserProfiles",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Workshop_CalssificationGroup_FKGroupId",
                schema: "Meetings",
                table: "Workshop",
                column: "FKGroupId",
                principalSchema: "EconomicClassification",
                principalTable: "CalssificationGroup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Workshop_CapabilitiesHeadquarter_FKLocationId",
                schema: "Meetings",
                table: "Workshop",
                column: "FKLocationId",
                principalSchema: "Accounts",
                principalTable: "CapabilitiesHeadquarter",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Workshop_Category_FKCategoryId",
                schema: "Meetings",
                table: "Workshop",
                column: "FKCategoryId",
                principalSchema: "EconomicClassification",
                principalTable: "Category",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Workshop_EconomicSections_FKEconomicSectionId",
                schema: "Meetings",
                table: "Workshop",
                column: "FKEconomicSectionId",
                principalSchema: "EconomicClassification",
                principalTable: "EconomicSections",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Workshop_EventManager_FKEventManagerId",
                schema: "Meetings",
                table: "Workshop",
                column: "FKEventManagerId",
                principalSchema: "Services",
                principalTable: "EventManager",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Workshop_LinkedAccount_FKLinkedAccountId",
                schema: "Meetings",
                table: "Workshop",
                column: "FKLinkedAccountId",
                principalSchema: "Accounts",
                principalTable: "LinkedAccount",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Workshop_Lookup_FKActiveParticipantId",
                schema: "Meetings",
                table: "Workshop",
                column: "FKActiveParticipantId",
                principalSchema: "Lookup",
                principalTable: "Lookup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Workshop_Lookup_FKCityId",
                schema: "Meetings",
                table: "Workshop",
                column: "FKCityId",
                principalSchema: "Lookup",
                principalTable: "Lookup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Workshop_Lookup_FKLocationCategoryId",
                schema: "Meetings",
                table: "Workshop",
                column: "FKLocationCategoryId",
                principalSchema: "Lookup",
                principalTable: "Lookup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Workshop_Lookup_FKRegionId",
                schema: "Meetings",
                table: "Workshop",
                column: "FKRegionId",
                principalSchema: "Lookup",
                principalTable: "Lookup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Workshop_Service_FKServiceId",
                schema: "Meetings",
                table: "Workshop",
                column: "FKServiceId",
                principalSchema: "Master",
                principalTable: "Service",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkshopHall_Workshop_FKWorkshopId",
                schema: "Meetings",
                table: "WorkshopHall",
                column: "FKWorkshopId",
                principalSchema: "Meetings",
                principalTable: "Workshop",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkshopLevelOfMediaCoverage_Workshop_FKWorkshopId",
                schema: "Meetings",
                table: "WorkshopLevelOfMediaCoverage",
                column: "FKWorkshopId",
                principalSchema: "Meetings",
                principalTable: "Workshop",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
