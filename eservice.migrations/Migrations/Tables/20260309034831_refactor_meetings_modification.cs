using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class refactor_meetings_modification : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BookingAttachmentDocId",
                schema: "Meetings",
                table: "Workshop_Modification"
            );

            migrationBuilder.DropColumn(
                name: "GeneralEventPlanDocId",
                schema: "Meetings",
                table: "Workshop_Modification"
            );

            migrationBuilder.DropColumn(name: "IsActive", schema: "Meetings", table: "Workshop_Modification");

            migrationBuilder.DropColumn(
                name: "BookingAttachmentDocId",
                schema: "Meetings",
                table: "Lecture_Modification"
            );

            migrationBuilder.DropColumn(name: "DueDateGregorian", schema: "Meetings", table: "Lecture_Modification");

            migrationBuilder.DropColumn(name: "DueDateHijri", schema: "Meetings", table: "Lecture_Modification");

            migrationBuilder.DropColumn(
                name: "GeneralEventPlanDocId",
                schema: "Meetings",
                table: "Lecture_Modification"
            );

            migrationBuilder.DropColumn(name: "IsActive", schema: "Meetings", table: "Lecture_Modification");

            migrationBuilder.DropColumn(name: "LectureDate", schema: "Meetings", table: "Lecture_Modification");

            migrationBuilder.DropColumn(
                name: "BookingAttachmentDocId",
                schema: "Meetings",
                table: "Internship_Modification"
            );

            migrationBuilder.DropColumn(
                name: "GeneralEventPlanDocId",
                schema: "Meetings",
                table: "Internship_Modification"
            );

            migrationBuilder.DropColumn(name: "IsActive", schema: "Meetings", table: "Internship_Modification");

            migrationBuilder.DropColumn(
                name: "BookingAttachmentDocId",
                schema: "Meetings",
                table: "Gathering_Modification"
            );

            migrationBuilder.DropColumn(
                name: "GeneralEventPlanDocId",
                schema: "Meetings",
                table: "Gathering_Modification"
            );

            migrationBuilder.DropColumn(name: "IsActive", schema: "Meetings", table: "Gathering_Modification");

            migrationBuilder.RenameColumn(
                name: "LectureDate",
                schema: "Meetings",
                table: "Lecture_New",
                newName: "IssueDateGregorian"
            );

            migrationBuilder.AddColumn<string>(
                name: "IssueDateHijri",
                schema: "Meetings",
                table: "Lecture_New",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: ""
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(name: "IssueDateHijri", schema: "Meetings", table: "Lecture_New");

            migrationBuilder.RenameColumn(
                name: "IssueDateGregorian",
                schema: "Meetings",
                table: "Lecture_New",
                newName: "LectureDate"
            );

            migrationBuilder.AddColumn<string>(
                name: "BookingAttachmentDocId",
                schema: "Meetings",
                table: "Workshop_Modification",
                type: "nvarchar(max)",
                nullable: true
            );

            migrationBuilder.AddColumn<string>(
                name: "GeneralEventPlanDocId",
                schema: "Meetings",
                table: "Workshop_Modification",
                type: "nvarchar(max)",
                nullable: true
            );

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                schema: "Meetings",
                table: "Workshop_Modification",
                type: "bit",
                nullable: false,
                defaultValue: false
            );

            migrationBuilder.AddColumn<string>(
                name: "BookingAttachmentDocId",
                schema: "Meetings",
                table: "Lecture_Modification",
                type: "nvarchar(max)",
                nullable: true
            );

            migrationBuilder.AddColumn<DateTime>(
                name: "DueDateGregorian",
                schema: "Meetings",
                table: "Lecture_Modification",
                type: "datetime2",
                nullable: true
            );

            migrationBuilder.AddColumn<string>(
                name: "DueDateHijri",
                schema: "Meetings",
                table: "Lecture_Modification",
                type: "nvarchar(max)",
                nullable: true
            );

            migrationBuilder.AddColumn<string>(
                name: "GeneralEventPlanDocId",
                schema: "Meetings",
                table: "Lecture_Modification",
                type: "nvarchar(max)",
                nullable: true
            );

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                schema: "Meetings",
                table: "Lecture_Modification",
                type: "bit",
                nullable: false,
                defaultValue: false
            );

            migrationBuilder.AddColumn<DateTime>(
                name: "LectureDate",
                schema: "Meetings",
                table: "Lecture_Modification",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
            );

            migrationBuilder.AddColumn<string>(
                name: "BookingAttachmentDocId",
                schema: "Meetings",
                table: "Internship_Modification",
                type: "nvarchar(max)",
                nullable: true
            );

            migrationBuilder.AddColumn<string>(
                name: "GeneralEventPlanDocId",
                schema: "Meetings",
                table: "Internship_Modification",
                type: "nvarchar(max)",
                nullable: true
            );

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                schema: "Meetings",
                table: "Internship_Modification",
                type: "bit",
                nullable: false,
                defaultValue: false
            );

            migrationBuilder.AddColumn<string>(
                name: "BookingAttachmentDocId",
                schema: "Meetings",
                table: "Gathering_Modification",
                type: "nvarchar(max)",
                nullable: true
            );

            migrationBuilder.AddColumn<string>(
                name: "GeneralEventPlanDocId",
                schema: "Meetings",
                table: "Gathering_Modification",
                type: "nvarchar(max)",
                nullable: true
            );

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                schema: "Meetings",
                table: "Gathering_Modification",
                type: "bit",
                nullable: false,
                defaultValue: false
            );
        }
    }
}
