using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class Grouping : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CalssificationGroup",
                schema: "EconomicClassification",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    SectionId = table.Column<int>(type: "int", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreationUserId = table.Column<int>(type: "int", nullable: true),
                    LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CalssificationGroup", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CalssificationGroup_AspNetUserProfiles_CreationUserId",
                        column: x => x.CreationUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id"
                    );
                    table.ForeignKey(
                        name: "FK_CalssificationGroup_AspNetUserProfiles_LastUpdateUserId",
                        column: x => x.LastUpdateUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id"
                    );
                    table.ForeignKey(
                        name: "FK_CalssificationGroup_EconomicSections_SectionId",
                        column: x => x.SectionId,
                        principalSchema: "EconomicClassification",
                        principalTable: "EconomicSections",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateIndex(
                name: "IX_CalssificationGroup_CreationUserId",
                schema: "EconomicClassification",
                table: "CalssificationGroup",
                column: "CreationUserId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_CalssificationGroup_LastUpdateUserId",
                schema: "EconomicClassification",
                table: "CalssificationGroup",
                column: "LastUpdateUserId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_CalssificationGroup_SectionId",
                schema: "EconomicClassification",
                table: "CalssificationGroup",
                column: "SectionId"
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "CalssificationGroup", schema: "EconomicClassification");
        }
    }
}
