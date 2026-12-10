using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class add_NotificationAudit_Table : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "Audit");

            migrationBuilder.CreateTable(
                name: "NotificationAudit",
                schema: "Audit",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FKUserProfileId = table.Column<int>(type: "int", nullable: true),
                    FKLinkedAccountId = table.Column<int>(type: "int", nullable: true),
                    RequestNumber = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    FKStatusId = table.Column<int>(type: "int", nullable: false),
                    FKServiceId = table.Column<int>(type: "int", nullable: false),
                    ServiceAr = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    ServiceEn = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    StatusAr = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    StatusEn = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    IsRead = table.Column<bool>(type: "bit", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NotificationAudit", x => x.Id);
                    table.ForeignKey(
                        name: "FK_NotificationAudit_AspNetUserProfiles_FKUserProfileId",
                        column: x => x.FKUserProfileId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_NotificationAudit_LinkedAccount_FKLinkedAccountId",
                        column: x => x.FKLinkedAccountId,
                        principalSchema: "Accounts",
                        principalTable: "LinkedAccount",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_NotificationAudit_Service_FKServiceId",
                        column: x => x.FKServiceId,
                        principalSchema: "Master",
                        principalTable: "Service",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_NotificationAudit_Status_FKStatusId",
                        column: x => x.FKStatusId,
                        principalSchema: "Lookup",
                        principalTable: "Status",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_NotificationAudit_FKLinkedAccountId",
                schema: "Audit",
                table: "NotificationAudit",
                column: "FKLinkedAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_NotificationAudit_FKServiceId",
                schema: "Audit",
                table: "NotificationAudit",
                column: "FKServiceId");

            migrationBuilder.CreateIndex(
                name: "IX_NotificationAudit_FKStatusId",
                schema: "Audit",
                table: "NotificationAudit",
                column: "FKStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_NotificationAudit_FKUserProfileId",
                schema: "Audit",
                table: "NotificationAudit",
                column: "FKUserProfileId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "NotificationAudit",
                schema: "Audit");
        }
    }
}
