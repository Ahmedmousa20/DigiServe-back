using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class add_migrations_changes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ExternalSpeaker_Lecture_New_LectureId",
                schema: "Service",
                table: "ExternalSpeaker");

            migrationBuilder.RenameColumn(
                name: "LectureId",
                schema: "Service",
                table: "ExternalSpeaker",
                newName: "RequestNumber");

            migrationBuilder.RenameIndex(
                name: "IX_ExternalSpeaker_LectureId",
                schema: "Service",
                table: "ExternalSpeaker",
                newName: "IX_ExternalSpeaker_RequestNumber");

            migrationBuilder.AddForeignKey(
                name: "FK_ExternalSpeaker_Lecture_New_RequestNumber",
                schema: "Service",
                table: "ExternalSpeaker",
                column: "RequestNumber",
                principalSchema: "Meetings",
                principalTable: "Lecture_New",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ExternalSpeaker_Lecture_New_RequestNumber",
                schema: "Service",
                table: "ExternalSpeaker");

            migrationBuilder.RenameColumn(
                name: "RequestNumber",
                schema: "Service",
                table: "ExternalSpeaker",
                newName: "LectureId");

            migrationBuilder.RenameIndex(
                name: "IX_ExternalSpeaker_RequestNumber",
                schema: "Service",
                table: "ExternalSpeaker",
                newName: "IX_ExternalSpeaker_LectureId");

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
