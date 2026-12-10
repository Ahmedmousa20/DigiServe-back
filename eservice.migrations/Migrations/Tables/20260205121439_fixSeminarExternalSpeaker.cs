using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables;

/// <inheritdoc />
public partial class fixSeminarExternalSpeaker : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "SeminarExternalSpeaker",
            schema: "Summit",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FKSeminarId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                ParentRequestNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                DocumentType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                DocumentNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Nationality = table.Column<string>(type: "nvarchar(max)", nullable: false),
                CountryOfResidence = table.Column<string>(type: "nvarchar(max)", nullable: false),
                CountryCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                MobileNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SeminarExternalSpeaker", x => x.Id);
                table.ForeignKey(
                    name: "FK_SeminarExternalSpeaker_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_SeminarExternalSpeaker_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_SeminarExternalSpeaker_Seminar_New_FKSeminarId",
                    column: x => x.FKSeminarId,
                    principalSchema: "Summit",
                    principalTable: "Seminar_New",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateIndex(
            name: "IX_SeminarExternalSpeaker_CreationUserId",
            schema: "Summit",
            table: "SeminarExternalSpeaker",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_SeminarExternalSpeaker_FKSeminarId",
            schema: "Summit",
            table: "SeminarExternalSpeaker",
            column: "FKSeminarId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_SeminarExternalSpeaker_LastUpdateUserId",
            schema: "Summit",
            table: "SeminarExternalSpeaker",
            column: "LastUpdateUserId"
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "SeminarExternalSpeaker", schema: "Summit");
    }
}
