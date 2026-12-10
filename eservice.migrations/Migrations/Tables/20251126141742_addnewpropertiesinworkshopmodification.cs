using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class addnewpropertiesinworkshopmodification : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Workshop_Modification_Lookup_FKLocationCategoryId",
                schema: "Meetings",
                table: "Workshop_Modification");

            migrationBuilder.DeleteData(
                schema: "Setting",
                table: "SystemSetting",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.AddColumn<decimal>(
                name: "AmountOfRentedSpace",
                schema: "Meetings",
                table: "Workshop_Modification",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BokkEventLocationDocId",
                schema: "Meetings",
                table: "Workshop_Modification",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CityName",
                schema: "Meetings",
                table: "Workshop_Modification",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EventLayoutDocId",
                schema: "Meetings",
                table: "Workshop_Modification",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "EventVenueSpace",
                schema: "Meetings",
                table: "Workshop_Modification",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GeneralEventPlanDocId",
                schema: "Meetings",
                table: "Workshop_Modification",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LocationDescription",
                schema: "Meetings",
                table: "Workshop_Modification",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LocationLink",
                schema: "Meetings",
                table: "Workshop_Modification",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MunicipalLicenseDocId",
                schema: "Meetings",
                table: "Workshop_Modification",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Neighborhood",
                schema: "Meetings",
                table: "Workshop_Modification",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NumberOfDisplayAreas",
                schema: "Meetings",
                table: "Workshop_Modification",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProductOwnershipDocId",
                schema: "Meetings",
                table: "Workshop_Modification",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RegionName",
                schema: "Meetings",
                table: "Workshop_Modification",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Street",
                schema: "Meetings",
                table: "Workshop_Modification",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "WorkplanDocId",
                schema: "Meetings",
                table: "Workshop_Modification",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Workshop_Modification_EnumValue_FKLocationCategoryId",
                schema: "Meetings",
                table: "Workshop_Modification",
                column: "FKLocationCategoryId",
                principalSchema: "Setting",
                principalTable: "EnumValue",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Workshop_Modification_EnumValue_FKLocationCategoryId",
                schema: "Meetings",
                table: "Workshop_Modification");

            migrationBuilder.DropColumn(
                name: "AmountOfRentedSpace",
                schema: "Meetings",
                table: "Workshop_Modification");

            migrationBuilder.DropColumn(
                name: "BokkEventLocationDocId",
                schema: "Meetings",
                table: "Workshop_Modification");

            migrationBuilder.DropColumn(
                name: "CityName",
                schema: "Meetings",
                table: "Workshop_Modification");

            migrationBuilder.DropColumn(
                name: "EventLayoutDocId",
                schema: "Meetings",
                table: "Workshop_Modification");

            migrationBuilder.DropColumn(
                name: "EventVenueSpace",
                schema: "Meetings",
                table: "Workshop_Modification");

            migrationBuilder.DropColumn(
                name: "GeneralEventPlanDocId",
                schema: "Meetings",
                table: "Workshop_Modification");

            migrationBuilder.DropColumn(
                name: "LocationDescription",
                schema: "Meetings",
                table: "Workshop_Modification");

            migrationBuilder.DropColumn(
                name: "LocationLink",
                schema: "Meetings",
                table: "Workshop_Modification");

            migrationBuilder.DropColumn(
                name: "MunicipalLicenseDocId",
                schema: "Meetings",
                table: "Workshop_Modification");

            migrationBuilder.DropColumn(
                name: "Neighborhood",
                schema: "Meetings",
                table: "Workshop_Modification");

            migrationBuilder.DropColumn(
                name: "NumberOfDisplayAreas",
                schema: "Meetings",
                table: "Workshop_Modification");

            migrationBuilder.DropColumn(
                name: "ProductOwnershipDocId",
                schema: "Meetings",
                table: "Workshop_Modification");

            migrationBuilder.DropColumn(
                name: "RegionName",
                schema: "Meetings",
                table: "Workshop_Modification");

            migrationBuilder.DropColumn(
                name: "Street",
                schema: "Meetings",
                table: "Workshop_Modification");

            migrationBuilder.DropColumn(
                name: "WorkplanDocId",
                schema: "Meetings",
                table: "Workshop_Modification");

            migrationBuilder.InsertData(
                schema: "Setting",
                table: "SystemSetting",
                columns: new[] { "Id", "CreationDate", "CreationUserId", "LastUpdateDate", "LastUpdateUserId", "NameAr", "NameEn", "TypeId", "Value" },
                values: new object[] { 1, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, "الفترة الزمنية المسموح بها قبل تعديل فعالية ورشه العمل", "The time period allowed before modifying the effectiveness of the workshop", 1, 7 });

            migrationBuilder.AddForeignKey(
                name: "FK_Workshop_Modification_Lookup_FKLocationCategoryId",
                schema: "Meetings",
                table: "Workshop_Modification",
                column: "FKLocationCategoryId",
                principalSchema: "Lookup",
                principalTable: "Lookup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
