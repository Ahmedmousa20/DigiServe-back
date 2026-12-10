using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.MIgrations.Tables
{
    /// <inheritdoc />
    public partial class add_logs_for_requests : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "RequestActionLog",
                schema: "Services",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ActionType = table.Column<int>(type: "int", nullable: false),
                    EventType = table.Column<int>(type: "int", nullable: false),
                    RequestNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreationUserRole = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    JsonValue = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FkApplicantUserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    FkCreationUserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RequestActionLog", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RequestActionLog_AspNetUsers_FkApplicantUserId",
                        column: x => x.FkApplicantUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RequestActionLog_AspNetUsers_FkCreationUserId",
                        column: x => x.FkCreationUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RequestActionLog_FkApplicantUserId",
                schema: "Services",
                table: "RequestActionLog",
                column: "FkApplicantUserId");

            migrationBuilder.CreateIndex(
                name: "IX_RequestActionLog_FkCreationUserId",
                schema: "Services",
                table: "RequestActionLog",
                column: "FkCreationUserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RequestActionLog",
                schema: "Services");
        }
    }
}
