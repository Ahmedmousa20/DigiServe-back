using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables;

/// <inheritdoc />
public partial class Company_LinkedAccount : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "LinkedAccounts",
            columns: table => new
            {
                Id = table
                    .Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                EntityTypeId = table.Column<int>(type: "int", nullable: false),
                UserProfileId = table.Column<int>(type: "int", nullable: false),
                StatusId = table.Column<int>(type: "int", nullable: false),
                Number = table.Column<string>(
                    type: "nvarchar(600)",
                    maxLength: 600,
                    nullable: false
                ),
                ManagerPhoneNumber = table.Column<string>(
                    type: "nvarchar(600)",
                    maxLength: 600,
                    nullable: false
                ),
                Name = table.Column<string>(type: "nvarchar(600)", maxLength: 600, nullable: false),
                Email = table.Column<string>(
                    type: "nvarchar(600)",
                    maxLength: 600,
                    nullable: false
                ),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                ConcurrencyUpdateVersion = table.Column<byte[]>(
                    type: "rowversion",
                    rowVersion: true,
                    nullable: false
                ),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_LinkedAccounts", x => x.Id);
                table.ForeignKey(
                    name: "FK_LinkedAccounts_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_LinkedAccounts_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_LinkedAccounts_AspNetUserProfiles_UserProfileId",
                    column: x => x.UserProfileId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_LinkedAccounts_Status_StatusId",
                    column: x => x.StatusId,
                    principalSchema: "Lookup",
                    principalTable: "Status",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "Companies",
            columns: table => new
            {
                Id = table
                    .Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                AnnualConfirmationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                UnionNumber = table.Column<string>(
                    type: "nvarchar(600)",
                    maxLength: 600,
                    nullable: false
                ),
                ExpirationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                ActivityCommercialType = table.Column<string>(
                    type: "nvarchar(600)",
                    maxLength: 600,
                    nullable: false
                ),
                SourceCommercialName = table.Column<string>(
                    type: "nvarchar(600)",
                    maxLength: 600,
                    nullable: false
                ),
                Name = table.Column<string>(type: "nvarchar(600)", maxLength: 600, nullable: false),
                LicanceStatus = table.Column<string>(
                    type: "nvarchar(600)",
                    maxLength: 600,
                    nullable: false
                ),
                StartLicanceDate = table.Column<DateTime>(
                    type: "datetime2",
                    maxLength: 600,
                    nullable: false
                ),
                ExpirationLicanceDate = table.Column<DateTime>(
                    type: "datetime2",
                    maxLength: 600,
                    nullable: false
                ),
                CompanyType = table.Column<string>(
                    type: "nvarchar(600)",
                    maxLength: 600,
                    nullable: false
                ),
                OwnerName = table.Column<string>(
                    type: "nvarchar(600)",
                    maxLength: 600,
                    nullable: false
                ),
                SSN = table.Column<string>(type: "nvarchar(600)", maxLength: 600, nullable: false),
                PublicName = table.Column<string>(
                    type: "nvarchar(600)",
                    maxLength: 600,
                    nullable: false
                ),
                LicanceCountryNumber = table.Column<string>(
                    type: "nvarchar(600)",
                    maxLength: 600,
                    nullable: false
                ),
                BuildingNumber = table.Column<string>(
                    type: "nvarchar(600)",
                    maxLength: 600,
                    nullable: false
                ),
                RegionName = table.Column<string>(
                    type: "nvarchar(600)",
                    maxLength: 600,
                    nullable: false
                ),
                PostNumber = table.Column<string>(
                    type: "nvarchar(600)",
                    maxLength: 600,
                    nullable: false
                ),
                Street = table.Column<string>(
                    type: "nvarchar(600)",
                    maxLength: 600,
                    nullable: false
                ),
                City = table.Column<string>(type: "nvarchar(600)", maxLength: 600, nullable: false),
                AdditionalNumber = table.Column<string>(
                    type: "nvarchar(600)",
                    maxLength: 600,
                    nullable: false
                ),
                WebsiteUrl = table.Column<string>(
                    type: "nvarchar(600)",
                    maxLength: 600,
                    nullable: true
                ),
                Email = table.Column<string>(
                    type: "nvarchar(600)",
                    maxLength: 600,
                    nullable: false
                ),
                IsEmailVerified = table.Column<bool>(type: "bit", nullable: false),
                RulesAcceptance = table.Column<bool>(type: "bit", nullable: false),
                LinkedAccountId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                ConcurrencyUpdateVersion = table.Column<byte[]>(
                    type: "rowversion",
                    rowVersion: true,
                    nullable: false
                ),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Companies", x => x.Id);
                table.ForeignKey(
                    name: "FK_Companies_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_Companies_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_Companies_LinkedAccounts_LinkedAccountId",
                    column: x => x.LinkedAccountId,
                    principalTable: "LinkedAccounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateIndex(
            name: "IX_Companies_CreationUserId",
            table: "Companies",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Companies_LastUpdateUserId",
            table: "Companies",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Companies_LinkedAccountId",
            table: "Companies",
            column: "LinkedAccountId",
            unique: true
        );

        migrationBuilder.CreateIndex(
            name: "IX_LinkedAccounts_CreationUserId",
            table: "LinkedAccounts",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_LinkedAccounts_LastUpdateUserId",
            table: "LinkedAccounts",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_LinkedAccounts_StatusId",
            table: "LinkedAccounts",
            column: "StatusId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_LinkedAccounts_UserProfileId",
            table: "LinkedAccounts",
            column: "UserProfileId",
            unique: true
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "Companies");

        migrationBuilder.DropTable(name: "LinkedAccounts");
    }
}
