using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class applyChangesForAllSummitExternalSpeaker : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Email",
                schema: "Summit",
                table: "SeminarExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "MobileNumber",
                schema: "Summit",
                table: "SeminarExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "Email",
                schema: "Summit",
                table: "ForumExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "MobileNumber",
                schema: "Summit",
                table: "ForumExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "Email",
                schema: "Summit",
                table: "ConferenceExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "MobileNumber",
                schema: "Summit",
                table: "ConferenceExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "Email",
                schema: "Summit",
                table: "AccompanyingConsumptiveExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "MobileNumber",
                schema: "Summit",
                table: "AccompanyingConsumptiveExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "Email",
                schema: "Summit",
                table: "AccompanyingCommercialExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "MobileNumber",
                schema: "Summit",
                table: "AccompanyingCommercialExternalSpeaker");

            migrationBuilder.AddColumn<string>(
                name: "Gender",
                schema: "Summit",
                table: "SeminarExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Gender",
                schema: "Summit",
                table: "ForumExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Gender",
                schema: "Summit",
                table: "ConferenceExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Gender",
                schema: "Summit",
                table: "AccompanyingConsumptiveExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Gender",
                schema: "Summit",
                table: "AccompanyingCommercialExternalSpeaker",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "ab9bf00f-18fa-42a0-ac02-a65a84d4064c",
                column: "RoleNameAr",
                value: "مسؤول التراخيص");

            migrationBuilder.UpdateData(
                schema: "Lookup",
                table: "Status",
                keyColumn: "Id",
                keyValue: 8,
                column: "NameAr",
                value: "بانتظار ارفاق موافقة الدفاع المدني أو شهادة السلامة والوقاية من الحريق");

            migrationBuilder.UpdateData(
                schema: "Lookup",
                table: "Status",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "Name", "NameAr" },
                values: new object[] { "Waiting for review the civil defense requirements.", "بإنتظار مراجعة اشتراطات الدفاع المدني" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Gender",
                schema: "Summit",
                table: "SeminarExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "Gender",
                schema: "Summit",
                table: "ForumExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "Gender",
                schema: "Summit",
                table: "ConferenceExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "Gender",
                schema: "Summit",
                table: "AccompanyingConsumptiveExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "Gender",
                schema: "Summit",
                table: "AccompanyingCommercialExternalSpeaker");

            migrationBuilder.AddColumn<string>(
                name: "Email",
                schema: "Summit",
                table: "SeminarExternalSpeaker",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "MobileNumber",
                schema: "Summit",
                table: "SeminarExternalSpeaker",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Email",
                schema: "Summit",
                table: "ForumExternalSpeaker",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "MobileNumber",
                schema: "Summit",
                table: "ForumExternalSpeaker",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Email",
                schema: "Summit",
                table: "ConferenceExternalSpeaker",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "MobileNumber",
                schema: "Summit",
                table: "ConferenceExternalSpeaker",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Email",
                schema: "Summit",
                table: "AccompanyingConsumptiveExternalSpeaker",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "MobileNumber",
                schema: "Summit",
                table: "AccompanyingConsumptiveExternalSpeaker",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Email",
                schema: "Summit",
                table: "AccompanyingCommercialExternalSpeaker",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "MobileNumber",
                schema: "Summit",
                table: "AccompanyingCommercialExternalSpeaker",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "ab9bf00f-18fa-42a0-ac02-a65a84d4064c",
                column: "RoleNameAr",
                value: "موظف التراخيص");

            migrationBuilder.UpdateData(
                schema: "Lookup",
                table: "Status",
                keyColumn: "Id",
                keyValue: 8,
                column: "NameAr",
                value: "بانتظار ارفاق رخصة الدفاع المدني ");

            migrationBuilder.UpdateData(
                schema: "Lookup",
                table: "Status",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "Name", "NameAr" },
                values: new object[] { "Waiting for the licensing official to review the civil defense requirements.", "بأنتظار مسؤول التراخيص لمراجعة اشتراطات الدفاع المدني" });
        }
    }
}
