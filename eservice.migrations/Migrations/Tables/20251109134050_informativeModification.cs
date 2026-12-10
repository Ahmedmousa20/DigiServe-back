using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class informativeModification : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "InformativeModification",
                schema: "Exhibition",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                    EditReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsFeesNonRefundable = table.Column<bool>(type: "bit", nullable: true),
                    IsCorrectInfo = table.Column<bool>(type: "bit", nullable: true),
                    IsTermsAndConditions = table.Column<bool>(type: "bit", nullable: true),
                    TimeFrom = table.Column<TimeOnly>(type: "time", nullable: false),
                    TimeTo = table.Column<TimeOnly>(type: "time", nullable: false),
                    Region = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    City = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Neighborhood = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Street = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LocationDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LocationLink = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EventVenueSpace = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    AmountOfRentedSpace = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    NumberOfDisplayAreas = table.Column<int>(type: "int", nullable: true),
                    InformativeId = table.Column<int>(type: "int", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreationUserId = table.Column<int>(type: "int", nullable: true),
                    LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                    RequestNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NameEn = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    NameAr = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    IssueDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DueDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FKEventManagerId = table.Column<int>(type: "int", nullable: false),
                    FKLocationCategoryId = table.Column<int>(type: "int", nullable: true),
                    FKRegionId = table.Column<int>(type: "int", nullable: true),
                    FKCityId = table.Column<int>(type: "int", nullable: true),
                    FKLocationId = table.Column<int>(type: "int", nullable: true),
                    NumberRegions = table.Column<int>(type: "int", nullable: false),
                    FKServiceId = table.Column<int>(type: "int", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InformativeModification", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InformativeModification_AspNetUserProfiles_CreationUserId",
                        column: x => x.CreationUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id"
                    );
                    table.ForeignKey(
                        name: "FK_InformativeModification_AspNetUserProfiles_LastUpdateUserId",
                        column: x => x.LastUpdateUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id"
                    );
                    table.ForeignKey(
                        name: "FK_InformativeModification_CapabilitiesHeadquarter_FKLocationId",
                        column: x => x.FKLocationId,
                        principalSchema: "Accounts",
                        principalTable: "CapabilitiesHeadquarter",
                        principalColumn: "Id"
                    );
                    table.ForeignKey(
                        name: "FK_InformativeModification_EnumValue_FKLocationCategoryId",
                        column: x => x.FKLocationCategoryId,
                        principalSchema: "Setting",
                        principalTable: "EnumValue",
                        principalColumn: "Id"
                    );
                    table.ForeignKey(
                        name: "FK_InformativeModification_EventManager_FKEventManagerId",
                        column: x => x.FKEventManagerId,
                        principalSchema: "Services",
                        principalTable: "EventManager",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                    table.ForeignKey(
                        name: "FK_InformativeModification_Informative_InformativeId",
                        column: x => x.InformativeId,
                        principalSchema: "Exhibition",
                        principalTable: "Informative",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict
                    );
                    table.ForeignKey(
                        name: "FK_InformativeModification_Lookup_FKRegionId",
                        column: x => x.FKRegionId,
                        principalSchema: "Lookup",
                        principalTable: "Lookup",
                        principalColumn: "Id"
                    );
                    table.ForeignKey(
                        name: "FK_InformativeModification_SubLookup_FKCityId",
                        column: x => x.FKCityId,
                        principalSchema: "Lookup",
                        principalTable: "SubLookup",
                        principalColumn: "Id"
                    );
                }
            );

            migrationBuilder.CreateIndex(
                name: "IX_InformativeModification_CreationUserId",
                schema: "Exhibition",
                table: "InformativeModification",
                column: "CreationUserId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_InformativeModification_FKCityId",
                schema: "Exhibition",
                table: "InformativeModification",
                column: "FKCityId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_InformativeModification_FKEventManagerId",
                schema: "Exhibition",
                table: "InformativeModification",
                column: "FKEventManagerId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_InformativeModification_FKLocationCategoryId",
                schema: "Exhibition",
                table: "InformativeModification",
                column: "FKLocationCategoryId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_InformativeModification_FKLocationId",
                schema: "Exhibition",
                table: "InformativeModification",
                column: "FKLocationId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_InformativeModification_FKRegionId",
                schema: "Exhibition",
                table: "InformativeModification",
                column: "FKRegionId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_InformativeModification_InformativeId",
                schema: "Exhibition",
                table: "InformativeModification",
                column: "InformativeId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_InformativeModification_LastUpdateUserId",
                schema: "Exhibition",
                table: "InformativeModification",
                column: "LastUpdateUserId"
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "InformativeModification", schema: "Exhibition");
        }
    }
}
