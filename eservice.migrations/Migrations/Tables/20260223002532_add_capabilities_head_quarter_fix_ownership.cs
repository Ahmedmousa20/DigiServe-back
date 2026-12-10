using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class add_capabilities_head_quarter_fix_ownership : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "UnionNumber",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50
            );

            migrationBuilder.AlterColumn<string>(
                name: "TouristLicenseNumber",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250
            );

            migrationBuilder.AlterColumn<string>(
                name: "TouristLicenseDocId",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)"
            );

            migrationBuilder.AlterColumn<DateTime>(
                name: "TourismDueDate",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2"
            );

            migrationBuilder.AlterColumn<double>(
                name: "TotalReceptionArea",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "float",
                nullable: true,
                oldClrType: typeof(double),
                oldType: "float"
            );

            migrationBuilder.AlterColumn<double>(
                name: "TotalRantedArea",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "float",
                nullable: true,
                oldClrType: typeof(double),
                oldType: "float"
            );

            migrationBuilder.AlterColumn<string>(
                name: "SubNumber",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250
            );

            migrationBuilder.AlterColumn<string>(
                name: "Street",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250
            );

            migrationBuilder.AlterColumn<int>(
                name: "StarsCount",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int"
            );

            migrationBuilder.AlterColumn<string>(
                name: "SourceOfCommercialLicense",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250
            );

            migrationBuilder.AlterColumn<string>(
                name: "SafetyLicenseNumber",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250
            );

            migrationBuilder.AlterColumn<string>(
                name: "SafetyLicenseDocId",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)"
            );

            migrationBuilder.AlterColumn<string>(
                name: "SSN",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250
            );

            migrationBuilder.AlterColumn<int>(
                name: "RoomsCount",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int"
            );

            migrationBuilder.AlterColumn<string>(
                name: "PromotionalName",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)"
            );

            migrationBuilder.AlterColumn<string>(
                name: "PostalCode",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250
            );

            migrationBuilder.AlterColumn<string>(
                name: "Phone",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250
            );

            migrationBuilder.AlterColumn<string>(
                name: "OwnershipCertificateDocId",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)"
            );

            migrationBuilder.AlterColumn<int>(
                name: "NumberParkingSpaces",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int"
            );

            migrationBuilder.AlterColumn<string>(
                name: "NameEn",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250
            );

            migrationBuilder.AlterColumn<string>(
                name: "NameAr",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250
            );

            migrationBuilder.AlterColumn<string>(
                name: "MyCountryLicenseNumber",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250
            );

            migrationBuilder.AlterColumn<string>(
                name: "MyCountryLicenseDocId",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)"
            );

            migrationBuilder.AlterColumn<DateTime>(
                name: "IssueDate",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2"
            );

            migrationBuilder.AlterColumn<int>(
                name: "FKTypeId",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int"
            );

            migrationBuilder.AlterColumn<int>(
                name: "FKSubCategoryId",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int"
            );

            migrationBuilder.AlterColumn<int>(
                name: "FKCategoryId",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int"
            );

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250
            );

            migrationBuilder.AlterColumn<DateTime>(
                name: "DueDate",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2"
            );

            migrationBuilder.AlterColumn<string>(
                name: "Destrict",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250
            );

            migrationBuilder.AlterColumn<string>(
                name: "CommercialActivityType",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250
            );

            migrationBuilder.AlterColumn<string>(
                name: "CEONameEn",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250
            );

            migrationBuilder.AlterColumn<string>(
                name: "CEONameAr",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250
            );

            migrationBuilder.AlterColumn<string>(
                name: "BuildingNumber",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250
            );

            migrationBuilder.AlterColumn<string>(
                name: "BioEn",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250
            );

            migrationBuilder.AlterColumn<string>(
                name: "BioAr",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250
            );

            migrationBuilder.AddColumn<int>(
                name: "FkOwnershipId",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "int",
                nullable: true
            );

            migrationBuilder.CreateIndex(
                name: "IX_CapabilitiesHeadquarter_FkOwnershipId",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                column: "FkOwnershipId"
            );

            migrationBuilder.AddForeignKey(
                name: "FK_CapabilitiesHeadquarter_EnumValue_FkOwnershipId",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                column: "FkOwnershipId",
                principalSchema: "Setting",
                principalTable: "EnumValue",
                principalColumn: "Id"
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CapabilitiesHeadquarter_EnumValue_FkOwnershipId",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter"
            );

            migrationBuilder.DropIndex(
                name: "IX_CapabilitiesHeadquarter_FkOwnershipId",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter"
            );

            migrationBuilder.DropColumn(name: "FkOwnershipId", schema: "Accounts", table: "CapabilitiesHeadquarter");

            migrationBuilder.AlterColumn<string>(
                name: "UnionNumber",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true
            );

            migrationBuilder.AlterColumn<string>(
                name: "TouristLicenseNumber",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250,
                oldNullable: true
            );

            migrationBuilder.AlterColumn<string>(
                name: "TouristLicenseDocId",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true
            );

            migrationBuilder.AlterColumn<DateTime>(
                name: "TourismDueDate",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true
            );

            migrationBuilder.AlterColumn<double>(
                name: "TotalReceptionArea",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "float",
                nullable: false,
                defaultValue: 0.0,
                oldClrType: typeof(double),
                oldType: "float",
                oldNullable: true
            );

            migrationBuilder.AlterColumn<double>(
                name: "TotalRantedArea",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "float",
                nullable: false,
                defaultValue: 0.0,
                oldClrType: typeof(double),
                oldType: "float",
                oldNullable: true
            );

            migrationBuilder.AlterColumn<string>(
                name: "SubNumber",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250,
                oldNullable: true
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
                oldType: "nvarchar(250)",
                oldMaxLength: 250,
                oldNullable: true
            );

            migrationBuilder.AlterColumn<int>(
                name: "StarsCount",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true
            );

            migrationBuilder.AlterColumn<string>(
                name: "SourceOfCommercialLicense",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250,
                oldNullable: true
            );

            migrationBuilder.AlterColumn<string>(
                name: "SafetyLicenseNumber",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250,
                oldNullable: true
            );

            migrationBuilder.AlterColumn<string>(
                name: "SafetyLicenseDocId",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true
            );

            migrationBuilder.AlterColumn<string>(
                name: "SSN",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250,
                oldNullable: true
            );

            migrationBuilder.AlterColumn<int>(
                name: "RoomsCount",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true
            );

            migrationBuilder.AlterColumn<string>(
                name: "PromotionalName",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true
            );

            migrationBuilder.AlterColumn<string>(
                name: "PostalCode",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250,
                oldNullable: true
            );

            migrationBuilder.AlterColumn<string>(
                name: "Phone",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250,
                oldNullable: true
            );

            migrationBuilder.AlterColumn<string>(
                name: "OwnershipCertificateDocId",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true
            );

            migrationBuilder.AlterColumn<int>(
                name: "NumberParkingSpaces",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true
            );

            migrationBuilder.AlterColumn<string>(
                name: "NameEn",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250,
                oldNullable: true
            );

            migrationBuilder.AlterColumn<string>(
                name: "NameAr",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250,
                oldNullable: true
            );

            migrationBuilder.AlterColumn<string>(
                name: "MyCountryLicenseNumber",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250,
                oldNullable: true
            );

            migrationBuilder.AlterColumn<string>(
                name: "MyCountryLicenseDocId",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true
            );

            migrationBuilder.AlterColumn<DateTime>(
                name: "IssueDate",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true
            );

            migrationBuilder.AlterColumn<int>(
                name: "FKTypeId",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true
            );

            migrationBuilder.AlterColumn<int>(
                name: "FKSubCategoryId",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true
            );

            migrationBuilder.AlterColumn<int>(
                name: "FKCategoryId",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true
            );

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250,
                oldNullable: true
            );

            migrationBuilder.AlterColumn<DateTime>(
                name: "DueDate",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true
            );

            migrationBuilder.AlterColumn<string>(
                name: "Destrict",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250,
                oldNullable: true
            );

            migrationBuilder.AlterColumn<string>(
                name: "CommercialActivityType",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250,
                oldNullable: true
            );

            migrationBuilder.AlterColumn<string>(
                name: "CEONameEn",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250,
                oldNullable: true
            );

            migrationBuilder.AlterColumn<string>(
                name: "CEONameAr",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250,
                oldNullable: true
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
                oldType: "nvarchar(250)",
                oldMaxLength: 250,
                oldNullable: true
            );

            migrationBuilder.AlterColumn<string>(
                name: "BioEn",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250,
                oldNullable: true
            );

            migrationBuilder.AlterColumn<string>(
                name: "BioAr",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250,
                oldNullable: true
            );
        }
    }
}
