using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables;

/// <inheritdoc />
public partial class addSummitParticipatingCountriesTables : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "ConcourseCommercialParticipatingCountries",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKConcourseCommercialId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                FKCountryId = table.Column<int>(type: "int", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConcourseCommercialParticipatingCountries", x => x.Id);
                table.ForeignKey(
                    name: "FK_ConcourseCommercialParticipatingCountries_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConcourseCommercialParticipatingCountries_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConcourseCommercialParticipatingCountries_ConcourseCommercial_New_FKConcourseCommercialId",
                    column: x => x.FKConcourseCommercialId,
                    principalSchema: "Summit",
                    principalTable: "ConcourseCommercial_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_ConcourseCommercialParticipatingCountries_Lookup_FKCountryId",
                    column: x => x.FKCountryId,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "ConcourseConsumptiveParticipatingCountries",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKConcourseConsumptiveId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                FKCountryId = table.Column<int>(type: "int", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConcourseConsumptiveParticipatingCountries", x => x.Id);
                table.ForeignKey(
                    name: "FK_ConcourseConsumptiveParticipatingCountries_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConcourseConsumptiveParticipatingCountries_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConcourseConsumptiveParticipatingCountries_ConcourseConsumptive_New_FKConcourseConsumptiveId",
                    column: x => x.FKConcourseConsumptiveId,
                    principalSchema: "Summit",
                    principalTable: "ConcourseConsumptive_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_ConcourseConsumptiveParticipatingCountries_Lookup_FKCountryId",
                    column: x => x.FKCountryId,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "ConferenceParticipatingCountries",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKConferenceId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                FKCountryId = table.Column<int>(type: "int", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConferenceParticipatingCountries", x => x.Id);
                table.ForeignKey(
                    name: "FK_ConferenceParticipatingCountries_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConferenceParticipatingCountries_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConferenceParticipatingCountries_Conference_New_FKConferenceId",
                    column: x => x.FKConferenceId,
                    principalSchema: "Summit",
                    principalTable: "Conference_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_ConferenceParticipatingCountries_Lookup_FKCountryId",
                    column: x => x.FKCountryId,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "ForumParticipatingCountries",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKForumId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                FKCountryId = table.Column<int>(type: "int", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ForumParticipatingCountries", x => x.Id);
                table.ForeignKey(
                    name: "FK_ForumParticipatingCountries_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ForumParticipatingCountries_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ForumParticipatingCountries_Forum_New_FKForumId",
                    column: x => x.FKForumId,
                    principalSchema: "Summit",
                    principalTable: "Forum_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_ForumParticipatingCountries_Lookup_FKCountryId",
                    column: x => x.FKCountryId,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "SeminarParticipatingCountries",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKSeminarId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                FKCountryId = table.Column<int>(type: "int", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SeminarParticipatingCountries", x => x.Id);
                table.ForeignKey(
                    name: "FK_SeminarParticipatingCountries_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_SeminarParticipatingCountries_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_SeminarParticipatingCountries_Lookup_FKCountryId",
                    column: x => x.FKCountryId,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_SeminarParticipatingCountries_Seminar_New_FKSeminarId",
                    column: x => x.FKSeminarId,
                    principalSchema: "Summit",
                    principalTable: "Seminar_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseCommercialParticipatingCountries_CreationUserId",
            schema: "Summit",
            table: "ConcourseCommercialParticipatingCountries",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseCommercialParticipatingCountries_FKConcourseCommercialId",
            schema: "Summit",
            table: "ConcourseCommercialParticipatingCountries",
            column: "FKConcourseCommercialId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseCommercialParticipatingCountries_FKCountryId",
            schema: "Summit",
            table: "ConcourseCommercialParticipatingCountries",
            column: "FKCountryId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseCommercialParticipatingCountries_LastUpdateUserId",
            schema: "Summit",
            table: "ConcourseCommercialParticipatingCountries",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseConsumptiveParticipatingCountries_CreationUserId",
            schema: "Summit",
            table: "ConcourseConsumptiveParticipatingCountries",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseConsumptiveParticipatingCountries_FKConcourseConsumptiveId",
            schema: "Summit",
            table: "ConcourseConsumptiveParticipatingCountries",
            column: "FKConcourseConsumptiveId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseConsumptiveParticipatingCountries_FKCountryId",
            schema: "Summit",
            table: "ConcourseConsumptiveParticipatingCountries",
            column: "FKCountryId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConcourseConsumptiveParticipatingCountries_LastUpdateUserId",
            schema: "Summit",
            table: "ConcourseConsumptiveParticipatingCountries",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConferenceParticipatingCountries_CreationUserId",
            schema: "Summit",
            table: "ConferenceParticipatingCountries",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConferenceParticipatingCountries_FKConferenceId",
            schema: "Summit",
            table: "ConferenceParticipatingCountries",
            column: "FKConferenceId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConferenceParticipatingCountries_FKCountryId",
            schema: "Summit",
            table: "ConferenceParticipatingCountries",
            column: "FKCountryId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConferenceParticipatingCountries_LastUpdateUserId",
            schema: "Summit",
            table: "ConferenceParticipatingCountries",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ForumParticipatingCountries_CreationUserId",
            schema: "Summit",
            table: "ForumParticipatingCountries",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ForumParticipatingCountries_FKCountryId",
            schema: "Summit",
            table: "ForumParticipatingCountries",
            column: "FKCountryId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ForumParticipatingCountries_FKForumId",
            schema: "Summit",
            table: "ForumParticipatingCountries",
            column: "FKForumId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ForumParticipatingCountries_LastUpdateUserId",
            schema: "Summit",
            table: "ForumParticipatingCountries",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_SeminarParticipatingCountries_CreationUserId",
            schema: "Summit",
            table: "SeminarParticipatingCountries",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_SeminarParticipatingCountries_FKCountryId",
            schema: "Summit",
            table: "SeminarParticipatingCountries",
            column: "FKCountryId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_SeminarParticipatingCountries_FKSeminarId",
            schema: "Summit",
            table: "SeminarParticipatingCountries",
            column: "FKSeminarId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_SeminarParticipatingCountries_LastUpdateUserId",
            schema: "Summit",
            table: "SeminarParticipatingCountries",
            column: "LastUpdateUserId"
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "ConcourseCommercialParticipatingCountries", schema: "Summit");

        migrationBuilder.DropTable(name: "ConcourseConsumptiveParticipatingCountries", schema: "Summit");

        migrationBuilder.DropTable(name: "ConferenceParticipatingCountries", schema: "Summit");

        migrationBuilder.DropTable(name: "ForumParticipatingCountries", schema: "Summit");

        migrationBuilder.DropTable(name: "SeminarParticipatingCountries", schema: "Summit");
    }
}
