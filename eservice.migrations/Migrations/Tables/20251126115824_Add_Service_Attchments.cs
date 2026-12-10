using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables;

/// <inheritdoc />
public partial class Add_Service_Attchments : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "ServiceAttachment",
            schema: "Services",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                RequestNumber = table.Column<string>(type: "nvarchar(450)", nullable: false),
                AttachmentUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ServiceAttachment", x => x.Id);
                table.ForeignKey(
                    name: "FK_ServiceAttachment_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ServiceAttachment_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
            }
        );

        migrationBuilder.CreateIndex(
            name: "IX_ServiceAttachment_CreationUserId",
            schema: "Services",
            table: "ServiceAttachment",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ServiceAttachment_LastUpdateUserId",
            schema: "Services",
            table: "ServiceAttachment",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ServiceAttachment_RequestNumber",
            schema: "Services",
            table: "ServiceAttachment",
            column: "RequestNumber"
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "ServiceAttachment", schema: "Services");
    }
}
