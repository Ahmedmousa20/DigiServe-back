using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class addCulomnsForInformative : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Informative_Lookup_FKCityId",
                schema: "Exhibition",
                table: "Informative");

            migrationBuilder.DropForeignKey(
                name: "FK_Informative_Lookup_FKLocationCategoryId",
                schema: "Exhibition",
                table: "Informative");

            migrationBuilder.DropForeignKey(
                name: "FK_Informative_Lookup_FKRegionId",
                schema: "Exhibition",
                table: "Informative");

            migrationBuilder.AlterColumn<int>(
                name: "FKRegionId",
                schema: "Exhibition",
                table: "Informative",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "FKLocationId",
                schema: "Exhibition",
                table: "Informative",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "FKLocationCategoryId",
                schema: "Exhibition",
                table: "Informative",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "FKCityId",
                schema: "Exhibition",
                table: "Informative",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "City",
                schema: "Exhibition",
                table: "Informative",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EventLayoutDocId",
                schema: "Exhibition",
                table: "Informative",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LocationDescription",
                schema: "Exhibition",
                table: "Informative",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LocationLink",
                schema: "Exhibition",
                table: "Informative",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MunicipalLicense",
                schema: "Exhibition",
                table: "Informative",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Neighborhood",
                schema: "Exhibition",
                table: "Informative",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Region",
                schema: "Exhibition",
                table: "Informative",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Street",
                schema: "Exhibition",
                table: "Informative",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Informative_FKLocationId",
                schema: "Exhibition",
                table: "Informative",
                column: "FKLocationId");

            migrationBuilder.AddForeignKey(
                name: "FK_Informative_CapabilitiesHeadquarter_FKLocationId",
                schema: "Exhibition",
                table: "Informative",
                column: "FKLocationId",
                principalSchema: "Accounts",
                principalTable: "CapabilitiesHeadquarter",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Informative_EnumValue_FKLocationCategoryId",
                schema: "Exhibition",
                table: "Informative",
                column: "FKLocationCategoryId",
                principalSchema: "Setting",
                principalTable: "EnumValue",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Informative_Lookup_FKRegionId",
                schema: "Exhibition",
                table: "Informative",
                column: "FKRegionId",
                principalSchema: "Lookup",
                principalTable: "Lookup",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Informative_SubLookup_FKCityId",
                schema: "Exhibition",
                table: "Informative",
                column: "FKCityId",
                principalSchema: "Lookup",
                principalTable: "SubLookup",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Informative_CapabilitiesHeadquarter_FKLocationId",
                schema: "Exhibition",
                table: "Informative");

            migrationBuilder.DropForeignKey(
                name: "FK_Informative_EnumValue_FKLocationCategoryId",
                schema: "Exhibition",
                table: "Informative");

            migrationBuilder.DropForeignKey(
                name: "FK_Informative_Lookup_FKRegionId",
                schema: "Exhibition",
                table: "Informative");

            migrationBuilder.DropForeignKey(
                name: "FK_Informative_SubLookup_FKCityId",
                schema: "Exhibition",
                table: "Informative");

            migrationBuilder.DropIndex(
                name: "IX_Informative_FKLocationId",
                schema: "Exhibition",
                table: "Informative");

            migrationBuilder.DropColumn(
                name: "City",
                schema: "Exhibition",
                table: "Informative");

            migrationBuilder.DropColumn(
                name: "EventLayoutDocId",
                schema: "Exhibition",
                table: "Informative");

            migrationBuilder.DropColumn(
                name: "LocationDescription",
                schema: "Exhibition",
                table: "Informative");

            migrationBuilder.DropColumn(
                name: "LocationLink",
                schema: "Exhibition",
                table: "Informative");

            migrationBuilder.DropColumn(
                name: "MunicipalLicense",
                schema: "Exhibition",
                table: "Informative");

            migrationBuilder.DropColumn(
                name: "Neighborhood",
                schema: "Exhibition",
                table: "Informative");

            migrationBuilder.DropColumn(
                name: "Region",
                schema: "Exhibition",
                table: "Informative");

            migrationBuilder.DropColumn(
                name: "Street",
                schema: "Exhibition",
                table: "Informative");

            migrationBuilder.AlterColumn<int>(
                name: "FKRegionId",
                schema: "Exhibition",
                table: "Informative",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "FKLocationId",
                schema: "Exhibition",
                table: "Informative",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "FKLocationCategoryId",
                schema: "Exhibition",
                table: "Informative",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "FKCityId",
                schema: "Exhibition",
                table: "Informative",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Informative_Lookup_FKCityId",
                schema: "Exhibition",
                table: "Informative",
                column: "FKCityId",
                principalSchema: "Lookup",
                principalTable: "Lookup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Informative_Lookup_FKLocationCategoryId",
                schema: "Exhibition",
                table: "Informative",
                column: "FKLocationCategoryId",
                principalSchema: "Lookup",
                principalTable: "Lookup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Informative_Lookup_FKRegionId",
                schema: "Exhibition",
                table: "Informative",
                column: "FKRegionId",
                principalSchema: "Lookup",
                principalTable: "Lookup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
