using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class add_migrations_speakers_new_version : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Speaker_Lookup_FKSpecialityId",
                schema: "Accounts",
                table: "Speaker"
            );

            migrationBuilder.DropForeignKey(
                name: "FK_Speaker_Lookup_FkDocumentTypeId",
                schema: "Accounts",
                table: "Speaker"
            );

            migrationBuilder.DropColumn(name: "DocumentNumber", schema: "Accounts", table: "Speaker");

            migrationBuilder.DropColumn(name: "Nationality", schema: "Accounts", table: "Speaker");

            migrationBuilder.DropColumn(name: "ResidenceCountry", schema: "Accounts", table: "Speaker");

            migrationBuilder.RenameColumn(
                name: "FkCityId",
                schema: "Accounts",
                table: "SpeakerEvent",
                newName: "FkCountryId"
            );

            migrationBuilder.RenameColumn(
                name: "SaudiCitizen",
                schema: "Accounts",
                table: "Speaker",
                newName: "HasOldActivitiesAsSpeaker"
            );

            migrationBuilder.RenameColumn(name: "PhotoId", schema: "Accounts", table: "Speaker", newName: "Speciality");

            migrationBuilder.RenameColumn(
                name: "FkDocumentTypeId",
                schema: "Accounts",
                table: "Speaker",
                newName: "FkResidenceCountryId"
            );

            migrationBuilder.RenameColumn(
                name: "FKSpecialityId",
                schema: "Accounts",
                table: "Speaker",
                newName: "FkNationalityId"
            );

            migrationBuilder.RenameIndex(
                name: "IX_Speaker_FKSpecialityId",
                schema: "Accounts",
                table: "Speaker",
                newName: "IX_Speaker_FkNationalityId"
            );

            migrationBuilder.RenameIndex(
                name: "IX_Speaker_FkDocumentTypeId",
                schema: "Accounts",
                table: "Speaker",
                newName: "IX_Speaker_FkResidenceCountryId"
            );

            migrationBuilder.AlterColumn<string>(
                name: "Phone",
                schema: "Accounts",
                table: "Speaker",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50
            );

            migrationBuilder.AlterColumn<int>(
                name: "FkEducationLevelId",
                schema: "Accounts",
                table: "Speaker",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int"
            );

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                schema: "Accounts",
                table: "Speaker",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100
            );

            migrationBuilder.AddColumn<DateTime>(
                name: "BirthDate",
                schema: "Accounts",
                table: "Speaker",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
            );

            migrationBuilder.AddColumn<int>(
                name: "FkCityId",
                schema: "Accounts",
                table: "Speaker",
                type: "int",
                nullable: true
            );

            migrationBuilder.AddColumn<int>(
                name: "FkGenderId",
                schema: "Accounts",
                table: "Speaker",
                type: "int",
                nullable: true
            );

            migrationBuilder.AddColumn<int>(
                name: "FkRegionId",
                schema: "Accounts",
                table: "Speaker",
                type: "int",
                nullable: true
            );

            migrationBuilder.AddColumn<string>(
                name: "LicenseDocId",
                schema: "Accounts",
                table: "Speaker",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: ""
            );

            migrationBuilder.CreateIndex(
                name: "IX_SpeakerEvent_FkCountryId",
                schema: "Accounts",
                table: "SpeakerEvent",
                column: "FkCountryId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Speaker_FkCityId",
                schema: "Accounts",
                table: "Speaker",
                column: "FkCityId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Speaker_FkGenderId",
                schema: "Accounts",
                table: "Speaker",
                column: "FkGenderId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Speaker_FkRegionId",
                schema: "Accounts",
                table: "Speaker",
                column: "FkRegionId"
            );

            migrationBuilder.AddForeignKey(
                name: "FK_Speaker_Lookup_FkCityId",
                schema: "Accounts",
                table: "Speaker",
                column: "FkCityId",
                principalSchema: "Lookup",
                principalTable: "Lookup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict
            );

            migrationBuilder.AddForeignKey(
                name: "FK_Speaker_Lookup_FkGenderId",
                schema: "Accounts",
                table: "Speaker",
                column: "FkGenderId",
                principalSchema: "Lookup",
                principalTable: "Lookup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict
            );

            migrationBuilder.AddForeignKey(
                name: "FK_Speaker_Lookup_FkNationalityId",
                schema: "Accounts",
                table: "Speaker",
                column: "FkNationalityId",
                principalSchema: "Lookup",
                principalTable: "Lookup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict
            );

            migrationBuilder.AddForeignKey(
                name: "FK_Speaker_Lookup_FkRegionId",
                schema: "Accounts",
                table: "Speaker",
                column: "FkRegionId",
                principalSchema: "Lookup",
                principalTable: "Lookup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict
            );

            migrationBuilder.AddForeignKey(
                name: "FK_Speaker_Lookup_FkResidenceCountryId",
                schema: "Accounts",
                table: "Speaker",
                column: "FkResidenceCountryId",
                principalSchema: "Lookup",
                principalTable: "Lookup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict
            );

            migrationBuilder.AddForeignKey(
                name: "FK_SpeakerEvent_Lookup_FkCountryId",
                schema: "Accounts",
                table: "SpeakerEvent",
                column: "FkCountryId",
                principalSchema: "Lookup",
                principalTable: "Lookup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(name: "FK_Speaker_Lookup_FkCityId", schema: "Accounts", table: "Speaker");

            migrationBuilder.DropForeignKey(name: "FK_Speaker_Lookup_FkGenderId", schema: "Accounts", table: "Speaker");

            migrationBuilder.DropForeignKey(
                name: "FK_Speaker_Lookup_FkNationalityId",
                schema: "Accounts",
                table: "Speaker"
            );

            migrationBuilder.DropForeignKey(name: "FK_Speaker_Lookup_FkRegionId", schema: "Accounts", table: "Speaker");

            migrationBuilder.DropForeignKey(
                name: "FK_Speaker_Lookup_FkResidenceCountryId",
                schema: "Accounts",
                table: "Speaker"
            );

            migrationBuilder.DropForeignKey(
                name: "FK_SpeakerEvent_Lookup_FkCountryId",
                schema: "Accounts",
                table: "SpeakerEvent"
            );

            migrationBuilder.DropIndex(name: "IX_SpeakerEvent_FkCountryId", schema: "Accounts", table: "SpeakerEvent");

            migrationBuilder.DropIndex(name: "IX_Speaker_FkCityId", schema: "Accounts", table: "Speaker");

            migrationBuilder.DropIndex(name: "IX_Speaker_FkGenderId", schema: "Accounts", table: "Speaker");

            migrationBuilder.DropIndex(name: "IX_Speaker_FkRegionId", schema: "Accounts", table: "Speaker");

            migrationBuilder.DropColumn(name: "BirthDate", schema: "Accounts", table: "Speaker");

            migrationBuilder.DropColumn(name: "FkCityId", schema: "Accounts", table: "Speaker");

            migrationBuilder.DropColumn(name: "FkGenderId", schema: "Accounts", table: "Speaker");

            migrationBuilder.DropColumn(name: "FkRegionId", schema: "Accounts", table: "Speaker");

            migrationBuilder.DropColumn(name: "LicenseDocId", schema: "Accounts", table: "Speaker");

            migrationBuilder.RenameColumn(
                name: "FkCountryId",
                schema: "Accounts",
                table: "SpeakerEvent",
                newName: "FkCityId"
            );

            migrationBuilder.RenameColumn(name: "Speciality", schema: "Accounts", table: "Speaker", newName: "PhotoId");

            migrationBuilder.RenameColumn(
                name: "HasOldActivitiesAsSpeaker",
                schema: "Accounts",
                table: "Speaker",
                newName: "SaudiCitizen"
            );

            migrationBuilder.RenameColumn(
                name: "FkResidenceCountryId",
                schema: "Accounts",
                table: "Speaker",
                newName: "FkDocumentTypeId"
            );

            migrationBuilder.RenameColumn(
                name: "FkNationalityId",
                schema: "Accounts",
                table: "Speaker",
                newName: "FKSpecialityId"
            );

            migrationBuilder.RenameIndex(
                name: "IX_Speaker_FkResidenceCountryId",
                schema: "Accounts",
                table: "Speaker",
                newName: "IX_Speaker_FkDocumentTypeId"
            );

            migrationBuilder.RenameIndex(
                name: "IX_Speaker_FkNationalityId",
                schema: "Accounts",
                table: "Speaker",
                newName: "IX_Speaker_FKSpecialityId"
            );

            migrationBuilder.AlterColumn<string>(
                name: "Phone",
                schema: "Accounts",
                table: "Speaker",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)"
            );

            migrationBuilder.AlterColumn<int>(
                name: "FkEducationLevelId",
                schema: "Accounts",
                table: "Speaker",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true
            );

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                schema: "Accounts",
                table: "Speaker",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)"
            );

            migrationBuilder.AddColumn<string>(
                name: "DocumentNumber",
                schema: "Accounts",
                table: "Speaker",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                defaultValue: ""
            );

            migrationBuilder.AddColumn<string>(
                name: "Nationality",
                schema: "Accounts",
                table: "Speaker",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: ""
            );

            migrationBuilder.AddColumn<string>(
                name: "ResidenceCountry",
                schema: "Accounts",
                table: "Speaker",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: ""
            );

            migrationBuilder.AddForeignKey(
                name: "FK_Speaker_Lookup_FKSpecialityId",
                schema: "Accounts",
                table: "Speaker",
                column: "FKSpecialityId",
                principalSchema: "Lookup",
                principalTable: "Lookup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict
            );

            migrationBuilder.AddForeignKey(
                name: "FK_Speaker_Lookup_FkDocumentTypeId",
                schema: "Accounts",
                table: "Speaker",
                column: "FkDocumentTypeId",
                principalSchema: "Lookup",
                principalTable: "Lookup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict
            );
        }
    }
}
