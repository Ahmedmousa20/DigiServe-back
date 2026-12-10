using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class addNewBussinessFieldsToExhibitionServices : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BusinessActivityAuthorizationLetterAttachmentDocId",
                schema: "Exhibition",
                table: "Trade",
                type: "nvarchar(max)",
                nullable: true
            );

            migrationBuilder.AddColumn<string>(
                name: "Email",
                schema: "Exhibition",
                table: "Trade",
                type: "nvarchar(max)",
                nullable: true
            );

            migrationBuilder.AddColumn<bool>(
                name: "IsLocationCategoryPermenant",
                schema: "Exhibition",
                table: "Trade",
                type: "bit",
                nullable: false,
                defaultValue: false
            );

            migrationBuilder.AddColumn<string>(
                name: "MobileNumber",
                schema: "Exhibition",
                table: "Trade",
                type: "nvarchar(max)",
                nullable: true
            );

            migrationBuilder.AddColumn<string>(
                name: "OwnerEntityName",
                schema: "Exhibition",
                table: "Trade",
                type: "nvarchar(max)",
                nullable: true
            );

            migrationBuilder.AddColumn<string>(
                name: "ResponsiblePersonName",
                schema: "Exhibition",
                table: "Trade",
                type: "nvarchar(max)",
                nullable: true
            );

            migrationBuilder.AddColumn<string>(
                name: "AuthorizationLetterAttachmentDocId",
                schema: "Exhibition",
                table: "Informative",
                type: "nvarchar(max)",
                nullable: true
            );

            migrationBuilder.AddColumn<string>(
                name: "BusinessActivityAuthorizationLetterAttachmentDocId",
                schema: "Exhibition",
                table: "Informative",
                type: "nvarchar(max)",
                nullable: true
            );

            migrationBuilder.AddColumn<string>(
                name: "Email",
                schema: "Exhibition",
                table: "Informative",
                type: "nvarchar(max)",
                nullable: true
            );

            migrationBuilder.AddColumn<bool>(
                name: "IsEventOwnerGovernmentOrOther",
                schema: "Exhibition",
                table: "Informative",
                type: "bit",
                nullable: false,
                defaultValue: false
            );

            migrationBuilder.AddColumn<bool>(
                name: "IsInsideKingdom",
                schema: "Exhibition",
                table: "Informative",
                type: "bit",
                nullable: false,
                defaultValue: false
            );

            migrationBuilder.AddColumn<bool>(
                name: "IsLocationCategoryPermenant",
                schema: "Exhibition",
                table: "Informative",
                type: "bit",
                nullable: false,
                defaultValue: false
            );

            migrationBuilder.AddColumn<string>(
                name: "MobileNumber",
                schema: "Exhibition",
                table: "Informative",
                type: "nvarchar(max)",
                nullable: true
            );

            migrationBuilder.AddColumn<string>(
                name: "OwnerEntityName",
                schema: "Exhibition",
                table: "Informative",
                type: "nvarchar(max)",
                nullable: true
            );

            migrationBuilder.AddColumn<string>(
                name: "ResponsiblePersonName",
                schema: "Exhibition",
                table: "Informative",
                type: "nvarchar(max)",
                nullable: true
            );

            migrationBuilder.AddColumn<string>(
                name: "UnifiedNumber",
                schema: "Exhibition",
                table: "Informative",
                type: "nvarchar(max)",
                nullable: true
            );

            migrationBuilder.CreateTable(
                name: "InformativeMediaCoverageLevel",
                schema: "Exhibition",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                    FKInformativeId = table.Column<int>(type: "int", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreationUserId = table.Column<int>(type: "int", nullable: true),
                    LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                    FkMediaCoverageLevel = table.Column<int>(type: "int", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InformativeMediaCoverageLevel", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InformativeMediaCoverageLevel_AspNetUserProfiles_CreationUserId",
                        column: x => x.CreationUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id"
                    );
                    table.ForeignKey(
                        name: "FK_InformativeMediaCoverageLevel_AspNetUserProfiles_LastUpdateUserId",
                        column: x => x.LastUpdateUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id"
                    );
                    table.ForeignKey(
                        name: "FK_InformativeMediaCoverageLevel_Informative_FKInformativeId",
                        column: x => x.FKInformativeId,
                        principalSchema: "Exhibition",
                        principalTable: "Informative",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                    table.ForeignKey(
                        name: "FK_InformativeMediaCoverageLevel_Lookup_FkMediaCoverageLevel",
                        column: x => x.FkMediaCoverageLevel,
                        principalSchema: "Lookup",
                        principalTable: "Lookup",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateIndex(
                name: "IX_InformativeMediaCoverageLevel_CreationUserId",
                schema: "Exhibition",
                table: "InformativeMediaCoverageLevel",
                column: "CreationUserId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_InformativeMediaCoverageLevel_FKInformativeId",
                schema: "Exhibition",
                table: "InformativeMediaCoverageLevel",
                column: "FKInformativeId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_InformativeMediaCoverageLevel_FkMediaCoverageLevel",
                schema: "Exhibition",
                table: "InformativeMediaCoverageLevel",
                column: "FkMediaCoverageLevel"
            );

            migrationBuilder.CreateIndex(
                name: "IX_InformativeMediaCoverageLevel_LastUpdateUserId",
                schema: "Exhibition",
                table: "InformativeMediaCoverageLevel",
                column: "LastUpdateUserId"
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "InformativeMediaCoverageLevel", schema: "Exhibition");

            migrationBuilder.DropColumn(
                name: "BusinessActivityAuthorizationLetterAttachmentDocId",
                schema: "Exhibition",
                table: "Trade"
            );

            migrationBuilder.DropColumn(name: "Email", schema: "Exhibition", table: "Trade");

            migrationBuilder.DropColumn(name: "IsLocationCategoryPermenant", schema: "Exhibition", table: "Trade");

            migrationBuilder.DropColumn(name: "MobileNumber", schema: "Exhibition", table: "Trade");

            migrationBuilder.DropColumn(name: "OwnerEntityName", schema: "Exhibition", table: "Trade");

            migrationBuilder.DropColumn(name: "ResponsiblePersonName", schema: "Exhibition", table: "Trade");

            migrationBuilder.DropColumn(
                name: "AuthorizationLetterAttachmentDocId",
                schema: "Exhibition",
                table: "Informative"
            );

            migrationBuilder.DropColumn(
                name: "BusinessActivityAuthorizationLetterAttachmentDocId",
                schema: "Exhibition",
                table: "Informative"
            );

            migrationBuilder.DropColumn(name: "Email", schema: "Exhibition", table: "Informative");

            migrationBuilder.DropColumn(
                name: "IsEventOwnerGovernmentOrOther",
                schema: "Exhibition",
                table: "Informative"
            );

            migrationBuilder.DropColumn(name: "IsInsideKingdom", schema: "Exhibition", table: "Informative");

            migrationBuilder.DropColumn(
                name: "IsLocationCategoryPermenant",
                schema: "Exhibition",
                table: "Informative"
            );

            migrationBuilder.DropColumn(name: "MobileNumber", schema: "Exhibition", table: "Informative");

            migrationBuilder.DropColumn(name: "OwnerEntityName", schema: "Exhibition", table: "Informative");

            migrationBuilder.DropColumn(name: "ResponsiblePersonName", schema: "Exhibition", table: "Informative");

            migrationBuilder.DropColumn(name: "UnifiedNumber", schema: "Exhibition", table: "Informative");
        }
    }
}
