using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class createCharitableAccount : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CharitableOrganization",
                schema: "Accounts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FkLinkedAccountId = table.Column<int>(type: "int", nullable: false),
                    UnionNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CommercialActivityType = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    SourceOfCommercialLicense = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    AssociationName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RegistryStartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RegistryEndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AssociationType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OwnerOrExecutiveManagerName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IdentityNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PromotionalName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BaladyLicenseNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LicenseNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LicenseAttachmentDocId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BuildingNumber = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    PostalCode = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Destrict = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Street = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    City = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SubNumber = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    ShortAddress = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    FkOwnershipId = table.Column<int>(type: "int", nullable: true),
                    CEONameAr = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    CEONameEn = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    WebsiteUrl = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    RulesAndConditionsAcceptance = table.Column<bool>(type: "bit", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreationUserId = table.Column<int>(type: "int", nullable: true),
                    LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastUpdateUserId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CharitableOrganization", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CharitableOrganization_AspNetUserProfiles_CreationUserId",
                        column: x => x.CreationUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CharitableOrganization_AspNetUserProfiles_LastUpdateUserId",
                        column: x => x.LastUpdateUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CharitableOrganization_EnumValue_FkOwnershipId",
                        column: x => x.FkOwnershipId,
                        principalSchema: "Setting",
                        principalTable: "EnumValue",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CharitableOrganization_LinkedAccount_FkLinkedAccountId",
                        column: x => x.FkLinkedAccountId,
                        principalSchema: "Accounts",
                        principalTable: "LinkedAccount",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CharitableOrganization_CreationUserId",
                schema: "Accounts",
                table: "CharitableOrganization",
                column: "CreationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_CharitableOrganization_FkLinkedAccountId",
                schema: "Accounts",
                table: "CharitableOrganization",
                column: "FkLinkedAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_CharitableOrganization_FkOwnershipId",
                schema: "Accounts",
                table: "CharitableOrganization",
                column: "FkOwnershipId");

            migrationBuilder.CreateIndex(
                name: "IX_CharitableOrganization_LastUpdateUserId",
                schema: "Accounts",
                table: "CharitableOrganization",
                column: "LastUpdateUserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CharitableOrganization",
                schema: "Accounts");
        }
    }
}
