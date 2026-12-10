using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.tables
{
    /// <inheritdoc />
    public partial class sublookupTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SubLookup",
                schema: "Lookup",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                    SubLookupAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SubLookupEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    FkLookupId = table.Column<int>(type: "int", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreationUserId = table.Column<int>(type: "int", nullable: true),
                    LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SubLookup", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SubLookup_AspNetUserProfiles_CreationUserId",
                        column: x => x.CreationUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id"
                    );
                    table.ForeignKey(
                        name: "FK_SubLookup_AspNetUserProfiles_LastUpdateUserId",
                        column: x => x.LastUpdateUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id"
                    );
                }
            );

            migrationBuilder.CreateIndex(
                name: "IX_SubLookup_CreationUserId",
                schema: "Lookup",
                table: "SubLookup",
                column: "CreationUserId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_SubLookup_LastUpdateUserId",
                schema: "Lookup",
                table: "SubLookup",
                column: "LastUpdateUserId"
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "SubLookup", schema: "Lookup");
        }
    }
}
