using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class workshopcancellation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Workshop_Cancellation",
                schema: "Meetings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FkWorkshopId = table.Column<int>(type: "int", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreationUserId = table.Column<int>(type: "int", nullable: true),
                    LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                    RequestNumber = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ApplicationNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NameEn = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    ShortName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    ConditionsAndTermsApproval = table.Column<bool>(type: "bit", nullable: false),
                    FinancialFeesApproval = table.Column<bool>(type: "bit", nullable: false),
                    InformationCorrectApproval = table.Column<bool>(type: "bit", nullable: false),
                    CancellationReason = table.Column<string>(type: "nvarchar(max)", nullable: false)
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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Workshop_Cancellation",
                schema: "Meetings");
        }
    }
}
