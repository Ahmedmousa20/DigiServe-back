using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace infra.Migrations.Tables;

/// <inheritdoc />
public partial class addProfessionalScientificHealthAssociationAccount : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(schema: "Payment", table: "ServicePrice", keyColumn: "Id", keyValue: 15);

        migrationBuilder.DeleteData(schema: "Payment", table: "ServicePrice", keyColumn: "Id", keyValue: 16);

        migrationBuilder.DeleteData(schema: "Payment", table: "ServicePrice", keyColumn: "Id", keyValue: 17);

        migrationBuilder.CreateTable(
            name: "ProfessionalScientificHealthAssociation",
            schema: "Accounts",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FkLinkedAccountId = table.Column<int>(type: "int", nullable: false),
                UnionNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                CommercialActivityType = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                SourceOfCommercialLicense = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                AssociationName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                RegistryStartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                RegistryEndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                AssociationTypeId = table.Column<int>(type: "int", nullable: false),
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
                City = table.Column<int>(type: "int", nullable: false),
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
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ProfessionalScientificHealthAssociation", x => x.Id);
                table.ForeignKey(
                    name: "FK_ProfessionalScientificHealthAssociation_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ProfessionalScientificHealthAssociation_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ProfessionalScientificHealthAssociation_EnumValue_FkOwnershipId",
                    column: x => x.FkOwnershipId,
                    principalSchema: "Setting",
                    principalTable: "EnumValue",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ProfessionalScientificHealthAssociation_LinkedAccount_FkLinkedAccountId",
                    column: x => x.FkLinkedAccountId,
                    principalSchema: "Accounts",
                    principalTable: "LinkedAccount",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.UpdateData(
            schema: "Payment",
            table: "ServicePrice",
            keyColumn: "Id",
            keyValue: 1,
            column: "Local",
            value: true
        );

        migrationBuilder.UpdateData(
            schema: "Payment",
            table: "ServicePrice",
            keyColumn: "Id",
            keyValue: 4,
            column: "New",
            value: 1000.0
        );

        migrationBuilder.CreateIndex(
            name: "IX_ProfessionalScientificHealthAssociation_CreationUserId",
            schema: "Accounts",
            table: "ProfessionalScientificHealthAssociation",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ProfessionalScientificHealthAssociation_FkLinkedAccountId",
            schema: "Accounts",
            table: "ProfessionalScientificHealthAssociation",
            column: "FkLinkedAccountId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ProfessionalScientificHealthAssociation_FkOwnershipId",
            schema: "Accounts",
            table: "ProfessionalScientificHealthAssociation",
            column: "FkOwnershipId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ProfessionalScientificHealthAssociation_LastUpdateUserId",
            schema: "Accounts",
            table: "ProfessionalScientificHealthAssociation",
            column: "LastUpdateUserId"
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "ProfessionalScientificHealthAssociation", schema: "Accounts");

        migrationBuilder.UpdateData(
            schema: "Payment",
            table: "ServicePrice",
            keyColumn: "Id",
            keyValue: 1,
            column: "Local",
            value: null
        );

        migrationBuilder.UpdateData(
            schema: "Payment",
            table: "ServicePrice",
            keyColumn: "Id",
            keyValue: 4,
            column: "New",
            value: 500.0
        );

        migrationBuilder.InsertData(
            schema: "Payment",
            table: "ServicePrice",
            columns: new[]
            {
                "Id",
                "Cancellation",
                "CreationDate",
                "CreationUserId",
                "FkServiceId",
                "LastUpdateDate",
                "LastUpdateUserId",
                "Local",
                "ModificatonDate",
                "ModificatonLocation",
                "New",
                "NumberOfWeeks",
                "WeekDurationInDays",
            },
            values: new object[,]
            {
                {
                    15,
                    1000.0,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    9,
                    null,
                    null,
                    null,
                    1000.0,
                    1000.0,
                    20000.0,
                    2,
                    7,
                },
                {
                    16,
                    1000.0,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    9,
                    null,
                    null,
                    null,
                    1000.0,
                    1000.0,
                    30000.0,
                    3,
                    7,
                },
                {
                    17,
                    1000.0,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    9,
                    null,
                    null,
                    null,
                    1000.0,
                    1000.0,
                    40000.0,
                    4,
                    7,
                },
            }
        );
    }
}
