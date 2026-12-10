using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class ReplyMessageTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(name: "services");

            migrationBuilder.CreateTable(
                name: "ReplyMessage",
                schema: "services",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                    RequestNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    InternalMessage = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    ExternalMessage = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreationUserId = table.Column<int>(type: "int", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReplyMessage", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReplyMessage_AspNetUserProfiles_CreationUserId",
                        column: x => x.CreationUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateIndex(
                name: "IX_ReplyMessage_CreationUserId",
                schema: "services",
                table: "ReplyMessage",
                column: "CreationUserId"
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "ReplyMessage", schema: "services");
        }
    }
}
