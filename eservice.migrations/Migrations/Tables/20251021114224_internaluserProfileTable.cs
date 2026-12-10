using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables;

/// <inheritdoc />
public partial class internaluserProfileTable : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "AspNetInternalUserProfile",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FullNameEn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                FullNameAr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                NationalId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                FkJobId = table.Column<int>(type: "int", nullable: false),
                FkDepartmentId = table.Column<int>(type: "int", nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetInternalUserProfile", x => x.Id);
                table.ForeignKey(
                    name: "FK_AspNetInternalUserProfile_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_AspNetInternalUserProfile_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_AspNetInternalUserProfile_Lookup_FkDepartmentId",
                    column: x => x.FkDepartmentId,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_AspNetInternalUserProfile_Lookup_FkJobId",
                    column: x => x.FkJobId,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
            }
        );

        migrationBuilder.CreateIndex(
            name: "IX_AspNetInternalUserProfile_CreationUserId",
            table: "AspNetInternalUserProfile",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AspNetInternalUserProfile_FkDepartmentId",
            table: "AspNetInternalUserProfile",
            column: "FkDepartmentId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AspNetInternalUserProfile_FkJobId",
            table: "AspNetInternalUserProfile",
            column: "FkJobId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AspNetInternalUserProfile_LastUpdateUserId",
            table: "AspNetInternalUserProfile",
            column: "LastUpdateUserId"
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "AspNetInternalUserProfile");
    }
}
