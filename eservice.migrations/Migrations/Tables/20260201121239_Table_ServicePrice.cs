using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class Table_ServicePrice : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ServicePrices",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                    LocalModificatonPrice = table.Column<double>(type: "float", nullable: false),
                    LocalNewPrice = table.Column<double>(type: "float", nullable: false),
                    InternationalModificatonPrice = table.Column<double>(type: "float", nullable: false),
                    InternationalNewPrice = table.Column<double>(type: "float", nullable: false),
                    InternationalCancellationPrice = table.Column<double>(type: "float", nullable: false),
                    Local = table.Column<bool>(type: "bit", nullable: false),
                    WeekDurationInDays = table.Column<int>(type: "int", nullable: false),
                    NumberOfWeeks = table.Column<int>(type: "int", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreationUserId = table.Column<int>(type: "int", nullable: true),
                    LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServicePrices", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ServicePrices_AspNetUserProfiles_CreationUserId",
                        column: x => x.CreationUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id"
                    );
                    table.ForeignKey(
                        name: "FK_ServicePrices_AspNetUserProfiles_LastUpdateUserId",
                        column: x => x.LastUpdateUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id"
                    );
                }
            );

            migrationBuilder.CreateIndex(
                name: "IX_ServicePrices_CreationUserId",
                table: "ServicePrices",
                column: "CreationUserId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_ServicePrices_LastUpdateUserId",
                table: "ServicePrices",
                column: "LastUpdateUserId"
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "ServicePrices");
        }
    }
}
