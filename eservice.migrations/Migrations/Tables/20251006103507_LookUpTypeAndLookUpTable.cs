using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables;

/// <inheritdoc />
public partial class LookUpTypeAndLookUpTable : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "LookupType",
            schema: "Lookup",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                Type_Ar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Type_En = table.Column<string>(type: "nvarchar(max)", nullable: true),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                ConcurrencyUpdateVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_LookupType", x => x.Id);
                table.ForeignKey(
                    name: "FK_LookupType_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_LookupType_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "Lookup",
            schema: "Lookup",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                Lookup_Ar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Lookup_En = table.Column<string>(type: "nvarchar(max)", nullable: true),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                Fk_LookupType = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                ConcurrencyUpdateVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Lookup", x => x.Id);
                table.ForeignKey(
                    name: "FK_Lookup_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_Lookup_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_Lookup_LookupType_Fk_LookupType",
                    column: x => x.Fk_LookupType,
                    principalSchema: "Lookup",
                    principalTable: "LookupType",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateIndex(
            name: "IX_Lookup_CreationUserId",
            schema: "Lookup",
            table: "Lookup",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Lookup_Fk_LookupType",
            schema: "Lookup",
            table: "Lookup",
            column: "Fk_LookupType"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Lookup_LastUpdateUserId",
            schema: "Lookup",
            table: "Lookup",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_LookupType_CreationUserId",
            schema: "Lookup",
            table: "LookupType",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_LookupType_LastUpdateUserId",
            schema: "Lookup",
            table: "LookupType",
            column: "LastUpdateUserId"
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "Lookup", schema: "Lookup");

        migrationBuilder.DropTable(name: "LookupType", schema: "Lookup");
    }
}
