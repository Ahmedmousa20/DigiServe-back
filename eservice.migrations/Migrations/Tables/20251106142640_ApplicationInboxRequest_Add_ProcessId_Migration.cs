using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables;

/// <inheritdoc />
public partial class ApplicationInboxRequest_Add_ProcessId_Migration : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "ProcessId",
            schema: "Services",
            table: "ApplicationInboxRequest",
            type: "int",
            nullable: false,
            defaultValue: 0
        );

        migrationBuilder.CreateTable(
            name: "Workshop_Modification",
            schema: "Meetings",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FkWorkshopId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                RequestNumber = table.Column<string>(type: "nvarchar(450)", nullable: false),
                ApplicationNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                FKRegionId = table.Column<int>(type: "int", nullable: false),
                FKCityId = table.Column<int>(type: "int", nullable: false),
                FKLocationCategoryId = table.Column<int>(type: "int", nullable: false),
                FKLocationId = table.Column<int>(type: "int", nullable: false),
                NumberRegions = table.Column<double>(type: "float", nullable: false),
                AmountOfRentedArea = table.Column<double>(type: "float", nullable: false),
                IssueDateGregorian = table.Column<DateTime>(type: "datetime2", nullable: false),
                NameEn = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                NameAr = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                ShortName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                Note = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                EditResone = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                IssueAppointment = table.Column<DateTime>(type: "datetime2", nullable: false),
                DueAppointment = table.Column<DateTime>(type: "datetime2", nullable: false),
                DueDateGregorian = table.Column<DateTime>(type: "datetime2", nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                ConditionsAndTermsApproval = table.Column<bool>(type: "bit", nullable: false),
                FinancialFeesApproval = table.Column<bool>(type: "bit", nullable: false),
                InformationCorrectApproval = table.Column<bool>(type: "bit", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Workshop_Modification", x => x.Id);
                table.ForeignKey(
                    name: "FK_Workshop_Modification_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_Workshop_Modification_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_Workshop_Modification_CapabilitiesHeadquarter_FKLocationId",
                    column: x => x.FKLocationId,
                    principalSchema: "Accounts",
                    principalTable: "CapabilitiesHeadquarter",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_Workshop_Modification_Lookup_FKCityId",
                    column: x => x.FKCityId,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_Workshop_Modification_Lookup_FKLocationCategoryId",
                    column: x => x.FKLocationCategoryId,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_Workshop_Modification_Lookup_FKRegionId",
                    column: x => x.FKRegionId,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_Workshop_Modification_Workshop_New_FkWorkshopId",
                    column: x => x.FkWorkshopId,
                    principalSchema: "Meetings",
                    principalTable: "Workshop_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "WorkshopModificationHall",
            schema: "Meetings",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKHallId = table.Column<int>(type: "int", nullable: false),
                FKWorkshopModificationId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_WorkshopModificationHall", x => x.Id);
                table.ForeignKey(
                    name: "FK_WorkshopModificationHall_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_WorkshopModificationHall_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_WorkshopModificationHall_Hall_FKHallId",
                    column: x => x.FKHallId,
                    principalSchema: "Accounts",
                    principalTable: "Hall",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_WorkshopModificationHall_Workshop_Modification_FKWorkshopModificationId",
                    column: x => x.FKWorkshopModificationId,
                    principalSchema: "Meetings",
                    principalTable: "Workshop_Modification",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateIndex(
            name: "IX_ApplicationInboxRequest_ProcessId",
            schema: "Services",
            table: "ApplicationInboxRequest",
            column: "ProcessId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Workshop_Modification_CreationUserId",
            schema: "Meetings",
            table: "Workshop_Modification",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Workshop_Modification_FKCityId",
            schema: "Meetings",
            table: "Workshop_Modification",
            column: "FKCityId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Workshop_Modification_FKLocationCategoryId",
            schema: "Meetings",
            table: "Workshop_Modification",
            column: "FKLocationCategoryId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Workshop_Modification_FKLocationId",
            schema: "Meetings",
            table: "Workshop_Modification",
            column: "FKLocationId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Workshop_Modification_FKRegionId",
            schema: "Meetings",
            table: "Workshop_Modification",
            column: "FKRegionId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Workshop_Modification_FkWorkshopId",
            schema: "Meetings",
            table: "Workshop_Modification",
            column: "FkWorkshopId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Workshop_Modification_LastUpdateUserId",
            schema: "Meetings",
            table: "Workshop_Modification",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Workshop_Modification_RequestNumber",
            schema: "Meetings",
            table: "Workshop_Modification",
            column: "RequestNumber",
            unique: true
        );

        migrationBuilder.CreateIndex(
            name: "IX_WorkshopModificationHall_CreationUserId",
            schema: "Meetings",
            table: "WorkshopModificationHall",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_WorkshopModificationHall_FKHallId",
            schema: "Meetings",
            table: "WorkshopModificationHall",
            column: "FKHallId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_WorkshopModificationHall_FKWorkshopModificationId",
            schema: "Meetings",
            table: "WorkshopModificationHall",
            column: "FKWorkshopModificationId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_WorkshopModificationHall_LastUpdateUserId",
            schema: "Meetings",
            table: "WorkshopModificationHall",
            column: "LastUpdateUserId"
        );

        migrationBuilder.AddForeignKey(
            name: "FK_ApplicationInboxRequest_EnumValue_ProcessId",
            schema: "Services",
            table: "ApplicationInboxRequest",
            column: "ProcessId",
            principalSchema: "Setting",
            principalTable: "EnumValue",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_ApplicationInboxRequest_EnumValue_ProcessId",
            schema: "Services",
            table: "ApplicationInboxRequest"
        );

        migrationBuilder.DropTable(name: "WorkshopModificationHall", schema: "Meetings");

        migrationBuilder.DropTable(name: "Workshop_Modification", schema: "Meetings");

        migrationBuilder.DropIndex(
            name: "IX_ApplicationInboxRequest_ProcessId",
            schema: "Services",
            table: "ApplicationInboxRequest"
        );

        migrationBuilder.DropColumn(name: "ProcessId", schema: "Services", table: "ApplicationInboxRequest");
    }
}
