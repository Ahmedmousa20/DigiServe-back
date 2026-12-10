using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class add_capabilities_head_quarter_new_updates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(name: "IsPriceIncludesProvidedServices", schema: "Accounts", table: "Hall");

            migrationBuilder.DropColumn(name: "PriceForRentPerDay", schema: "Accounts", table: "Hall");

            migrationBuilder.DropColumn(name: "RegisterArea", schema: "Accounts", table: "Hall");

            migrationBuilder.DropColumn(
                name: "ActivityCommercialType",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter"
            );

            migrationBuilder.DropColumn(
                name: "ActivityCommercialTypeAr",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter"
            );

            migrationBuilder.DropColumn(name: "AdditionalNumber", schema: "Accounts", table: "CapabilitiesHeadquarter");

            migrationBuilder.DropColumn(name: "IsEmailVerified", schema: "Accounts", table: "CapabilitiesHeadquarter");

            migrationBuilder.DropColumn(
                name: "LicanceCountryAttachment",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter"
            );

            migrationBuilder.DropColumn(
                name: "LicanceCountryNumber",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter"
            );

            migrationBuilder.DropColumn(
                name: "LicanceSafetyAttachment",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter"
            );

            migrationBuilder.DropColumn(name: "PhoneNumber", schema: "Accounts", table: "CapabilitiesHeadquarter");

            migrationBuilder.DropColumn(name: "PostNumber", schema: "Accounts", table: "CapabilitiesHeadquarter");

            migrationBuilder.DropColumn(name: "PublicName", schema: "Accounts", table: "CapabilitiesHeadquarter");

            migrationBuilder.DropColumn(name: "RegionName", schema: "Accounts", table: "CapabilitiesHeadquarter");

            migrationBuilder.DropColumn(name: "RegionNameAr", schema: "Accounts", table: "CapabilitiesHeadquarter");

            migrationBuilder.DropColumn(
                name: "SourceCommercialName",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter"
            );

            migrationBuilder.RenameColumn(
                name: "StartLicanceDate",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                newName: "TourismDueDate"
            );

            migrationBuilder.RenameColumn(
                name: "RulesAcceptance",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                newName: "RulesAndConditionsAcceptance"
            );

            migrationBuilder.RenameColumn(
                name: "ReceptionArea",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                newName: "TotalReceptionArea"
            );

            migrationBuilder.RenameColumn(
                name: "ParkingNumber",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                newName: "TotalRantedArea"
            );

            migrationBuilder.RenameColumn(
                name: "MarketingBio",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                newName: "TouristLicenseDocId"
            );

            migrationBuilder.RenameColumn(
                name: "AnnualConfirmationDate",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                newName: "IssueDate"
            );

            migrationBuilder.AlterColumn<string>(
                name: "NameEn",
                schema: "Accounts",
                table: "Hall",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100
            );

            migrationBuilder.AlterColumn<string>(
                name: "NameAr",
                schema: "Accounts",
                table: "Hall",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100
            );

            migrationBuilder.AddColumn<int>(
                name: "FkSubCategoryId",
                schema: "Accounts",
                table: "Hall",
                type: "int",
                nullable: false,
                defaultValue: 0
            );

            migrationBuilder.AlterColumn<string>(
                name: "Street",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true
            );

            migrationBuilder.AlterColumn<string>(
                name: "SafetyLicenseNumber",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100
            );

            migrationBuilder.AlterColumn<string>(
                name: "NameEn",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)"
            );

            migrationBuilder.AlterColumn<string>(
                name: "NameAr",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)"
            );

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50
            );

            migrationBuilder.AlterColumn<string>(
                name: "BuildingNumber",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true
            );

            migrationBuilder.AddColumn<string>(
                name: "BioAr",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                defaultValue: ""
            );

            migrationBuilder.AddColumn<string>(
                name: "BioEn",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                defaultValue: ""
            );

            migrationBuilder.AddColumn<string>(
                name: "CEONameAr",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                defaultValue: ""
            );

            migrationBuilder.AddColumn<string>(
                name: "CEONameEn",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                defaultValue: ""
            );

            migrationBuilder.AddColumn<string>(
                name: "CommercialActivityType",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                defaultValue: ""
            );

            migrationBuilder.AddColumn<string>(
                name: "Destrict",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                defaultValue: ""
            );

            migrationBuilder.AddColumn<DateTime>(
                name: "DueDate",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
            );

            migrationBuilder.AddColumn<int>(
                name: "FKCategoryId",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "int",
                nullable: true
            );

            migrationBuilder.AddColumn<int>(
                name: "FKSubCategoryId",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "int",
                nullable: true
            );

            migrationBuilder.AddColumn<int>(
                name: "FKTypeId",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "int",
                nullable: true
            );

            migrationBuilder.AddColumn<string>(
                name: "MarketingDocId",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(max)",
                nullable: true
            );

            migrationBuilder.AddColumn<string>(
                name: "MyCountryLicenseDocId",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: ""
            );

            migrationBuilder.AddColumn<string>(
                name: "MyCountryLicenseNumber",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                defaultValue: ""
            );

            migrationBuilder.AddColumn<int>(
                name: "NumberParkingSpaces",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "int",
                nullable: false,
                defaultValue: 0
            );

            migrationBuilder.AddColumn<string>(
                name: "OwnershipCertificateDocId",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: ""
            );

            migrationBuilder.AddColumn<string>(
                name: "Phone",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                defaultValue: ""
            );

            migrationBuilder.AddColumn<string>(
                name: "PostalCode",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                defaultValue: ""
            );

            migrationBuilder.AddColumn<string>(
                name: "PromotionalName",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: ""
            );

            migrationBuilder.AddColumn<int>(
                name: "RoomsCount",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "int",
                nullable: false,
                defaultValue: 0
            );

            migrationBuilder.AddColumn<string>(
                name: "SSN",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                defaultValue: ""
            );

            migrationBuilder.AddColumn<string>(
                name: "SafetyLicenseDocId",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: ""
            );

            migrationBuilder.AddColumn<string>(
                name: "ShortAddress",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                defaultValue: ""
            );

            migrationBuilder.AddColumn<string>(
                name: "SourceOfCommercialLicense",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                defaultValue: ""
            );

            migrationBuilder.AddColumn<int>(
                name: "StarsCount",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "int",
                nullable: false,
                defaultValue: 0
            );

            migrationBuilder.AddColumn<string>(
                name: "SubNumber",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                defaultValue: ""
            );

            migrationBuilder.AddColumn<string>(
                name: "TouristLicenseNumber",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                defaultValue: ""
            );

            migrationBuilder.AddColumn<string>(
                name: "WebsiteUrl",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(1024)",
                maxLength: 1024,
                nullable: true
            );

            migrationBuilder.CreateTable(
                name: "HallGallery",
                schema: "Accounts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                    FkHallId = table.Column<int>(type: "int", nullable: false),
                    PhotoId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreationUserId = table.Column<int>(type: "int", nullable: true),
                    LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HallGallery", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HallGallery_Hall_FkHallId",
                        column: x => x.FkHallId,
                        principalSchema: "Accounts",
                        principalTable: "Hall",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "SubEnumValue",
                schema: "Setting",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    NameEn = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    FkEnumValueId = table.Column<int>(type: "int", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreationUserId = table.Column<int>(type: "int", nullable: true),
                    LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SubEnumValue", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SubEnumValue_AspNetUserProfiles_CreationUserId",
                        column: x => x.CreationUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id"
                    );
                    table.ForeignKey(
                        name: "FK_SubEnumValue_AspNetUserProfiles_LastUpdateUserId",
                        column: x => x.LastUpdateUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id"
                    );
                    table.ForeignKey(
                        name: "FK_SubEnumValue_EnumValue_FkEnumValueId",
                        column: x => x.FkEnumValueId,
                        principalSchema: "Setting",
                        principalTable: "EnumValue",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            //migrationBuilder.InsertData(
            //    schema: "Setting",
            //    table: "EnumValue",
            //    columns: new[]
            //    {
            //        "Id",
            //        "CreationDate",
            //        "CreationUserId",
            //        "Email",
            //        "FkEnumMainId",
            //        "IsActive",
            //        "LastUpdateDate",
            //        "LastUpdateUserId",
            //        "Name",
            //        "NameAr",
            //    },
            //    values: new object[]
            //    {
            //        85,
            //        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
            //        null,
            //        null,
            //        13,
            //        true,
            //        null,
            //        null,
            //        "The seminar modification request has been approved",
            //        "تمت الموافقة على طلب التعديل لخدمة ندوة",
            //    }
            //);

            migrationBuilder.CreateIndex(
                name: "IX_CapabilitiesHeadquarter_FKCategoryId",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                column: "FKCategoryId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_CapabilitiesHeadquarter_FKSubCategoryId",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                column: "FKSubCategoryId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_CapabilitiesHeadquarter_FKTypeId",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                column: "FKTypeId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_HallGallery_FkHallId",
                schema: "Accounts",
                table: "HallGallery",
                column: "FkHallId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_SubEnumValue_CreationUserId",
                schema: "Setting",
                table: "SubEnumValue",
                column: "CreationUserId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_SubEnumValue_FkEnumValueId",
                schema: "Setting",
                table: "SubEnumValue",
                column: "FkEnumValueId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_SubEnumValue_LastUpdateUserId",
                schema: "Setting",
                table: "SubEnumValue",
                column: "LastUpdateUserId"
            );

            migrationBuilder.AddForeignKey(
                name: "FK_CapabilitiesHeadquarter_EnumValue_FKCategoryId",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                column: "FKCategoryId",
                principalSchema: "Setting",
                principalTable: "EnumValue",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict
            );

            migrationBuilder.AddForeignKey(
                name: "FK_CapabilitiesHeadquarter_EnumValue_FKTypeId",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                column: "FKTypeId",
                principalSchema: "Setting",
                principalTable: "EnumValue",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict
            );

            migrationBuilder.AddForeignKey(
                name: "FK_CapabilitiesHeadquarter_SubEnumValue_FKSubCategoryId",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                column: "FKSubCategoryId",
                principalSchema: "Setting",
                principalTable: "SubEnumValue",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CapabilitiesHeadquarter_EnumValue_FKCategoryId",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter"
            );

            migrationBuilder.DropForeignKey(
                name: "FK_CapabilitiesHeadquarter_EnumValue_FKTypeId",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter"
            );

            migrationBuilder.DropForeignKey(
                name: "FK_CapabilitiesHeadquarter_SubEnumValue_FKSubCategoryId",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter"
            );

            migrationBuilder.DropTable(name: "HallGallery", schema: "Accounts");

            migrationBuilder.DropTable(name: "SubEnumValue", schema: "Setting");

            migrationBuilder.DropIndex(
                name: "IX_CapabilitiesHeadquarter_FKCategoryId",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter"
            );

            migrationBuilder.DropIndex(
                name: "IX_CapabilitiesHeadquarter_FKSubCategoryId",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter"
            );

            migrationBuilder.DropIndex(
                name: "IX_CapabilitiesHeadquarter_FKTypeId",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter"
            );

            migrationBuilder.DeleteData(schema: "Setting", table: "EnumValue", keyColumn: "Id", keyValue: 85);

            migrationBuilder.DropColumn(name: "FkSubCategoryId", schema: "Accounts", table: "Hall");

            migrationBuilder.DropColumn(name: "BioAr", schema: "Accounts", table: "CapabilitiesHeadquarter");

            migrationBuilder.DropColumn(name: "BioEn", schema: "Accounts", table: "CapabilitiesHeadquarter");

            migrationBuilder.DropColumn(name: "CEONameAr", schema: "Accounts", table: "CapabilitiesHeadquarter");

            migrationBuilder.DropColumn(name: "CEONameEn", schema: "Accounts", table: "CapabilitiesHeadquarter");

            migrationBuilder.DropColumn(
                name: "CommercialActivityType",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter"
            );

            migrationBuilder.DropColumn(name: "Destrict", schema: "Accounts", table: "CapabilitiesHeadquarter");

            migrationBuilder.DropColumn(name: "DueDate", schema: "Accounts", table: "CapabilitiesHeadquarter");

            migrationBuilder.DropColumn(name: "FKCategoryId", schema: "Accounts", table: "CapabilitiesHeadquarter");

            migrationBuilder.DropColumn(name: "FKSubCategoryId", schema: "Accounts", table: "CapabilitiesHeadquarter");

            migrationBuilder.DropColumn(name: "FKTypeId", schema: "Accounts", table: "CapabilitiesHeadquarter");

            migrationBuilder.DropColumn(name: "MarketingDocId", schema: "Accounts", table: "CapabilitiesHeadquarter");

            migrationBuilder.DropColumn(
                name: "MyCountryLicenseDocId",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter"
            );

            migrationBuilder.DropColumn(
                name: "MyCountryLicenseNumber",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter"
            );

            migrationBuilder.DropColumn(
                name: "NumberParkingSpaces",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter"
            );

            migrationBuilder.DropColumn(
                name: "OwnershipCertificateDocId",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter"
            );

            migrationBuilder.DropColumn(name: "Phone", schema: "Accounts", table: "CapabilitiesHeadquarter");

            migrationBuilder.DropColumn(name: "PostalCode", schema: "Accounts", table: "CapabilitiesHeadquarter");

            migrationBuilder.DropColumn(name: "PromotionalName", schema: "Accounts", table: "CapabilitiesHeadquarter");

            migrationBuilder.DropColumn(name: "RoomsCount", schema: "Accounts", table: "CapabilitiesHeadquarter");

            migrationBuilder.DropColumn(name: "SSN", schema: "Accounts", table: "CapabilitiesHeadquarter");

            migrationBuilder.DropColumn(
                name: "SafetyLicenseDocId",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter"
            );

            migrationBuilder.DropColumn(name: "ShortAddress", schema: "Accounts", table: "CapabilitiesHeadquarter");

            migrationBuilder.DropColumn(
                name: "SourceOfCommercialLicense",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter"
            );

            migrationBuilder.DropColumn(name: "StarsCount", schema: "Accounts", table: "CapabilitiesHeadquarter");

            migrationBuilder.DropColumn(name: "SubNumber", schema: "Accounts", table: "CapabilitiesHeadquarter");

            migrationBuilder.DropColumn(
                name: "TouristLicenseNumber",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter"
            );

            migrationBuilder.DropColumn(name: "WebsiteUrl", schema: "Accounts", table: "CapabilitiesHeadquarter");

            migrationBuilder.RenameColumn(
                name: "TouristLicenseDocId",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                newName: "MarketingBio"
            );

            migrationBuilder.RenameColumn(
                name: "TourismDueDate",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                newName: "StartLicanceDate"
            );

            migrationBuilder.RenameColumn(
                name: "TotalReceptionArea",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                newName: "ReceptionArea"
            );

            migrationBuilder.RenameColumn(
                name: "TotalRantedArea",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                newName: "ParkingNumber"
            );

            migrationBuilder.RenameColumn(
                name: "RulesAndConditionsAcceptance",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                newName: "RulesAcceptance"
            );

            migrationBuilder.RenameColumn(
                name: "IssueDate",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                newName: "AnnualConfirmationDate"
            );

            migrationBuilder.AlterColumn<string>(
                name: "NameEn",
                schema: "Accounts",
                table: "Hall",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250
            );

            migrationBuilder.AlterColumn<string>(
                name: "NameAr",
                schema: "Accounts",
                table: "Hall",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250
            );

            migrationBuilder.AddColumn<bool>(
                name: "IsPriceIncludesProvidedServices",
                schema: "Accounts",
                table: "Hall",
                type: "bit",
                nullable: false,
                defaultValue: false
            );

            migrationBuilder.AddColumn<double>(
                name: "PriceForRentPerDay",
                schema: "Accounts",
                table: "Hall",
                type: "float",
                nullable: false,
                defaultValue: 0.0
            );

            migrationBuilder.AddColumn<double>(
                name: "RegisterArea",
                schema: "Accounts",
                table: "Hall",
                type: "float",
                nullable: false,
                defaultValue: 0.0
            );

            migrationBuilder.AlterColumn<string>(
                name: "Street",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250
            );

            migrationBuilder.AlterColumn<string>(
                name: "SafetyLicenseNumber",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250
            );

            migrationBuilder.AlterColumn<string>(
                name: "NameEn",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250
            );

            migrationBuilder.AlterColumn<string>(
                name: "NameAr",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250
            );

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250
            );

            migrationBuilder.AlterColumn<string>(
                name: "BuildingNumber",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250
            );

            migrationBuilder.AddColumn<string>(
                name: "ActivityCommercialType",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: ""
            );

            migrationBuilder.AddColumn<string>(
                name: "ActivityCommercialTypeAr",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: ""
            );

            migrationBuilder.AddColumn<string>(
                name: "AdditionalNumber",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true
            );

            migrationBuilder.AddColumn<bool>(
                name: "IsEmailVerified",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "bit",
                nullable: false,
                defaultValue: false
            );

            migrationBuilder.AddColumn<string>(
                name: "LicanceCountryAttachment",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: ""
            );

            migrationBuilder.AddColumn<string>(
                name: "LicanceCountryNumber",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true
            );

            migrationBuilder.AddColumn<string>(
                name: "LicanceSafetyAttachment",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: ""
            );

            migrationBuilder.AddColumn<string>(
                name: "PhoneNumber",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: ""
            );

            migrationBuilder.AddColumn<string>(
                name: "PostNumber",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true
            );

            migrationBuilder.AddColumn<string>(
                name: "PublicName",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(600)",
                maxLength: 600,
                nullable: true
            );

            migrationBuilder.AddColumn<string>(
                name: "RegionName",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: ""
            );

            migrationBuilder.AddColumn<string>(
                name: "RegionNameAr",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: ""
            );

            migrationBuilder.AddColumn<string>(
                name: "SourceCommercialName",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true
            );
        }
    }
}
