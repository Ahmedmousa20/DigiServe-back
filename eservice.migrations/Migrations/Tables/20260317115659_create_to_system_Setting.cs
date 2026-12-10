using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class create_to_system_Setting : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SystemSetting",
                schema: "Setting",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                    TypeId = table.Column<int>(type: "int", nullable: true),
                    NameAr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NameEn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Value = table.Column<int>(type: "int", nullable: false),
                    Key = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreationUserId = table.Column<int>(type: "int", nullable: true),
                    LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemSetting", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SystemSetting_AspNetUserProfiles_CreationUserId",
                        column: x => x.CreationUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id"
                    );
                    table.ForeignKey(
                        name: "FK_SystemSetting_AspNetUserProfiles_LastUpdateUserId",
                        column: x => x.LastUpdateUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id"
                    );
                    table.ForeignKey(
                        name: "FK_SystemSetting_Service_TypeId",
                        column: x => x.TypeId,
                        principalSchema: "Master",
                        principalTable: "Service",
                        principalColumn: "Id"
                    );
                }
            );

            migrationBuilder.CreateIndex(
                name: "IX_SystemSetting_CreationUserId",
                schema: "Setting",
                table: "SystemSetting",
                column: "CreationUserId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_SystemSetting_LastUpdateUserId",
                schema: "Setting",
                table: "SystemSetting",
                column: "LastUpdateUserId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_SystemSetting_TypeId",
                schema: "Setting",
                table: "SystemSetting",
                column: "TypeId"
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "SystemSetting", schema: "Setting");
        }
    }
}
