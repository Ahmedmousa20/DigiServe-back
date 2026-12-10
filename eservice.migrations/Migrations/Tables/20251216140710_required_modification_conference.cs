using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables;

/// <inheritdoc />
public partial class required_modification_conference : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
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

        migrationBuilder.DropIndex(
            name: "IX_WorkshopLevelOfMediaCoverage_ConferenceId",
            schema: "Meetings",
            table: "WorkshopLevelOfMediaCoverage"
        );

        migrationBuilder.DropIndex(name: "IX_WorkshopHall_ConferenceId", schema: "Meetings", table: "WorkshopHall");

        migrationBuilder.DropColumn(name: "ConferenceId", schema: "Meetings", table: "WorkshopLevelOfMediaCoverage");

        migrationBuilder.DropColumn(name: "ConferenceId", schema: "Meetings", table: "WorkshopHall");

        migrationBuilder.DropColumn(name: "FKParentRequestId", schema: "Meetings", table: "Workshop_New");

        migrationBuilder.DropColumn(name: "AmountOfRentedSpace", schema: "Meetings", table: "Workshop_Modification");

        migrationBuilder.DropColumn(name: "EditResone", schema: "Meetings", table: "Workshop_Modification");

        migrationBuilder.DropColumn(name: "EventVenueSpace", schema: "Meetings", table: "Workshop_Modification");

        migrationBuilder.DropColumn(name: "LocationDescription", schema: "Meetings", table: "Workshop_Modification");

        migrationBuilder.DropColumn(name: "LocationLink", schema: "Meetings", table: "Workshop_Modification");

        migrationBuilder.DropColumn(name: "Neighborhood", schema: "Meetings", table: "Workshop_Modification");

        migrationBuilder.DropColumn(name: "NumberOfDisplayAreas", schema: "Meetings", table: "Workshop_Modification");

        migrationBuilder.DropColumn(name: "Street", schema: "Meetings", table: "Workshop_Modification");

        migrationBuilder.DropColumn(name: "FKParentRequestId", schema: "Meetings", table: "Conference_New");

        migrationBuilder.RenameColumn(
            name: "Note",
            schema: "Meetings",
            table: "Workshop_Modification",
            newName: "EditReason"
        );

        migrationBuilder.AlterColumn<TimeOnly>(
            name: "IssueAppointment",
            schema: "Meetings",
            table: "Workshop_New",
            type: "time",
            nullable: false,
            oldClrType: typeof(DateTime),
            oldType: "datetime2"
        );

        migrationBuilder.AlterColumn<TimeOnly>(
            name: "DueAppointment",
            schema: "Meetings",
            table: "Workshop_New",
            type: "time",
            nullable: false,
            oldClrType: typeof(DateTime),
            oldType: "datetime2"
        );

        migrationBuilder.AlterColumn<double>(
            name: "NumberRegions",
            schema: "Meetings",
            table: "Workshop_Modification",
            type: "float",
            nullable: true,
            oldClrType: typeof(double),
            oldType: "float"
        );

        migrationBuilder.AlterColumn<TimeOnly>(
            name: "IssueAppointment",
            schema: "Meetings",
            table: "Conference_New",
            type: "time",
            nullable: false,
            oldClrType: typeof(DateTime),
            oldType: "datetime2"
        );

        migrationBuilder.AlterColumn<TimeOnly>(
            name: "DueAppointment",
            schema: "Meetings",
            table: "Conference_New",
            type: "time",
            nullable: false,
            oldClrType: typeof(DateTime),
            oldType: "datetime2"
        );

        migrationBuilder.CreateTable(
            name: "ConferenceHall",
            schema: "Meetings",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKHallId = table.Column<int>(type: "int", nullable: false),
                FKConferenceId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConferenceHall", x => x.Id);
                table.ForeignKey(
                    name: "FK_ConferenceHall_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConferenceHall_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConferenceHall_Conference_New_FKConferenceId",
                    column: x => x.FKConferenceId,
                    principalSchema: "Meetings",
                    principalTable: "Conference_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_ConferenceHall_Hall_FKHallId",
                    column: x => x.FKHallId,
                    principalSchema: "Accounts",
                    principalTable: "Hall",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "ConferenceLevelOfMediaCoverage",
            schema: "Meetings",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKServiceOfMediaCoveragId = table.Column<int>(type: "int", nullable: false),
                FKConferenceId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConferenceLevelOfMediaCoverage", x => x.Id);
                table.ForeignKey(
                    name: "FK_ConferenceLevelOfMediaCoverage_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConferenceLevelOfMediaCoverage_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConferenceLevelOfMediaCoverage_Conference_New_FKConferenceId",
                    column: x => x.FKConferenceId,
                    principalSchema: "Meetings",
                    principalTable: "Conference_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_ConferenceLevelOfMediaCoverage_Lookup_FKServiceOfMediaCoveragId",
                    column: x => x.FKServiceOfMediaCoveragId,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConferenceHall_CreationUserId",
            schema: "Meetings",
            table: "ConferenceHall",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConferenceHall_FKConferenceId",
            schema: "Meetings",
            table: "ConferenceHall",
            column: "FKConferenceId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConferenceHall_FKHallId",
            schema: "Meetings",
            table: "ConferenceHall",
            column: "FKHallId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConferenceHall_LastUpdateUserId",
            schema: "Meetings",
            table: "ConferenceHall",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConferenceLevelOfMediaCoverage_CreationUserId",
            schema: "Meetings",
            table: "ConferenceLevelOfMediaCoverage",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConferenceLevelOfMediaCoverage_FKConferenceId",
            schema: "Meetings",
            table: "ConferenceLevelOfMediaCoverage",
            column: "FKConferenceId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConferenceLevelOfMediaCoverage_FKServiceOfMediaCoveragId",
            schema: "Meetings",
            table: "ConferenceLevelOfMediaCoverage",
            column: "FKServiceOfMediaCoveragId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConferenceLevelOfMediaCoverage_LastUpdateUserId",
            schema: "Meetings",
            table: "ConferenceLevelOfMediaCoverage",
            column: "LastUpdateUserId"
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "ConferenceHall", schema: "Meetings");

        migrationBuilder.DropTable(name: "ConferenceLevelOfMediaCoverage", schema: "Meetings");

        migrationBuilder.RenameColumn(
            name: "EditReason",
            schema: "Meetings",
            table: "Workshop_Modification",
            newName: "Note"
        );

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

        migrationBuilder.AlterColumn<DateTime>(
            name: "IssueAppointment",
            schema: "Meetings",
            table: "Workshop_New",
            type: "datetime2",
            nullable: false,
            oldClrType: typeof(TimeOnly),
            oldType: "time"
        );

        migrationBuilder.AlterColumn<DateTime>(
            name: "DueAppointment",
            schema: "Meetings",
            table: "Workshop_New",
            type: "datetime2",
            nullable: false,
            oldClrType: typeof(TimeOnly),
            oldType: "time"
        );

        migrationBuilder.AddColumn<int>(
            name: "FKParentRequestId",
            schema: "Meetings",
            table: "Workshop_New",
            type: "int",
            nullable: true
        );

        migrationBuilder.AlterColumn<double>(
            name: "NumberRegions",
            schema: "Meetings",
            table: "Workshop_Modification",
            type: "float",
            nullable: false,
            defaultValue: 0.0,
            oldClrType: typeof(double),
            oldType: "float",
            oldNullable: true
        );

        migrationBuilder.AddColumn<decimal>(
            name: "AmountOfRentedSpace",
            schema: "Meetings",
            table: "Workshop_Modification",
            type: "decimal(18,2)",
            nullable: true
        );

        migrationBuilder.AddColumn<string>(
            name: "EditResone",
            schema: "Meetings",
            table: "Workshop_Modification",
            type: "nvarchar(4000)",
            maxLength: 4000,
            nullable: false,
            defaultValue: ""
        );

        migrationBuilder.AddColumn<decimal>(
            name: "EventVenueSpace",
            schema: "Meetings",
            table: "Workshop_Modification",
            type: "decimal(18,2)",
            nullable: true
        );

        migrationBuilder.AddColumn<string>(
            name: "LocationDescription",
            schema: "Meetings",
            table: "Workshop_Modification",
            type: "nvarchar(max)",
            nullable: true
        );

        migrationBuilder.AddColumn<string>(
            name: "LocationLink",
            schema: "Meetings",
            table: "Workshop_Modification",
            type: "nvarchar(max)",
            nullable: true
        );

        migrationBuilder.AddColumn<string>(
            name: "Neighborhood",
            schema: "Meetings",
            table: "Workshop_Modification",
            type: "nvarchar(max)",
            nullable: true
        );

        migrationBuilder.AddColumn<int>(
            name: "NumberOfDisplayAreas",
            schema: "Meetings",
            table: "Workshop_Modification",
            type: "int",
            nullable: true
        );

        migrationBuilder.AddColumn<string>(
            name: "Street",
            schema: "Meetings",
            table: "Workshop_Modification",
            type: "nvarchar(max)",
            nullable: true
        );

        migrationBuilder.AlterColumn<DateTime>(
            name: "IssueAppointment",
            schema: "Meetings",
            table: "Conference_New",
            type: "datetime2",
            nullable: false,
            oldClrType: typeof(TimeOnly),
            oldType: "time"
        );

        migrationBuilder.AlterColumn<DateTime>(
            name: "DueAppointment",
            schema: "Meetings",
            table: "Conference_New",
            type: "datetime2",
            nullable: false,
            oldClrType: typeof(TimeOnly),
            oldType: "time"
        );

        migrationBuilder.AddColumn<int>(
            name: "FKParentRequestId",
            schema: "Meetings",
            table: "Conference_New",
            type: "int",
            nullable: true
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
}
