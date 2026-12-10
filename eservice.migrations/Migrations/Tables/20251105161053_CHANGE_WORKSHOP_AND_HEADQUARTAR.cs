using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables;

/// <inheritdoc />
public partial class CHANGE_WORKSHOP_AND_HEADQUARTAR : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_LinkedAccount_AspNetUserProfiles_UserProfileId",
            schema: "Accounts",
            table: "LinkedAccount"
        );

        migrationBuilder.DropTable(name: "WorkshopLevelOfMmediaCoverage", schema: "Meetings");

        migrationBuilder.DropTable(name: "LevelOfMmediaCoverage", schema: "Services");

        migrationBuilder.AddColumn<string>(
            name: "ApplicationNumber",
            schema: "Meetings",
            table: "Workshop",
            type: "nvarchar(max)",
            nullable: false,
            defaultValue: ""
        );

        migrationBuilder.AlterColumn<int>(
            name: "UserProfileId",
            schema: "Accounts",
            table: "LinkedAccount",
            type: "int",
            nullable: true,
            oldClrType: typeof(int),
            oldType: "int"
        );

        migrationBuilder.AddColumn<int>(
            name: "FKCityId",
            schema: "Accounts",
            table: "CapabilitiesHeadquarter",
            type: "int",
            nullable: false,
            defaultValue: 0
        );

        migrationBuilder.CreateTable(
            name: "LevelOfMediaCoverage",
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
                table.PrimaryKey("PK_LevelOfMediaCoverage", x => x.Id);
                table.ForeignKey(
                    name: "FK_LevelOfMediaCoverage_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_LevelOfMediaCoverage_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "WorkshopLevelOfMediaCoverage",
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
                table.PrimaryKey("PK_WorkshopLevelOfMediaCoverage", x => x.Id);
                table.ForeignKey(
                    name: "FK_WorkshopLevelOfMediaCoverage_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_WorkshopLevelOfMediaCoverage_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_WorkshopLevelOfMediaCoverage_LevelOfMediaCoverage_FKServiceOfMediaCoveragId",
                    column: x => x.FKServiceOfMediaCoveragId,
                    principalSchema: "Services",
                    principalTable: "LevelOfMediaCoverage",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_WorkshopLevelOfMediaCoverage_Workshop_FKWorkshopId",
                    column: x => x.FKWorkshopId,
                    principalSchema: "Meetings",
                    principalTable: "Workshop",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateIndex(
            name: "IX_Workshop_FKGroupId",
            schema: "Meetings",
            table: "Workshop",
            column: "FKGroupId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_CapabilitiesHeadquarter_FKCityId",
            schema: "Accounts",
            table: "CapabilitiesHeadquarter",
            column: "FKCityId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_LevelOfMediaCoverage_CreationUserId",
            schema: "Services",
            table: "LevelOfMediaCoverage",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_LevelOfMediaCoverage_LastUpdateUserId",
            schema: "Services",
            table: "LevelOfMediaCoverage",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_WorkshopLevelOfMediaCoverage_CreationUserId",
            schema: "Meetings",
            table: "WorkshopLevelOfMediaCoverage",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_WorkshopLevelOfMediaCoverage_FKServiceOfMediaCoveragId",
            schema: "Meetings",
            table: "WorkshopLevelOfMediaCoverage",
            column: "FKServiceOfMediaCoveragId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_WorkshopLevelOfMediaCoverage_FKWorkshopId",
            schema: "Meetings",
            table: "WorkshopLevelOfMediaCoverage",
            column: "FKWorkshopId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_WorkshopLevelOfMediaCoverage_LastUpdateUserId",
            schema: "Meetings",
            table: "WorkshopLevelOfMediaCoverage",
            column: "LastUpdateUserId"
        );

        migrationBuilder.AddForeignKey(
            name: "FK_CapabilitiesHeadquarter_SubLookup_FKCityId",
            schema: "Accounts",
            table: "CapabilitiesHeadquarter",
            column: "FKCityId",
            principalSchema: "Lookup",
            principalTable: "SubLookup",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade
        );

        migrationBuilder.AddForeignKey(
            name: "FK_LinkedAccount_AspNetUserProfiles_UserProfileId",
            schema: "Accounts",
            table: "LinkedAccount",
            column: "UserProfileId",
            principalTable: "AspNetUserProfiles",
            principalColumn: "Id"
        );

        migrationBuilder.AddForeignKey(
            name: "FK_Workshop_CalssificationGroup_FKGroupId",
            schema: "Meetings",
            table: "Workshop",
            column: "FKGroupId",
            principalSchema: "EconomicClassification",
            principalTable: "CalssificationGroup",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_CapabilitiesHeadquarter_SubLookup_FKCityId",
            schema: "Accounts",
            table: "CapabilitiesHeadquarter"
        );

        migrationBuilder.DropForeignKey(
            name: "FK_LinkedAccount_AspNetUserProfiles_UserProfileId",
            schema: "Accounts",
            table: "LinkedAccount"
        );

        migrationBuilder.DropForeignKey(
            name: "FK_Workshop_CalssificationGroup_FKGroupId",
            schema: "Meetings",
            table: "Workshop"
        );

        migrationBuilder.DropTable(name: "WorkshopLevelOfMediaCoverage", schema: "Meetings");

        migrationBuilder.DropTable(name: "LevelOfMediaCoverage", schema: "Services");

        migrationBuilder.DropIndex(name: "IX_Workshop_FKGroupId", schema: "Meetings", table: "Workshop");

        migrationBuilder.DropIndex(
            name: "IX_CapabilitiesHeadquarter_FKCityId",
            schema: "Accounts",
            table: "CapabilitiesHeadquarter"
        );

        migrationBuilder.DropColumn(name: "ApplicationNumber", schema: "Meetings", table: "Workshop");

        migrationBuilder.DropColumn(name: "FKCityId", schema: "Accounts", table: "CapabilitiesHeadquarter");

        migrationBuilder.AlterColumn<int>(
            name: "UserProfileId",
            schema: "Accounts",
            table: "LinkedAccount",
            type: "int",
            nullable: false,
            defaultValue: 0,
            oldClrType: typeof(int),
            oldType: "int",
            oldNullable: true
        );

        migrationBuilder.CreateTable(
            name: "LevelOfMmediaCoverage",
            schema: "Services",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                NameAr = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                NameEn = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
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
            name: "WorkshopLevelOfMmediaCoverage",
            schema: "Meetings",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                FKServiceOfMediaCoveragId = table.Column<int>(type: "int", nullable: false),
                FKWorkshopId = table.Column<int>(type: "int", nullable: false),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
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

        migrationBuilder.AddForeignKey(
            name: "FK_LinkedAccount_AspNetUserProfiles_UserProfileId",
            schema: "Accounts",
            table: "LinkedAccount",
            column: "UserProfileId",
            principalTable: "AspNetUserProfiles",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade
        );
    }
}
