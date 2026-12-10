using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class addingAttendeesColumnsForSummit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "InternationalMenAttendeesNumber",
                schema: "Summit",
                table: "Seminar_New",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "InternationalWomenAttendeesNumber",
                schema: "Summit",
                table: "Seminar_New",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "LocalMenAttendeesNumber",
                schema: "Summit",
                table: "Seminar_New",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "LocalWomenAttendeesNumber",
                schema: "Summit",
                table: "Seminar_New",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "InternationalMenAttendeesNumber",
                schema: "Summit",
                table: "Forum_New",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "InternationalWomenAttendeesNumber",
                schema: "Summit",
                table: "Forum_New",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "LocalMenAttendeesNumber",
                schema: "Summit",
                table: "Forum_New",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "LocalWomenAttendeesNumber",
                schema: "Summit",
                table: "Forum_New",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "InternationalMenAttendeesNumber",
                schema: "Summit",
                table: "Conference_New",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "InternationalWomenAttendeesNumber",
                schema: "Summit",
                table: "Conference_New",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "LocalMenAttendeesNumber",
                schema: "Summit",
                table: "Conference_New",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "LocalWomenAttendeesNumber",
                schema: "Summit",
                table: "Conference_New",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "InternationalMenAttendeesNumber",
                schema: "Summit",
                table: "AccompanyingConsumptive_New",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "InternationalWomenAttendeesNumber",
                schema: "Summit",
                table: "AccompanyingConsumptive_New",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "LocalMenAttendeesNumber",
                schema: "Summit",
                table: "AccompanyingConsumptive_New",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "LocalWomenAttendeesNumber",
                schema: "Summit",
                table: "AccompanyingConsumptive_New",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "InternationalMenAttendeesNumber",
                schema: "Summit",
                table: "AccompanyingCommercial_New",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "InternationalWomenAttendeesNumber",
                schema: "Summit",
                table: "AccompanyingCommercial_New",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "LocalMenAttendeesNumber",
                schema: "Summit",
                table: "AccompanyingCommercial_New",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "LocalWomenAttendeesNumber",
                schema: "Summit",
                table: "AccompanyingCommercial_New",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "InternationalMenAttendeesNumber",
                schema: "Summit",
                table: "Seminar_New");

            migrationBuilder.DropColumn(
                name: "InternationalWomenAttendeesNumber",
                schema: "Summit",
                table: "Seminar_New");

            migrationBuilder.DropColumn(
                name: "LocalMenAttendeesNumber",
                schema: "Summit",
                table: "Seminar_New");

            migrationBuilder.DropColumn(
                name: "LocalWomenAttendeesNumber",
                schema: "Summit",
                table: "Seminar_New");

            migrationBuilder.DropColumn(
                name: "InternationalMenAttendeesNumber",
                schema: "Summit",
                table: "Forum_New");

            migrationBuilder.DropColumn(
                name: "InternationalWomenAttendeesNumber",
                schema: "Summit",
                table: "Forum_New");

            migrationBuilder.DropColumn(
                name: "LocalMenAttendeesNumber",
                schema: "Summit",
                table: "Forum_New");

            migrationBuilder.DropColumn(
                name: "LocalWomenAttendeesNumber",
                schema: "Summit",
                table: "Forum_New");

            migrationBuilder.DropColumn(
                name: "InternationalMenAttendeesNumber",
                schema: "Summit",
                table: "Conference_New");

            migrationBuilder.DropColumn(
                name: "InternationalWomenAttendeesNumber",
                schema: "Summit",
                table: "Conference_New");

            migrationBuilder.DropColumn(
                name: "LocalMenAttendeesNumber",
                schema: "Summit",
                table: "Conference_New");

            migrationBuilder.DropColumn(
                name: "LocalWomenAttendeesNumber",
                schema: "Summit",
                table: "Conference_New");

            migrationBuilder.DropColumn(
                name: "InternationalMenAttendeesNumber",
                schema: "Summit",
                table: "AccompanyingConsumptive_New");

            migrationBuilder.DropColumn(
                name: "InternationalWomenAttendeesNumber",
                schema: "Summit",
                table: "AccompanyingConsumptive_New");

            migrationBuilder.DropColumn(
                name: "LocalMenAttendeesNumber",
                schema: "Summit",
                table: "AccompanyingConsumptive_New");

            migrationBuilder.DropColumn(
                name: "LocalWomenAttendeesNumber",
                schema: "Summit",
                table: "AccompanyingConsumptive_New");

            migrationBuilder.DropColumn(
                name: "InternationalMenAttendeesNumber",
                schema: "Summit",
                table: "AccompanyingCommercial_New");

            migrationBuilder.DropColumn(
                name: "InternationalWomenAttendeesNumber",
                schema: "Summit",
                table: "AccompanyingCommercial_New");

            migrationBuilder.DropColumn(
                name: "LocalMenAttendeesNumber",
                schema: "Summit",
                table: "AccompanyingCommercial_New");

            migrationBuilder.DropColumn(
                name: "LocalWomenAttendeesNumber",
                schema: "Summit",
                table: "AccompanyingCommercial_New");
        }
    }
}
