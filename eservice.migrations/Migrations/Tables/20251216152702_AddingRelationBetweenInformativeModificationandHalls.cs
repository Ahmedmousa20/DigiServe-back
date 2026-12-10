using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class AddingRelationBetweenInformativeModificationandHalls : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "InformativeModificationHall",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                    InformativeModificationId = table.Column<int>(type: "int", nullable: false),
                    HallId = table.Column<int>(type: "int", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreationUserId = table.Column<int>(type: "int", nullable: true),
                    LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InformativeModificationHall", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InformativeModificationHall_AspNetUserProfiles_CreationUserId",
                        column: x => x.CreationUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id"
                    );
                    table.ForeignKey(
                        name: "FK_InformativeModificationHall_AspNetUserProfiles_LastUpdateUserId",
                        column: x => x.LastUpdateUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id"
                    );
                    table.ForeignKey(
                        name: "FK_InformativeModificationHall_Hall_HallId",
                        column: x => x.HallId,
                        principalSchema: "Accounts",
                        principalTable: "Hall",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                    table.ForeignKey(
                        name: "FK_InformativeModificationHall_InformativeModification_InformativeModificationId",
                        column: x => x.InformativeModificationId,
                        principalSchema: "Exhibition",
                        principalTable: "InformativeModification",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateIndex(
                name: "IX_InformativeModificationHall_CreationUserId",
                table: "InformativeModificationHall",
                column: "CreationUserId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_InformativeModificationHall_HallId",
                table: "InformativeModificationHall",
                column: "HallId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_InformativeModificationHall_InformativeModificationId",
                table: "InformativeModificationHall",
                column: "InformativeModificationId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_InformativeModificationHall_LastUpdateUserId",
                table: "InformativeModificationHall",
                column: "LastUpdateUserId"
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "InformativeModificationHall");
        }
    }
}
