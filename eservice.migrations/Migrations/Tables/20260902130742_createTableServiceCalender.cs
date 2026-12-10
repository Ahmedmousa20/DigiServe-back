using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class createTableServiceCalender : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ServicesCalender",
                schema: "Services",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FkRequestId = table.Column<int>(type: "int", nullable: false),
                    RequestNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DocId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DocType = table.Column<int>(type: "int", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreationUserId = table.Column<int>(type: "int", nullable: true),
                    LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastUpdateUserId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServicesCalender", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ServicesCalender_ApplicationInboxRequest_FkRequestId",
                        column: x => x.FkRequestId,
                        principalSchema: "Services",
                        principalTable: "ApplicationInboxRequest",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ServicesCalender_AspNetUserProfiles_CreationUserId",
                        column: x => x.CreationUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ServicesCalender_AspNetUserProfiles_LastUpdateUserId",
                        column: x => x.LastUpdateUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_ServicesCalender_CreationUserId",
                schema: "Services",
                table: "ServicesCalender",
                column: "CreationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ServicesCalender_FkRequestId",
                schema: "Services",
                table: "ServicesCalender",
                column: "FkRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_ServicesCalender_LastUpdateUserId",
                schema: "Services",
                table: "ServicesCalender",
                column: "LastUpdateUserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ServicesCalender",
                schema: "Services");
        }
    }
}
