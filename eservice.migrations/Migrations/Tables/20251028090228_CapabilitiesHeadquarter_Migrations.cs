using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables;

/// <inheritdoc />
public partial class CapabilitiesHeadquarter_Migrations : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(name: "Accounts");

        migrationBuilder.RenameTable(
            name: "LinkedAccount",
            schema: "Orders",
            newName: "LinkedAccount",
            newSchema: "Accounts"
        );

        migrationBuilder.RenameTable(
            name: "HallService",
            schema: "Services",
            newName: "HallService",
            newSchema: "Accounts"
        );

        migrationBuilder.RenameTable(
            name: "HallFeature",
            schema: "Services",
            newName: "HallFeature",
            newSchema: "Accounts"
        );

        migrationBuilder.RenameTable(name: "Hall", schema: "Services", newName: "Hall", newSchema: "Accounts");

        migrationBuilder.RenameTable(name: "Companies", schema: "Orders", newName: "Companies", newSchema: "Accounts");

        migrationBuilder.AddColumn<int>(
            name: "CapabilitiesHeadquarterId",
            schema: "Accounts",
            table: "Hall",
            type: "int",
            nullable: true
        );

        migrationBuilder.CreateTable(
            name: "CapabilitiesHeadquarter",
            schema: "Accounts",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                UnionNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                NameAr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                NameEn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                SourceCommercialName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                ActivityCommercialType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                ActivityCommercialTypeAr = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                StartLicanceDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                AnnualConfirmationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                LicanceCountryNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                PublicName = table.Column<string>(type: "nvarchar(600)", maxLength: 600, nullable: true),
                LicanceCountryAttachment = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                SafetyLicenseNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                LicanceSafetyAttachment = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                BuildingNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                RegionName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                RegionNameAr = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                PostNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                Street = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                CityAr = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                CityEn = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                AdditionalNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                ReceptionArea = table.Column<double>(type: "float", nullable: false),
                ParkingNumber = table.Column<double>(type: "float", nullable: false),
                TotalArea = table.Column<double>(type: "float", nullable: false),
                MarketingBio = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Email = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                IsEmailVerified = table.Column<bool>(type: "bit", nullable: false),
                PhoneNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                RulesAcceptance = table.Column<bool>(type: "bit", nullable: false),
                FkLinkedAccountId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CapabilitiesHeadquarter", x => x.Id);
                table.ForeignKey(
                    name: "FK_CapabilitiesHeadquarter_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_CapabilitiesHeadquarter_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_CapabilitiesHeadquarter_LinkedAccount_FkLinkedAccountId",
                    column: x => x.FkLinkedAccountId,
                    principalSchema: "Accounts",
                    principalTable: "LinkedAccount",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateIndex(
            name: "IX_Hall_CapabilitiesHeadquarterId",
            schema: "Accounts",
            table: "Hall",
            column: "CapabilitiesHeadquarterId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_CapabilitiesHeadquarter_CreationUserId",
            schema: "Accounts",
            table: "CapabilitiesHeadquarter",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_CapabilitiesHeadquarter_FkLinkedAccountId",
            schema: "Accounts",
            table: "CapabilitiesHeadquarter",
            column: "FkLinkedAccountId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_CapabilitiesHeadquarter_LastUpdateUserId",
            schema: "Accounts",
            table: "CapabilitiesHeadquarter",
            column: "LastUpdateUserId"
        );

        migrationBuilder.AddForeignKey(
            name: "FK_Hall_CapabilitiesHeadquarter_CapabilitiesHeadquarterId",
            schema: "Accounts",
            table: "Hall",
            column: "CapabilitiesHeadquarterId",
            principalSchema: "Accounts",
            principalTable: "CapabilitiesHeadquarter",
            principalColumn: "Id"
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Hall_CapabilitiesHeadquarter_CapabilitiesHeadquarterId",
            schema: "Accounts",
            table: "Hall"
        );

        migrationBuilder.DropTable(name: "CapabilitiesHeadquarter", schema: "Accounts");

        migrationBuilder.DropIndex(name: "IX_Hall_CapabilitiesHeadquarterId", schema: "Accounts", table: "Hall");

        migrationBuilder.DropColumn(name: "CapabilitiesHeadquarterId", schema: "Accounts", table: "Hall");

        migrationBuilder.EnsureSchema(name: "Orders");

        migrationBuilder.RenameTable(
            name: "LinkedAccount",
            schema: "Accounts",
            newName: "LinkedAccount",
            newSchema: "Orders"
        );

        migrationBuilder.RenameTable(
            name: "HallService",
            schema: "Accounts",
            newName: "HallService",
            newSchema: "Services"
        );

        migrationBuilder.RenameTable(
            name: "HallFeature",
            schema: "Accounts",
            newName: "HallFeature",
            newSchema: "Services"
        );

        migrationBuilder.RenameTable(name: "Hall", schema: "Accounts", newName: "Hall", newSchema: "Services");

        migrationBuilder.RenameTable(name: "Companies", schema: "Accounts", newName: "Companies", newSchema: "Orders");
    }
}
