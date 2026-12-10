using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migraions.Tables
{
    /// <inheritdoc />
    public partial class add_governmental : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CapabilitiesHeadquarter_SubLookup_FKCityId",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter"
            );

            migrationBuilder.CreateTable(
                name: "Governmental",
                schema: "Accounts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                    FkLinkedAccountId = table.Column<int>(type: "int", nullable: false),
                    OrganizationCategory = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    Mailbox = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    FaxCode = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BuildingNumber = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    MailboxCode = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    Destrict = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    Street = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    City = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    SubNumber = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    ShortAddress = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    WebsiteUrl = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    AcceptanceAnd = table.Column<bool>(type: "bit", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreationUserId = table.Column<int>(type: "int", nullable: true),
                    LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Governmental", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Governmental_AspNetUserProfiles_CreationUserId",
                        column: x => x.CreationUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id"
                    );
                    table.ForeignKey(
                        name: "FK_Governmental_AspNetUserProfiles_LastUpdateUserId",
                        column: x => x.LastUpdateUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id"
                    );
                    table.ForeignKey(
                        name: "FK_Governmental_LinkedAccount_FkLinkedAccountId",
                        column: x => x.FkLinkedAccountId,
                        principalSchema: "Accounts",
                        principalTable: "LinkedAccount",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateIndex(
                name: "IX_Governmental_CreationUserId",
                schema: "Accounts",
                table: "Governmental",
                column: "CreationUserId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Governmental_FkLinkedAccountId",
                schema: "Accounts",
                table: "Governmental",
                column: "FkLinkedAccountId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Governmental_LastUpdateUserId",
                schema: "Accounts",
                table: "Governmental",
                column: "LastUpdateUserId"
            );

            migrationBuilder.AddForeignKey(
                name: "FK_CapabilitiesHeadquarter_Lookup_FKCityId",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                column: "FKCityId",
                principalSchema: "Lookup",
                principalTable: "Lookup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CapabilitiesHeadquarter_Lookup_FKCityId",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter"
            );

            migrationBuilder.DropTable(name: "Governmental", schema: "Accounts");

            migrationBuilder.AddForeignKey(
                name: "FK_CapabilitiesHeadquarter_SubLookup_FKCityId",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                column: "FKCityId",
                principalSchema: "Lookup",
                principalTable: "SubLookup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade
            );
        }
    }
}
