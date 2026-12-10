using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables;

/// <inheritdoc />
public partial class addVisaAttestationRequest : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "VisaAttestationRequest",
            schema: "Services",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                RequestNumber = table.Column<string>(type: "nvarchar(450)", nullable: false),
                ParentRequestNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                MinistryOfForeignAffairsRequestNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                VisasCount = table.Column<int>(type: "int", nullable: false),
                Notes = table.Column<string>(type: "nvarchar(max)", nullable: false),
                ConfirmInformationAccuracy = table.Column<bool>(type: "bit", nullable: false),
                AgreeToTermsAndConditions = table.Column<bool>(type: "bit", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_VisaAttestationRequest", x => x.Id);
                table.ForeignKey(
                    name: "FK_VisaAttestationRequest_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_VisaAttestationRequest_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
            }
        );

        migrationBuilder.InsertData(
            schema: "Setting",
            table: "EnumValue",
            columns: new[]
            {
                "Id",
                "CreationDate",
                "CreationUserId",
                "Email",
                "FkEnumMainId",
                "IsActive",
                "LastUpdateDate",
                "LastUpdateUserId",
                "Name",
                "NameAr",
            },
            values: new object[]
            {
                89,
                new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                null,
                null,
                11,
                true,
                null,
                null,
                "Visa Attestation Request",
                "طلب تصديق على تأشيرة",
            }
        );

        migrationBuilder.CreateIndex(
            name: "IX_VisaAttestationRequest_CreationUserId",
            schema: "Services",
            table: "VisaAttestationRequest",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_VisaAttestationRequest_LastUpdateUserId",
            schema: "Services",
            table: "VisaAttestationRequest",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_VisaAttestationRequest_RequestNumber",
            schema: "Services",
            table: "VisaAttestationRequest",
            column: "RequestNumber",
            unique: true
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "VisaAttestationRequest", schema: "Services");

        migrationBuilder.DeleteData(schema: "Setting", table: "EnumValue", keyColumn: "Id", keyValue: 89);
    }
}
