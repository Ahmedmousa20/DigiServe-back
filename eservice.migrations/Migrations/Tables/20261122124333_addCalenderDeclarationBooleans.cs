using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class addCalenderDeclarationBooleans : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "CalenderFirstDeclaration",
                schema: "Services",
                table: "ServicesCalender",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CalenderSecondDeclaration",
                schema: "Services",
                table: "ServicesCalender",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "ServicesCalenderLog",
                schema: "Services",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FkRequestId = table.Column<int>(type: "int", nullable: false),
                    RequestNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsAddedToCalender = table.Column<bool>(type: "bit", nullable: false),
                    CalenderFirstDeclaration = table.Column<bool>(type: "bit", nullable: false),
                    CalenderSecondDeclaration = table.Column<bool>(type: "bit", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreationUserId = table.Column<int>(type: "int", nullable: true),
                    LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastUpdateUserId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServicesCalenderLog", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ServicesCalenderLog_ApplicationInboxRequest_FkRequestId",
                        column: x => x.FkRequestId,
                        principalSchema: "Services",
                        principalTable: "ApplicationInboxRequest",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ServicesCalenderLog_AspNetUserProfiles_CreationUserId",
                        column: x => x.CreationUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ServicesCalenderLog_AspNetUserProfiles_LastUpdateUserId",
                        column: x => x.LastUpdateUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_ServicesCalenderLog_CreationUserId",
                schema: "Services",
                table: "ServicesCalenderLog",
                column: "CreationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ServicesCalenderLog_FkRequestId",
                schema: "Services",
                table: "ServicesCalenderLog",
                column: "FkRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_ServicesCalenderLog_LastUpdateUserId",
                schema: "Services",
                table: "ServicesCalenderLog",
                column: "LastUpdateUserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ServicesCalenderLog",
                schema: "Services");

            migrationBuilder.DropColumn(
                name: "CalenderFirstDeclaration",
                schema: "Services",
                table: "ServicesCalender");

            migrationBuilder.DropColumn(
                name: "CalenderSecondDeclaration",
                schema: "Services",
                table: "ServicesCalender");
        }
    }
}
