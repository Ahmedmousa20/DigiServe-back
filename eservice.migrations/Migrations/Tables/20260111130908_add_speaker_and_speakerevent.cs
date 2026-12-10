using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class add_speaker_and_speakerevent : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Speaker",
                schema: "Accounts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                    FkLinkedAccountId = table.Column<int>(type: "int", nullable: false),
                    SSN = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    FullNameAr = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    FullNameEn = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Nationality = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ResidenceCountry = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CountryCode = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IsEmailVerified = table.Column<bool>(type: "bit", nullable: false),
                    EducationLevel = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PersonalPhotoId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FKSpecialityId = table.Column<int>(type: "int", nullable: false),
                    Bio = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreationUserId = table.Column<int>(type: "int", nullable: true),
                    LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Speaker", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Speaker_AspNetUserProfiles_CreationUserId",
                        column: x => x.CreationUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id"
                    );
                    table.ForeignKey(
                        name: "FK_Speaker_AspNetUserProfiles_LastUpdateUserId",
                        column: x => x.LastUpdateUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id"
                    );
                    table.ForeignKey(
                        name: "FK_Speaker_LinkedAccount_FkLinkedAccountId",
                        column: x => x.FkLinkedAccountId,
                        principalSchema: "Accounts",
                        principalTable: "LinkedAccount",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                    table.ForeignKey(
                        name: "FK_Speaker_Lookup_FKSpecialityId",
                        column: x => x.FKSpecialityId,
                        principalSchema: "Lookup",
                        principalTable: "Lookup",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "SpeakerEvent",
                schema: "Accounts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                    FKSpeakerId = table.Column<int>(type: "int", nullable: false),
                    FKEconomicSectionId = table.Column<int>(type: "int", nullable: false),
                    FKClassificationGroupId = table.Column<int>(type: "int", nullable: false),
                    FKCategoryId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FKServiceId = table.Column<int>(type: "int", nullable: false),
                    FkCityId = table.Column<int>(type: "int", nullable: false),
                    IssueDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreationUserId = table.Column<int>(type: "int", nullable: true),
                    LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SpeakerEvent", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SpeakerEvent_AspNetUserProfiles_CreationUserId",
                        column: x => x.CreationUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id"
                    );
                    table.ForeignKey(
                        name: "FK_SpeakerEvent_AspNetUserProfiles_LastUpdateUserId",
                        column: x => x.LastUpdateUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id"
                    );
                    table.ForeignKey(
                        name: "FK_SpeakerEvent_CalssificationGroup_FKClassificationGroupId",
                        column: x => x.FKClassificationGroupId,
                        principalSchema: "EconomicClassification",
                        principalTable: "CalssificationGroup",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict
                    );
                    table.ForeignKey(
                        name: "FK_SpeakerEvent_Category_FKCategoryId",
                        column: x => x.FKCategoryId,
                        principalSchema: "EconomicClassification",
                        principalTable: "Category",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict
                    );
                    table.ForeignKey(
                        name: "FK_SpeakerEvent_EconomicSections_FKEconomicSectionId",
                        column: x => x.FKEconomicSectionId,
                        principalSchema: "EconomicClassification",
                        principalTable: "EconomicSections",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict
                    );
                    table.ForeignKey(
                        name: "FK_SpeakerEvent_Service_FKServiceId",
                        column: x => x.FKServiceId,
                        principalSchema: "Master",
                        principalTable: "Service",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                    table.ForeignKey(
                        name: "FK_SpeakerEvent_Speaker_FKSpeakerId",
                        column: x => x.FKSpeakerId,
                        principalSchema: "Accounts",
                        principalTable: "Speaker",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateIndex(
                name: "IX_Speaker_CreationUserId",
                schema: "Accounts",
                table: "Speaker",
                column: "CreationUserId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Speaker_FkLinkedAccountId",
                schema: "Accounts",
                table: "Speaker",
                column: "FkLinkedAccountId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Speaker_FKSpecialityId",
                schema: "Accounts",
                table: "Speaker",
                column: "FKSpecialityId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Speaker_LastUpdateUserId",
                schema: "Accounts",
                table: "Speaker",
                column: "LastUpdateUserId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_SpeakerEvent_CreationUserId",
                schema: "Accounts",
                table: "SpeakerEvent",
                column: "CreationUserId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_SpeakerEvent_FKCategoryId",
                schema: "Accounts",
                table: "SpeakerEvent",
                column: "FKCategoryId",
                unique: true
            );

            migrationBuilder.CreateIndex(
                name: "IX_SpeakerEvent_FKClassificationGroupId",
                schema: "Accounts",
                table: "SpeakerEvent",
                column: "FKClassificationGroupId",
                unique: true
            );

            migrationBuilder.CreateIndex(
                name: "IX_SpeakerEvent_FKEconomicSectionId",
                schema: "Accounts",
                table: "SpeakerEvent",
                column: "FKEconomicSectionId",
                unique: true
            );

            migrationBuilder.CreateIndex(
                name: "IX_SpeakerEvent_FKServiceId",
                schema: "Accounts",
                table: "SpeakerEvent",
                column: "FKServiceId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_SpeakerEvent_FKSpeakerId",
                schema: "Accounts",
                table: "SpeakerEvent",
                column: "FKSpeakerId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_SpeakerEvent_LastUpdateUserId",
                schema: "Accounts",
                table: "SpeakerEvent",
                column: "LastUpdateUserId"
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "SpeakerEvent", schema: "Accounts");

            migrationBuilder.DropTable(name: "Speaker", schema: "Accounts");
        }
    }
}
