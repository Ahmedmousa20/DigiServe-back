using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class creatingEventReportTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EventReport",
                schema: "Setting",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RequestNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LocalAttendees = table.Column<int>(type: "int", nullable: false),
                    InternationalAttendees = table.Column<int>(type: "int", nullable: false),
                    ParticipatingCountries = table.Column<int>(type: "int", nullable: false),
                    EntityTypeId = table.Column<int>(type: "int", nullable: false),
                    Activities = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Challenges = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FacebookAccountLink = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    XAccountLink = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LinkedenAccountLink = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    YoutubeAccountLink = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreationUserId = table.Column<int>(type: "int", nullable: true),
                    LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastUpdateUserId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EventReport", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EventReport_AspNetUserProfiles_CreationUserId",
                        column: x => x.CreationUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_EventReport_AspNetUserProfiles_LastUpdateUserId",
                        column: x => x.LastUpdateUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_EventReport_CreationUserId",
                schema: "Setting",
                table: "EventReport",
                column: "CreationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_EventReport_LastUpdateUserId",
                schema: "Setting",
                table: "EventReport",
                column: "LastUpdateUserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EventReport",
                schema: "Setting");
        }
    }
}
