using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class seed_enum_values_prefered_language_for_profile : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserProfiles_Lookup_FkCityId",
                table: "AspNetUserProfiles");

            migrationBuilder.DropForeignKey(
                name: "FK_EnumValue_AspNetUserProfiles_CreationUserId",
                schema: "Setting",
                table: "EnumValue");

            migrationBuilder.DropForeignKey(
                name: "FK_EnumValue_AspNetUserProfiles_LastUpdateUserId",
                schema: "Setting",
                table: "EnumValue");

            migrationBuilder.AlterColumn<int>(
                name: "EducationLevelId",
                table: "AspNetUserProfiles",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "Address",
                table: "AspNetUserProfiles",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "FkPreferredCommunicationLanguageId",
                table: "AspNetUserProfiles",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "AspNetUserProfiles",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "EducationLevelId", "FkPreferredCommunicationLanguageId" },
                values: new object[] { null, 0 });

            migrationBuilder.UpdateData(
                table: "AspNetUserProfiles",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "EducationLevelId", "FkPreferredCommunicationLanguageId" },
                values: new object[] { null, 0 });

            migrationBuilder.UpdateData(
                table: "AspNetUserProfiles",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "EducationLevelId", "FkPreferredCommunicationLanguageId" },
                values: new object[] { null, 0 });

            migrationBuilder.UpdateData(
                table: "AspNetUserProfiles",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "EducationLevelId", "FkPreferredCommunicationLanguageId" },
                values: new object[] { null, 0 });

            migrationBuilder.UpdateData(
                table: "AspNetUserProfiles",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "EducationLevelId", "FkPreferredCommunicationLanguageId" },
                values: new object[] { null, 0 });

            migrationBuilder.InsertData(
                schema: "Setting",
                table: "EnumValue",
                columns: new[] { "Id", "CreationDate", "CreationUserId", "Email", "FkEnumMainId", "IsActive", "LastUpdateDate", "LastUpdateUserId", "Name", "NameAr" },
                values: new object[,]
                {
                    { 90, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 12, true, null, null, "Applicant attached request's civil defence", "قام مقدم الطلب بإرفاق مرفق اشتراطات الدفاع المدني" },
                    { 91, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 13, true, null, null, "Request's civil defence attached and waiting for employee review", "تم ارفاق مرفق اشتراطات الدفاع المدني وبانتظار قرار المسؤول" },
                    { 92, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 12, true, null, null, "The request have been returned for recorrect civil defence attachment", "تم ارجاع الطلب لتصحيح مرفق اشتراطات الدفاع المدني" },
                    { 93, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 13, true, null, null, "The request have been returned for recorrect civil defence attachment", "تم ارجاع الطلب لتصحيح مرفق اشتراطات الدفاع المدني" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserProfiles_FkPreferredCommunicationLanguageId",
                table: "AspNetUserProfiles",
                column: "FkPreferredCommunicationLanguageId");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserProfiles_EnumValue_FkPreferredCommunicationLanguageId",
                table: "AspNetUserProfiles",
                column: "FkPreferredCommunicationLanguageId",
                principalSchema: "Setting",
                principalTable: "EnumValue",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserProfiles_SubLookup_FkCityId",
                table: "AspNetUserProfiles",
                column: "FkCityId",
                principalSchema: "Lookup",
                principalTable: "SubLookup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EnumValue_AspNetUserProfiles_CreationUserId",
                schema: "Setting",
                table: "EnumValue",
                column: "CreationUserId",
                principalTable: "AspNetUserProfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EnumValue_AspNetUserProfiles_LastUpdateUserId",
                schema: "Setting",
                table: "EnumValue",
                column: "LastUpdateUserId",
                principalTable: "AspNetUserProfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserProfiles_EnumValue_FkPreferredCommunicationLanguageId",
                table: "AspNetUserProfiles");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserProfiles_SubLookup_FkCityId",
                table: "AspNetUserProfiles");

            migrationBuilder.DropForeignKey(
                name: "FK_EnumValue_AspNetUserProfiles_CreationUserId",
                schema: "Setting",
                table: "EnumValue");

            migrationBuilder.DropForeignKey(
                name: "FK_EnumValue_AspNetUserProfiles_LastUpdateUserId",
                schema: "Setting",
                table: "EnumValue");

            migrationBuilder.DropIndex(
                name: "IX_AspNetUserProfiles_FkPreferredCommunicationLanguageId",
                table: "AspNetUserProfiles");

            migrationBuilder.DeleteData(
                schema: "Setting",
                table: "EnumValue",
                keyColumn: "Id",
                keyValue: 90);

            migrationBuilder.DeleteData(
                schema: "Setting",
                table: "EnumValue",
                keyColumn: "Id",
                keyValue: 91);

            migrationBuilder.DeleteData(
                schema: "Setting",
                table: "EnumValue",
                keyColumn: "Id",
                keyValue: 92);

            migrationBuilder.DeleteData(
                schema: "Setting",
                table: "EnumValue",
                keyColumn: "Id",
                keyValue: 93);

            migrationBuilder.DropColumn(
                name: "FkPreferredCommunicationLanguageId",
                table: "AspNetUserProfiles");

            migrationBuilder.AlterColumn<int>(
                name: "EducationLevelId",
                table: "AspNetUserProfiles",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Address",
                table: "AspNetUserProfiles",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(1000)",
                oldMaxLength: 1000,
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUserProfiles",
                keyColumn: "Id",
                keyValue: 1,
                column: "EducationLevelId",
                value: 0);

            migrationBuilder.UpdateData(
                table: "AspNetUserProfiles",
                keyColumn: "Id",
                keyValue: 2,
                column: "EducationLevelId",
                value: 0);

            migrationBuilder.UpdateData(
                table: "AspNetUserProfiles",
                keyColumn: "Id",
                keyValue: 3,
                column: "EducationLevelId",
                value: 0);

            migrationBuilder.UpdateData(
                table: "AspNetUserProfiles",
                keyColumn: "Id",
                keyValue: 4,
                column: "EducationLevelId",
                value: 0);

            migrationBuilder.UpdateData(
                table: "AspNetUserProfiles",
                keyColumn: "Id",
                keyValue: 5,
                column: "EducationLevelId",
                value: 0);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserProfiles_Lookup_FkCityId",
                table: "AspNetUserProfiles",
                column: "FkCityId",
                principalSchema: "Lookup",
                principalTable: "Lookup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EnumValue_AspNetUserProfiles_CreationUserId",
                schema: "Setting",
                table: "EnumValue",
                column: "CreationUserId",
                principalTable: "AspNetUserProfiles",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_EnumValue_AspNetUserProfiles_LastUpdateUserId",
                schema: "Setting",
                table: "EnumValue",
                column: "LastUpdateUserId",
                principalTable: "AspNetUserProfiles",
                principalColumn: "Id");
        }
    }
}
