using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class NonObjectionTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "NonObjection",
                schema: "Setting",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                    NameEn = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    FkCategoryEntityId = table.Column<int>(type: "int", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreationUserId = table.Column<int>(type: "int", nullable: true),
                    LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NonObjection", x => x.Id);
                    table.ForeignKey(
                        name: "FK_NonObjection_AspNetUserProfiles_CreationUserId",
                        column: x => x.CreationUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id"
                    );
                    table.ForeignKey(
                        name: "FK_NonObjection_AspNetUserProfiles_LastUpdateUserId",
                        column: x => x.LastUpdateUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id"
                    );
                    table.ForeignKey(
                        name: "FK_NonObjection_EnumValue_FkCategoryEntityId",
                        column: x => x.FkCategoryEntityId,
                        principalSchema: "Setting",
                        principalTable: "EnumValue",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateIndex(
                name: "IX_NonObjection_CreationUserId",
                schema: "Setting",
                table: "NonObjection",
                column: "CreationUserId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_NonObjection_FkCategoryEntityId",
                schema: "Setting",
                table: "NonObjection",
                column: "FkCategoryEntityId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_NonObjection_LastUpdateUserId",
                schema: "Setting",
                table: "NonObjection",
                column: "LastUpdateUserId"
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "NonObjection", schema: "Setting");
        }
    }
}
