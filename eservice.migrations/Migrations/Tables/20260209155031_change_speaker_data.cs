using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class change_speaker_data : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Speaker_Lookup_FKSpecialityId",
                schema: "Accounts",
                table: "Speaker");

            migrationBuilder.DropColumn(
                name: "EducationLevel",
                schema: "Accounts",
                table: "Speaker");

            migrationBuilder.AlterColumn<string>(
                name: "SSN",
                schema: "Accounts",
                table: "Speaker",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "FullNameEn",
                schema: "Accounts",
                table: "Speaker",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "FullNameAr",
                schema: "Accounts",
                table: "Speaker",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AddColumn<string>(
                name: "DocumentNumber",
                schema: "Accounts",
                table: "Speaker",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "FkDocumentTypeId",
                schema: "Accounts",
                table: "Speaker",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "FkEducationLevelId",
                schema: "Accounts",
                table: "Speaker",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "PhotoId",
                schema: "Accounts",
                table: "Speaker",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "SaudiCitizen",
                schema: "Accounts",
                table: "Speaker",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_Speaker_FkDocumentTypeId",
                schema: "Accounts",
                table: "Speaker",
                column: "FkDocumentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Speaker_FkEducationLevelId",
                schema: "Accounts",
                table: "Speaker",
                column: "FkEducationLevelId");

            migrationBuilder.AddForeignKey(
                name: "FK_Speaker_Lookup_FKSpecialityId",
                schema: "Accounts",
                table: "Speaker",
                column: "FKSpecialityId",
                principalSchema: "Lookup",
                principalTable: "Lookup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Speaker_Lookup_FkDocumentTypeId",
                schema: "Accounts",
                table: "Speaker",
                column: "FkDocumentTypeId",
                principalSchema: "Lookup",
                principalTable: "Lookup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Speaker_Lookup_FkEducationLevelId",
                schema: "Accounts",
                table: "Speaker",
                column: "FkEducationLevelId",
                principalSchema: "Lookup",
                principalTable: "Lookup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Speaker_Lookup_FKSpecialityId",
                schema: "Accounts",
                table: "Speaker");

            migrationBuilder.DropForeignKey(
                name: "FK_Speaker_Lookup_FkDocumentTypeId",
                schema: "Accounts",
                table: "Speaker");

            migrationBuilder.DropForeignKey(
                name: "FK_Speaker_Lookup_FkEducationLevelId",
                schema: "Accounts",
                table: "Speaker");

            migrationBuilder.DropIndex(
                name: "IX_Speaker_FkDocumentTypeId",
                schema: "Accounts",
                table: "Speaker");

            migrationBuilder.DropIndex(
                name: "IX_Speaker_FkEducationLevelId",
                schema: "Accounts",
                table: "Speaker");

            migrationBuilder.DropColumn(
                name: "DocumentNumber",
                schema: "Accounts",
                table: "Speaker");

            migrationBuilder.DropColumn(
                name: "FkDocumentTypeId",
                schema: "Accounts",
                table: "Speaker");

            migrationBuilder.DropColumn(
                name: "FkEducationLevelId",
                schema: "Accounts",
                table: "Speaker");

            migrationBuilder.DropColumn(
                name: "PhotoId",
                schema: "Accounts",
                table: "Speaker");

            migrationBuilder.DropColumn(
                name: "SaudiCitizen",
                schema: "Accounts",
                table: "Speaker");

            migrationBuilder.AlterColumn<string>(
                name: "SSN",
                schema: "Accounts",
                table: "Speaker",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250);

            migrationBuilder.AlterColumn<string>(
                name: "FullNameEn",
                schema: "Accounts",
                table: "Speaker",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250);

            migrationBuilder.AlterColumn<string>(
                name: "FullNameAr",
                schema: "Accounts",
                table: "Speaker",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250);

            migrationBuilder.AddColumn<string>(
                name: "EducationLevel",
                schema: "Accounts",
                table: "Speaker",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddForeignKey(
                name: "FK_Speaker_Lookup_FKSpecialityId",
                schema: "Accounts",
                table: "Speaker",
                column: "FKSpecialityId",
                principalSchema: "Lookup",
                principalTable: "Lookup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
