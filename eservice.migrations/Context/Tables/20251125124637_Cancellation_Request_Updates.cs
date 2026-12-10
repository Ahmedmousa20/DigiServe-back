using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Context.Tables;

/// <inheritdoc />
public partial class Cancellation_Request_Updates : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "Cancellation", schema: "Services");

        migrationBuilder.CreateTable(
            name: "CancellationRequest",
            schema: "Services",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                RequestNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                ParentRequestNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                CancellationReason = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                ConditionsAndTermsApproval = table.Column<bool>(type: "bit", nullable: false),
                FinancialFeesApproval = table.Column<bool>(type: "bit", nullable: false),
                InformationCorrectApproval = table.Column<bool>(type: "bit", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CancellationRequest", x => x.Id);
                table.ForeignKey(
                    name: "FK_CancellationRequest_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_CancellationRequest_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
            }
        );

        migrationBuilder.CreateIndex(
            name: "IX_CancellationRequest_CreationUserId",
            schema: "Services",
            table: "CancellationRequest",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_CancellationRequest_LastUpdateUserId",
            schema: "Services",
            table: "CancellationRequest",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_CancellationRequest_RequestNumber",
            schema: "Services",
            table: "CancellationRequest",
            column: "RequestNumber",
            unique: true
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "CancellationRequest", schema: "Services");

        migrationBuilder.CreateTable(
            name: "Cancellation",
            schema: "Services",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                ApplicationNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                CancellationReason = table.Column<string>(type: "nvarchar(max)", nullable: false),
                ConditionsAndTermsApproval = table.Column<bool>(type: "bit", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                FinancialFeesApproval = table.Column<bool>(type: "bit", nullable: false),
                InformationCorrectApproval = table.Column<bool>(type: "bit", nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                NameAr = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                NameEn = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                ParentRequestNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                RequestNumber = table.Column<string>(type: "nvarchar(450)", nullable: false),
                ShortName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Cancellation", x => x.Id);
                table.ForeignKey(
                    name: "FK_Cancellation_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_Cancellation_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
            }
        );

        migrationBuilder.CreateIndex(
            name: "IX_Cancellation_CreationUserId",
            schema: "Services",
            table: "Cancellation",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Cancellation_LastUpdateUserId",
            schema: "Services",
            table: "Cancellation",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Cancellation_RequestNumber",
            schema: "Services",
            table: "Cancellation",
            column: "RequestNumber",
            unique: true
        );
    }
}
