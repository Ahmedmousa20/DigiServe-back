using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables;

/// <inheritdoc />
public partial class ADD_OTP : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "OTPs",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Used = table.Column<bool>(type: "bit", nullable: false),
                Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Phone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                ExpirationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                OtpType = table.Column<int>(type: "int", nullable: false),
                MessageType = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_OTPs", x => x.Id);
                table.ForeignKey(
                    name: "FK_OTPs_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_OTPs_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
            }
        );

        migrationBuilder.CreateIndex(name: "IX_OTPs_CreationUserId", table: "OTPs", column: "CreationUserId");

        migrationBuilder.CreateIndex(name: "IX_OTPs_LastUpdateUserId", table: "OTPs", column: "LastUpdateUserId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "OTPs");
    }
}
