using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class refactor_meetings_schema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "GatheringLevelOfMediaCoverage", schema: "Meetings");

            migrationBuilder.DropTable(name: "InternshipLevelOfMediaCoverage", schema: "Meetings");

            migrationBuilder.DropTable(name: "LectureLevelOfMediaCoverage", schema: "Meetings");

            migrationBuilder.DropTable(name: "WorkshopLevelOfMediaCoverage", schema: "Meetings");

            migrationBuilder.CreateTable(
                name: "GatheringMediaCoverageLevel",
                schema: "Meetings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                    FKGatheringId = table.Column<int>(type: "int", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreationUserId = table.Column<int>(type: "int", nullable: true),
                    LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                    FkMediaCoverageLevelId = table.Column<int>(type: "int", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GatheringMediaCoverageLevel", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GatheringMediaCoverageLevel_AspNetUserProfiles_CreationUserId",
                        column: x => x.CreationUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id"
                    );
                    table.ForeignKey(
                        name: "FK_GatheringMediaCoverageLevel_AspNetUserProfiles_LastUpdateUserId",
                        column: x => x.LastUpdateUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id"
                    );
                    table.ForeignKey(
                        name: "FK_GatheringMediaCoverageLevel_Gathering_New_FKGatheringId",
                        column: x => x.FKGatheringId,
                        principalSchema: "Meetings",
                        principalTable: "Gathering_New",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                    table.ForeignKey(
                        name: "FK_GatheringMediaCoverageLevel_Lookup_FkMediaCoverageLevelId",
                        column: x => x.FkMediaCoverageLevelId,
                        principalSchema: "Lookup",
                        principalTable: "Lookup",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "InternshipMediaCoverageLevel",
                schema: "Meetings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                    FKInternshipId = table.Column<int>(type: "int", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreationUserId = table.Column<int>(type: "int", nullable: true),
                    LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                    FkMediaCoverageLevelId = table.Column<int>(type: "int", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InternshipMediaCoverageLevel", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InternshipMediaCoverageLevel_AspNetUserProfiles_CreationUserId",
                        column: x => x.CreationUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id"
                    );
                    table.ForeignKey(
                        name: "FK_InternshipMediaCoverageLevel_AspNetUserProfiles_LastUpdateUserId",
                        column: x => x.LastUpdateUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id"
                    );
                    table.ForeignKey(
                        name: "FK_InternshipMediaCoverageLevel_Internship_New_FKInternshipId",
                        column: x => x.FKInternshipId,
                        principalSchema: "Meetings",
                        principalTable: "Internship_New",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                    table.ForeignKey(
                        name: "FK_InternshipMediaCoverageLevel_Lookup_FkMediaCoverageLevelId",
                        column: x => x.FkMediaCoverageLevelId,
                        principalSchema: "Lookup",
                        principalTable: "Lookup",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "LectureMediaCoverageLevel",
                schema: "Meetings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                    FKLectureId = table.Column<int>(type: "int", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreationUserId = table.Column<int>(type: "int", nullable: true),
                    LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                    FkMediaCoverageLevelId = table.Column<int>(type: "int", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LectureMediaCoverageLevel", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LectureMediaCoverageLevel_AspNetUserProfiles_CreationUserId",
                        column: x => x.CreationUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id"
                    );
                    table.ForeignKey(
                        name: "FK_LectureMediaCoverageLevel_AspNetUserProfiles_LastUpdateUserId",
                        column: x => x.LastUpdateUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id"
                    );
                    table.ForeignKey(
                        name: "FK_LectureMediaCoverageLevel_Lecture_New_FKLectureId",
                        column: x => x.FKLectureId,
                        principalSchema: "Meetings",
                        principalTable: "Lecture_New",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                    table.ForeignKey(
                        name: "FK_LectureMediaCoverageLevel_Lookup_FkMediaCoverageLevelId",
                        column: x => x.FkMediaCoverageLevelId,
                        principalSchema: "Lookup",
                        principalTable: "Lookup",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "WorkshopMediaCoverageLevel",
                schema: "Meetings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                    FKWorkshopId = table.Column<int>(type: "int", nullable: false),
                    LevelOfMediaCoverageId = table.Column<int>(type: "int", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreationUserId = table.Column<int>(type: "int", nullable: true),
                    LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                    FkMediaCoverageLevelId = table.Column<int>(type: "int", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkshopMediaCoverageLevel", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkshopMediaCoverageLevel_AspNetUserProfiles_CreationUserId",
                        column: x => x.CreationUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id"
                    );
                    table.ForeignKey(
                        name: "FK_WorkshopMediaCoverageLevel_AspNetUserProfiles_LastUpdateUserId",
                        column: x => x.LastUpdateUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id"
                    );
                    table.ForeignKey(
                        name: "FK_WorkshopMediaCoverageLevel_LevelOfMediaCoverage_LevelOfMediaCoverageId",
                        column: x => x.LevelOfMediaCoverageId,
                        principalSchema: "Services",
                        principalTable: "LevelOfMediaCoverage",
                        principalColumn: "Id"
                    );
                    table.ForeignKey(
                        name: "FK_WorkshopMediaCoverageLevel_Lookup_FkMediaCoverageLevelId",
                        column: x => x.FkMediaCoverageLevelId,
                        principalSchema: "Lookup",
                        principalTable: "Lookup",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                    table.ForeignKey(
                        name: "FK_WorkshopMediaCoverageLevel_Workshop_New_FKWorkshopId",
                        column: x => x.FKWorkshopId,
                        principalSchema: "Meetings",
                        principalTable: "Workshop_New",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateIndex(
                name: "IX_GatheringMediaCoverageLevel_CreationUserId",
                schema: "Meetings",
                table: "GatheringMediaCoverageLevel",
                column: "CreationUserId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_GatheringMediaCoverageLevel_FKGatheringId",
                schema: "Meetings",
                table: "GatheringMediaCoverageLevel",
                column: "FKGatheringId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_GatheringMediaCoverageLevel_FkMediaCoverageLevelId",
                schema: "Meetings",
                table: "GatheringMediaCoverageLevel",
                column: "FkMediaCoverageLevelId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_GatheringMediaCoverageLevel_LastUpdateUserId",
                schema: "Meetings",
                table: "GatheringMediaCoverageLevel",
                column: "LastUpdateUserId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_InternshipMediaCoverageLevel_CreationUserId",
                schema: "Meetings",
                table: "InternshipMediaCoverageLevel",
                column: "CreationUserId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_InternshipMediaCoverageLevel_FKInternshipId",
                schema: "Meetings",
                table: "InternshipMediaCoverageLevel",
                column: "FKInternshipId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_InternshipMediaCoverageLevel_FkMediaCoverageLevelId",
                schema: "Meetings",
                table: "InternshipMediaCoverageLevel",
                column: "FkMediaCoverageLevelId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_InternshipMediaCoverageLevel_LastUpdateUserId",
                schema: "Meetings",
                table: "InternshipMediaCoverageLevel",
                column: "LastUpdateUserId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_LectureMediaCoverageLevel_CreationUserId",
                schema: "Meetings",
                table: "LectureMediaCoverageLevel",
                column: "CreationUserId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_LectureMediaCoverageLevel_FKLectureId",
                schema: "Meetings",
                table: "LectureMediaCoverageLevel",
                column: "FKLectureId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_LectureMediaCoverageLevel_FkMediaCoverageLevelId",
                schema: "Meetings",
                table: "LectureMediaCoverageLevel",
                column: "FkMediaCoverageLevelId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_LectureMediaCoverageLevel_LastUpdateUserId",
                schema: "Meetings",
                table: "LectureMediaCoverageLevel",
                column: "LastUpdateUserId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_WorkshopMediaCoverageLevel_CreationUserId",
                schema: "Meetings",
                table: "WorkshopMediaCoverageLevel",
                column: "CreationUserId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_WorkshopMediaCoverageLevel_FkMediaCoverageLevelId",
                schema: "Meetings",
                table: "WorkshopMediaCoverageLevel",
                column: "FkMediaCoverageLevelId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_WorkshopMediaCoverageLevel_FKWorkshopId",
                schema: "Meetings",
                table: "WorkshopMediaCoverageLevel",
                column: "FKWorkshopId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_WorkshopMediaCoverageLevel_LastUpdateUserId",
                schema: "Meetings",
                table: "WorkshopMediaCoverageLevel",
                column: "LastUpdateUserId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_WorkshopMediaCoverageLevel_LevelOfMediaCoverageId",
                schema: "Meetings",
                table: "WorkshopMediaCoverageLevel",
                column: "LevelOfMediaCoverageId"
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "GatheringMediaCoverageLevel", schema: "Meetings");

            migrationBuilder.DropTable(name: "InternshipMediaCoverageLevel", schema: "Meetings");

            migrationBuilder.DropTable(name: "LectureMediaCoverageLevel", schema: "Meetings");

            migrationBuilder.DropTable(name: "WorkshopMediaCoverageLevel", schema: "Meetings");

            migrationBuilder.CreateTable(
                name: "GatheringLevelOfMediaCoverage",
                schema: "Meetings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                    CreationUserId = table.Column<int>(type: "int", nullable: true),
                    FKGatheringId = table.Column<int>(type: "int", nullable: false),
                    FKServiceOfMediaCoverageId = table.Column<int>(type: "int", nullable: false),
                    LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GatheringLevelOfMediaCoverage", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GatheringLevelOfMediaCoverage_AspNetUserProfiles_CreationUserId",
                        column: x => x.CreationUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id"
                    );
                    table.ForeignKey(
                        name: "FK_GatheringLevelOfMediaCoverage_AspNetUserProfiles_LastUpdateUserId",
                        column: x => x.LastUpdateUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id"
                    );
                    table.ForeignKey(
                        name: "FK_GatheringLevelOfMediaCoverage_Gathering_New_FKGatheringId",
                        column: x => x.FKGatheringId,
                        principalSchema: "Meetings",
                        principalTable: "Gathering_New",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                    table.ForeignKey(
                        name: "FK_GatheringLevelOfMediaCoverage_Lookup_FKServiceOfMediaCoverageId",
                        column: x => x.FKServiceOfMediaCoverageId,
                        principalSchema: "Lookup",
                        principalTable: "Lookup",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "InternshipLevelOfMediaCoverage",
                schema: "Meetings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                    CreationUserId = table.Column<int>(type: "int", nullable: true),
                    FKInternshipId = table.Column<int>(type: "int", nullable: false),
                    FKServiceOfMediaCoveragId = table.Column<int>(type: "int", nullable: false),
                    LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InternshipLevelOfMediaCoverage", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InternshipLevelOfMediaCoverage_AspNetUserProfiles_CreationUserId",
                        column: x => x.CreationUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id"
                    );
                    table.ForeignKey(
                        name: "FK_InternshipLevelOfMediaCoverage_AspNetUserProfiles_LastUpdateUserId",
                        column: x => x.LastUpdateUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id"
                    );
                    table.ForeignKey(
                        name: "FK_InternshipLevelOfMediaCoverage_Internship_New_FKInternshipId",
                        column: x => x.FKInternshipId,
                        principalSchema: "Meetings",
                        principalTable: "Internship_New",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                    table.ForeignKey(
                        name: "FK_InternshipLevelOfMediaCoverage_Lookup_FKServiceOfMediaCoveragId",
                        column: x => x.FKServiceOfMediaCoveragId,
                        principalSchema: "Lookup",
                        principalTable: "Lookup",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "LectureLevelOfMediaCoverage",
                schema: "Meetings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                    CreationUserId = table.Column<int>(type: "int", nullable: true),
                    FKLectureId = table.Column<int>(type: "int", nullable: false),
                    FKServiceOfMediaCoveragId = table.Column<int>(type: "int", nullable: false),
                    LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LectureLevelOfMediaCoverage", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LectureLevelOfMediaCoverage_AspNetUserProfiles_CreationUserId",
                        column: x => x.CreationUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id"
                    );
                    table.ForeignKey(
                        name: "FK_LectureLevelOfMediaCoverage_AspNetUserProfiles_LastUpdateUserId",
                        column: x => x.LastUpdateUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id"
                    );
                    table.ForeignKey(
                        name: "FK_LectureLevelOfMediaCoverage_Lecture_New_FKLectureId",
                        column: x => x.FKLectureId,
                        principalSchema: "Meetings",
                        principalTable: "Lecture_New",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                    table.ForeignKey(
                        name: "FK_LectureLevelOfMediaCoverage_Lookup_FKServiceOfMediaCoveragId",
                        column: x => x.FKServiceOfMediaCoveragId,
                        principalSchema: "Lookup",
                        principalTable: "Lookup",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "WorkshopLevelOfMediaCoverage",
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
                    LevelOfMediaCoverageId = table.Column<int>(type: "int", nullable: true),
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
                        name: "FK_WorkshopLevelOfMediaCoverage_LevelOfMediaCoverage_LevelOfMediaCoverageId",
                        column: x => x.LevelOfMediaCoverageId,
                        principalSchema: "Services",
                        principalTable: "LevelOfMediaCoverage",
                        principalColumn: "Id"
                    );
                    table.ForeignKey(
                        name: "FK_WorkshopLevelOfMediaCoverage_Lookup_FKServiceOfMediaCoveragId",
                        column: x => x.FKServiceOfMediaCoveragId,
                        principalSchema: "Lookup",
                        principalTable: "Lookup",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                    table.ForeignKey(
                        name: "FK_WorkshopLevelOfMediaCoverage_Workshop_New_FKWorkshopId",
                        column: x => x.FKWorkshopId,
                        principalSchema: "Meetings",
                        principalTable: "Workshop_New",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateIndex(
                name: "IX_GatheringLevelOfMediaCoverage_CreationUserId",
                schema: "Meetings",
                table: "GatheringLevelOfMediaCoverage",
                column: "CreationUserId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_GatheringLevelOfMediaCoverage_FKGatheringId",
                schema: "Meetings",
                table: "GatheringLevelOfMediaCoverage",
                column: "FKGatheringId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_GatheringLevelOfMediaCoverage_FKServiceOfMediaCoverageId",
                schema: "Meetings",
                table: "GatheringLevelOfMediaCoverage",
                column: "FKServiceOfMediaCoverageId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_GatheringLevelOfMediaCoverage_LastUpdateUserId",
                schema: "Meetings",
                table: "GatheringLevelOfMediaCoverage",
                column: "LastUpdateUserId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_InternshipLevelOfMediaCoverage_CreationUserId",
                schema: "Meetings",
                table: "InternshipLevelOfMediaCoverage",
                column: "CreationUserId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_InternshipLevelOfMediaCoverage_FKInternshipId",
                schema: "Meetings",
                table: "InternshipLevelOfMediaCoverage",
                column: "FKInternshipId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_InternshipLevelOfMediaCoverage_FKServiceOfMediaCoveragId",
                schema: "Meetings",
                table: "InternshipLevelOfMediaCoverage",
                column: "FKServiceOfMediaCoveragId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_InternshipLevelOfMediaCoverage_LastUpdateUserId",
                schema: "Meetings",
                table: "InternshipLevelOfMediaCoverage",
                column: "LastUpdateUserId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_LectureLevelOfMediaCoverage_CreationUserId",
                schema: "Meetings",
                table: "LectureLevelOfMediaCoverage",
                column: "CreationUserId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_LectureLevelOfMediaCoverage_FKLectureId",
                schema: "Meetings",
                table: "LectureLevelOfMediaCoverage",
                column: "FKLectureId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_LectureLevelOfMediaCoverage_FKServiceOfMediaCoveragId",
                schema: "Meetings",
                table: "LectureLevelOfMediaCoverage",
                column: "FKServiceOfMediaCoveragId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_LectureLevelOfMediaCoverage_LastUpdateUserId",
                schema: "Meetings",
                table: "LectureLevelOfMediaCoverage",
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

            migrationBuilder.CreateIndex(
                name: "IX_WorkshopLevelOfMediaCoverage_LevelOfMediaCoverageId",
                schema: "Meetings",
                table: "WorkshopLevelOfMediaCoverage",
                column: "LevelOfMediaCoverageId"
            );
        }
    }
}
