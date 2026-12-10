using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class cancellationService : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Workshop_Cancellation",
                schema: "Meetings");

            migrationBuilder.CreateTable(
                name: "Cancellation",
                schema: "Services",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RequestNumber = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ParentRequestNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ApplicationNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NameEn = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    ShortName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    ConditionsAndTermsApproval = table.Column<bool>(type: "bit", nullable: false),
                    FinancialFeesApproval = table.Column<bool>(type: "bit", nullable: false),
                    InformationCorrectApproval = table.Column<bool>(type: "bit", nullable: false),
                    CancellationReason = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreationUserId = table.Column<int>(type: "int", nullable: true),
                    LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastUpdateUserId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cancellation", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Cancellation_AspNetUserProfiles_CreationUserId",
                        column: x => x.CreationUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Cancellation_AspNetUserProfiles_LastUpdateUserId",
                        column: x => x.LastUpdateUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Cancellation_CreationUserId",
                schema: "Services",
                table: "Cancellation",
                column: "CreationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Cancellation_LastUpdateUserId",
                schema: "Services",
                table: "Cancellation",
                column: "LastUpdateUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Cancellation_RequestNumber",
                schema: "Services",
                table: "Cancellation",
                column: "RequestNumber",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Cancellation",
                schema: "Services");

            migrationBuilder.CreateTable(
                name: "Workshop_Cancellation",
                schema: "Meetings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreationUserId = table.Column<int>(type: "int", nullable: true),
                    FkWorkshopId = table.Column<int>(type: "int", nullable: false),
                    LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                    ApplicationNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CancellationReason = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ConditionsAndTermsApproval = table.Column<bool>(type: "bit", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FinancialFeesApproval = table.Column<bool>(type: "bit", nullable: false),
                    InformationCorrectApproval = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NameAr = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    NameEn = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    RequestNumber = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ShortName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Workshop_Cancellation", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Workshop_Cancellation_AspNetUserProfiles_CreationUserId",
                        column: x => x.CreationUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Workshop_Cancellation_AspNetUserProfiles_LastUpdateUserId",
                        column: x => x.LastUpdateUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Workshop_Cancellation_Workshop_New_FkWorkshopId",
                        column: x => x.FkWorkshopId,
                        principalSchema: "Meetings",
                        principalTable: "Workshop_New",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Workshop_Cancellation_CreationUserId",
                schema: "Meetings",
                table: "Workshop_Cancellation",
                column: "CreationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Workshop_Cancellation_FkWorkshopId",
                schema: "Meetings",
                table: "Workshop_Cancellation",
                column: "FkWorkshopId");

            migrationBuilder.CreateIndex(
                name: "IX_Workshop_Cancellation_LastUpdateUserId",
                schema: "Meetings",
                table: "Workshop_Cancellation",
                column: "LastUpdateUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Workshop_Cancellation_RequestNumber",
                schema: "Meetings",
                table: "Workshop_Cancellation",
                column: "RequestNumber",
                unique: true);
        }
    }
}
