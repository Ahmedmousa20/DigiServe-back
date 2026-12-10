using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables;

/// <inheritdoc />
public partial class addInformativeRequestFilesTable : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "InformativeRequestFiles",
            schema: "Exhibition",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FkInformativeId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                DocId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                DocName = table.Column<string>(type: "nvarchar(max)", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_InformativeRequestFiles", x => x.Id);
                table.ForeignKey(
                    name: "FK_InformativeRequestFiles_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_InformativeRequestFiles_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_InformativeRequestFiles_Informative_FkInformativeId",
                    column: x => x.FkInformativeId,
                    principalSchema: "Exhibition",
                    principalTable: "Informative",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateIndex(
            name: "IX_InformativeRequestFiles_CreationUserId",
            schema: "Exhibition",
            table: "InformativeRequestFiles",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_InformativeRequestFiles_FkInformativeId",
            schema: "Exhibition",
            table: "InformativeRequestFiles",
            column: "FkInformativeId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_InformativeRequestFiles_LastUpdateUserId",
            schema: "Exhibition",
            table: "InformativeRequestFiles",
            column: "LastUpdateUserId"
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "InformativeRequestFiles", schema: "Exhibition");
    }
}
