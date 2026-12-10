using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class addTermsAndConditionsForSummit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AccompanyingCommercialHall_Hall_HallId",
                schema: "Summit",
                table: "AccompanyingCommercialHall");

            migrationBuilder.DropForeignKey(
                name: "FK_AccompanyingConsumptiveHall_Hall_HallId",
                schema: "Summit",
                table: "AccompanyingConsumptiveHall");

            migrationBuilder.DropForeignKey(
                name: "FK_ConferenceHall_Hall_HallId",
                schema: "Summit",
                table: "ConferenceHall");

            migrationBuilder.DropForeignKey(
                name: "FK_ForumHall_Hall_HallId",
                schema: "Summit",
                table: "ForumHall");

            migrationBuilder.DropForeignKey(
                name: "FK_SeminarHall_Hall_HallId",
                schema: "Summit",
                table: "SeminarHall");

            migrationBuilder.DropIndex(
                name: "IX_SeminarHall_HallId",
                schema: "Summit",
                table: "SeminarHall");

            migrationBuilder.DropIndex(
                name: "IX_ForumHall_HallId",
                schema: "Summit",
                table: "ForumHall");

            migrationBuilder.DropIndex(
                name: "IX_ConferenceHall_HallId",
                schema: "Summit",
                table: "ConferenceHall");

            migrationBuilder.DropIndex(
                name: "IX_AccompanyingConsumptiveHall_HallId",
                schema: "Summit",
                table: "AccompanyingConsumptiveHall");

            migrationBuilder.DropIndex(
                name: "IX_AccompanyingCommercialHall_HallId",
                schema: "Summit",
                table: "AccompanyingCommercialHall");

            migrationBuilder.DropColumn(
                name: "HallId",
                schema: "Summit",
                table: "SeminarHall");

            migrationBuilder.DropColumn(
                name: "HallId",
                schema: "Summit",
                table: "ForumHall");

            migrationBuilder.DropColumn(
                name: "HallId",
                schema: "Summit",
                table: "ConferenceHall");

            migrationBuilder.DropColumn(
                name: "HallId",
                schema: "Summit",
                table: "AccompanyingConsumptiveHall");

            migrationBuilder.DropColumn(
                name: "HallId",
                schema: "Summit",
                table: "AccompanyingCommercialHall");

            migrationBuilder.AddColumn<bool>(
                name: "AddedToElectronicPortalCalendar",
                schema: "Summit",
                table: "Seminar_New",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "AgreeToTermsAndConditions",
                schema: "Summit",
                table: "Seminar_New",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "ConfirmInformationAccuracy",
                schema: "Summit",
                table: "Seminar_New",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsFeesNonRefundableAfterApproval",
                schema: "Summit",
                table: "Seminar_New",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "AddedToElectronicPortalCalendar",
                schema: "Summit",
                table: "Forum_New",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "AgreeToTermsAndConditions",
                schema: "Summit",
                table: "Forum_New",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "ConfirmInformationAccuracy",
                schema: "Summit",
                table: "Forum_New",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsFeesNonRefundableAfterApproval",
                schema: "Summit",
                table: "Forum_New",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "AddedToElectronicPortalCalendar",
                schema: "Summit",
                table: "Conference_New",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "AgreeToTermsAndConditions",
                schema: "Summit",
                table: "Conference_New",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "ConfirmInformationAccuracy",
                schema: "Summit",
                table: "Conference_New",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsFeesNonRefundableAfterApproval",
                schema: "Summit",
                table: "Conference_New",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "AddedToElectronicPortalCalendar",
                schema: "Summit",
                table: "AccompanyingConsumptive_New",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "AgreeToTermsAndConditions",
                schema: "Summit",
                table: "AccompanyingConsumptive_New",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "ConfirmInformationAccuracy",
                schema: "Summit",
                table: "AccompanyingConsumptive_New",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsFeesNonRefundableAfterApproval",
                schema: "Summit",
                table: "AccompanyingConsumptive_New",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "AddedToElectronicPortalCalendar",
                schema: "Summit",
                table: "AccompanyingCommercial_New",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "AgreeToTermsAndConditions",
                schema: "Summit",
                table: "AccompanyingCommercial_New",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "ConfirmInformationAccuracy",
                schema: "Summit",
                table: "AccompanyingCommercial_New",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsFeesNonRefundableAfterApproval",
                schema: "Summit",
                table: "AccompanyingCommercial_New",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_SeminarHall_FKHallId",
                schema: "Summit",
                table: "SeminarHall",
                column: "FKHallId");

            migrationBuilder.CreateIndex(
                name: "IX_ForumHall_FKHallId",
                schema: "Summit",
                table: "ForumHall",
                column: "FKHallId");

            migrationBuilder.CreateIndex(
                name: "IX_ConferenceHall_FKHallId",
                schema: "Summit",
                table: "ConferenceHall",
                column: "FKHallId");

            migrationBuilder.CreateIndex(
                name: "IX_AccompanyingConsumptiveHall_FKHallId",
                schema: "Summit",
                table: "AccompanyingConsumptiveHall",
                column: "FKHallId");

            migrationBuilder.CreateIndex(
                name: "IX_AccompanyingCommercialHall_FKHallId",
                schema: "Summit",
                table: "AccompanyingCommercialHall",
                column: "FKHallId");

            migrationBuilder.AddForeignKey(
                name: "FK_AccompanyingCommercialHall_Hall_FKHallId",
                schema: "Summit",
                table: "AccompanyingCommercialHall",
                column: "FKHallId",
                principalSchema: "Accounts",
                principalTable: "Hall",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AccompanyingConsumptiveHall_Hall_FKHallId",
                schema: "Summit",
                table: "AccompanyingConsumptiveHall",
                column: "FKHallId",
                principalSchema: "Accounts",
                principalTable: "Hall",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ConferenceHall_Hall_FKHallId",
                schema: "Summit",
                table: "ConferenceHall",
                column: "FKHallId",
                principalSchema: "Accounts",
                principalTable: "Hall",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ForumHall_Hall_FKHallId",
                schema: "Summit",
                table: "ForumHall",
                column: "FKHallId",
                principalSchema: "Accounts",
                principalTable: "Hall",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SeminarHall_Hall_FKHallId",
                schema: "Summit",
                table: "SeminarHall",
                column: "FKHallId",
                principalSchema: "Accounts",
                principalTable: "Hall",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AccompanyingCommercialHall_Hall_FKHallId",
                schema: "Summit",
                table: "AccompanyingCommercialHall");

            migrationBuilder.DropForeignKey(
                name: "FK_AccompanyingConsumptiveHall_Hall_FKHallId",
                schema: "Summit",
                table: "AccompanyingConsumptiveHall");

            migrationBuilder.DropForeignKey(
                name: "FK_ConferenceHall_Hall_FKHallId",
                schema: "Summit",
                table: "ConferenceHall");

            migrationBuilder.DropForeignKey(
                name: "FK_ForumHall_Hall_FKHallId",
                schema: "Summit",
                table: "ForumHall");

            migrationBuilder.DropForeignKey(
                name: "FK_SeminarHall_Hall_FKHallId",
                schema: "Summit",
                table: "SeminarHall");

            migrationBuilder.DropIndex(
                name: "IX_SeminarHall_FKHallId",
                schema: "Summit",
                table: "SeminarHall");

            migrationBuilder.DropIndex(
                name: "IX_ForumHall_FKHallId",
                schema: "Summit",
                table: "ForumHall");

            migrationBuilder.DropIndex(
                name: "IX_ConferenceHall_FKHallId",
                schema: "Summit",
                table: "ConferenceHall");

            migrationBuilder.DropIndex(
                name: "IX_AccompanyingConsumptiveHall_FKHallId",
                schema: "Summit",
                table: "AccompanyingConsumptiveHall");

            migrationBuilder.DropIndex(
                name: "IX_AccompanyingCommercialHall_FKHallId",
                schema: "Summit",
                table: "AccompanyingCommercialHall");

            migrationBuilder.DropColumn(
                name: "AddedToElectronicPortalCalendar",
                schema: "Summit",
                table: "Seminar_New");

            migrationBuilder.DropColumn(
                name: "AgreeToTermsAndConditions",
                schema: "Summit",
                table: "Seminar_New");

            migrationBuilder.DropColumn(
                name: "ConfirmInformationAccuracy",
                schema: "Summit",
                table: "Seminar_New");

            migrationBuilder.DropColumn(
                name: "IsFeesNonRefundableAfterApproval",
                schema: "Summit",
                table: "Seminar_New");

            migrationBuilder.DropColumn(
                name: "AddedToElectronicPortalCalendar",
                schema: "Summit",
                table: "Forum_New");

            migrationBuilder.DropColumn(
                name: "AgreeToTermsAndConditions",
                schema: "Summit",
                table: "Forum_New");

            migrationBuilder.DropColumn(
                name: "ConfirmInformationAccuracy",
                schema: "Summit",
                table: "Forum_New");

            migrationBuilder.DropColumn(
                name: "IsFeesNonRefundableAfterApproval",
                schema: "Summit",
                table: "Forum_New");

            migrationBuilder.DropColumn(
                name: "AddedToElectronicPortalCalendar",
                schema: "Summit",
                table: "Conference_New");

            migrationBuilder.DropColumn(
                name: "AgreeToTermsAndConditions",
                schema: "Summit",
                table: "Conference_New");

            migrationBuilder.DropColumn(
                name: "ConfirmInformationAccuracy",
                schema: "Summit",
                table: "Conference_New");

            migrationBuilder.DropColumn(
                name: "IsFeesNonRefundableAfterApproval",
                schema: "Summit",
                table: "Conference_New");

            migrationBuilder.DropColumn(
                name: "AddedToElectronicPortalCalendar",
                schema: "Summit",
                table: "AccompanyingConsumptive_New");

            migrationBuilder.DropColumn(
                name: "AgreeToTermsAndConditions",
                schema: "Summit",
                table: "AccompanyingConsumptive_New");

            migrationBuilder.DropColumn(
                name: "ConfirmInformationAccuracy",
                schema: "Summit",
                table: "AccompanyingConsumptive_New");

            migrationBuilder.DropColumn(
                name: "IsFeesNonRefundableAfterApproval",
                schema: "Summit",
                table: "AccompanyingConsumptive_New");

            migrationBuilder.DropColumn(
                name: "AddedToElectronicPortalCalendar",
                schema: "Summit",
                table: "AccompanyingCommercial_New");

            migrationBuilder.DropColumn(
                name: "AgreeToTermsAndConditions",
                schema: "Summit",
                table: "AccompanyingCommercial_New");

            migrationBuilder.DropColumn(
                name: "ConfirmInformationAccuracy",
                schema: "Summit",
                table: "AccompanyingCommercial_New");

            migrationBuilder.DropColumn(
                name: "IsFeesNonRefundableAfterApproval",
                schema: "Summit",
                table: "AccompanyingCommercial_New");

            migrationBuilder.AddColumn<int>(
                name: "HallId",
                schema: "Summit",
                table: "SeminarHall",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "HallId",
                schema: "Summit",
                table: "ForumHall",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "HallId",
                schema: "Summit",
                table: "ConferenceHall",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "HallId",
                schema: "Summit",
                table: "AccompanyingConsumptiveHall",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "HallId",
                schema: "Summit",
                table: "AccompanyingCommercialHall",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_SeminarHall_HallId",
                schema: "Summit",
                table: "SeminarHall",
                column: "HallId");

            migrationBuilder.CreateIndex(
                name: "IX_ForumHall_HallId",
                schema: "Summit",
                table: "ForumHall",
                column: "HallId");

            migrationBuilder.CreateIndex(
                name: "IX_ConferenceHall_HallId",
                schema: "Summit",
                table: "ConferenceHall",
                column: "HallId");

            migrationBuilder.CreateIndex(
                name: "IX_AccompanyingConsumptiveHall_HallId",
                schema: "Summit",
                table: "AccompanyingConsumptiveHall",
                column: "HallId");

            migrationBuilder.CreateIndex(
                name: "IX_AccompanyingCommercialHall_HallId",
                schema: "Summit",
                table: "AccompanyingCommercialHall",
                column: "HallId");

            migrationBuilder.AddForeignKey(
                name: "FK_AccompanyingCommercialHall_Hall_HallId",
                schema: "Summit",
                table: "AccompanyingCommercialHall",
                column: "HallId",
                principalSchema: "Accounts",
                principalTable: "Hall",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AccompanyingConsumptiveHall_Hall_HallId",
                schema: "Summit",
                table: "AccompanyingConsumptiveHall",
                column: "HallId",
                principalSchema: "Accounts",
                principalTable: "Hall",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ConferenceHall_Hall_HallId",
                schema: "Summit",
                table: "ConferenceHall",
                column: "HallId",
                principalSchema: "Accounts",
                principalTable: "Hall",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ForumHall_Hall_HallId",
                schema: "Summit",
                table: "ForumHall",
                column: "HallId",
                principalSchema: "Accounts",
                principalTable: "Hall",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SeminarHall_Hall_HallId",
                schema: "Summit",
                table: "SeminarHall",
                column: "HallId",
                principalSchema: "Accounts",
                principalTable: "Hall",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
