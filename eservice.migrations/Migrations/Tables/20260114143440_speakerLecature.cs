using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class speakerLecature : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ExternalSpeaker_Lecture_New_LectureId",
                schema: "Service",
                table: "ExternalSpeaker");

            migrationBuilder.DropIndex(
                name: "IX_ExternalSpeaker_LectureId",
                schema: "Service",
                table: "ExternalSpeaker");

            migrationBuilder.RenameColumn(
                name: "LectureId",
                schema: "Service",
                table: "ExternalSpeaker",
                newName: "DocumentTypeId");

            migrationBuilder.RenameColumn(
                name: "FullName",
                schema: "Service",
                table: "ExternalSpeaker",
                newName: "FullNameEn");

            migrationBuilder.AddColumn<int>(
                name: "SpeakerId",
                schema: "Meetings",
                table: "Lecture_New",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Lecture_New_SpeakerId",
                schema: "Meetings",
                table: "Lecture_New",
                column: "SpeakerId");

            migrationBuilder.CreateIndex(
                name: "IX_ExternalSpeaker_DocumentTypeId",
                schema: "Service",
                table: "ExternalSpeaker",
                column: "DocumentTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_ExternalSpeaker_Lookup_DocumentTypeId",
                schema: "Service",
                table: "ExternalSpeaker",
                column: "DocumentTypeId",
                principalSchema: "Lookup",
                principalTable: "Lookup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Lecture_New_Speaker_SpeakerId",
                schema: "Meetings",
                table: "Lecture_New",
                column: "SpeakerId",
                principalSchema: "Accounts",
                principalTable: "Speaker",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ExternalSpeaker_Lookup_DocumentTypeId",
                schema: "Service",
                table: "ExternalSpeaker");

            migrationBuilder.DropForeignKey(
                name: "FK_Lecture_New_Speaker_SpeakerId",
                schema: "Meetings",
                table: "Lecture_New");

            migrationBuilder.DropIndex(
                name: "IX_Lecture_New_SpeakerId",
                schema: "Meetings",
                table: "Lecture_New");

            migrationBuilder.DropIndex(
                name: "IX_ExternalSpeaker_DocumentTypeId",
                schema: "Service",
                table: "ExternalSpeaker");

            migrationBuilder.DropColumn(
                name: "SpeakerId",
                schema: "Meetings",
                table: "Lecture_New");

            migrationBuilder.RenameColumn(
                name: "FullNameEn",
                schema: "Service",
                table: "ExternalSpeaker",
                newName: "FullName");

            migrationBuilder.RenameColumn(
                name: "DocumentTypeId",
                schema: "Service",
                table: "ExternalSpeaker",
                newName: "LectureId");

            migrationBuilder.CreateIndex(
                name: "IX_ExternalSpeaker_LectureId",
                schema: "Service",
                table: "ExternalSpeaker",
                column: "LectureId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ExternalSpeaker_Lecture_New_LectureId",
                schema: "Service",
                table: "ExternalSpeaker",
                column: "LectureId",
                principalSchema: "Meetings",
                principalTable: "Lecture_New",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
