using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace infra.Migrations.Seed
{
    /// <inheritdoc />
    public partial class ModifyLookupTypeSeeding : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Service_Service_ParentServiceId",
                schema: "Master",
                table: "Service");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ServiceEntityType",
                schema: "Master",
                table: "ServiceEntityType");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ServiceEntityType",
                schema: "Master",
                table: "ServiceEntityType",
                column: "Id");

            migrationBuilder.UpdateData(
                schema: "Lookup",
                table: "LookupType",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "TypeAr", "TypeEn" },
                values: new object[] { "نوع التواصل", "Contact Type" });

            migrationBuilder.InsertData(
                schema: "Lookup",
                table: "LookupType",
                columns: new[] { "Id", "CreationDate", "CreationUserId", "IsActive", "LastUpdateDate", "LastUpdateUserId", "TypeAr", "TypeEn" },
                values: new object[,]
                {
                    { 6, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, true, null, null, "المستوى التعليمي", "Educational Level" },
                    { 7, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, true, null, null, "الجنسية", "Nationality" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_ServiceEntityType_FkServiceId",
                schema: "Master",
                table: "ServiceEntityType",
                column: "FkServiceId");

            migrationBuilder.AddForeignKey(
                name: "FK_Service_Service_ParentServiceId",
                schema: "Master",
                table: "Service",
                column: "ParentServiceId",
                principalSchema: "Master",
                principalTable: "Service",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Service_Service_ParentServiceId",
                schema: "Master",
                table: "Service");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ServiceEntityType",
                schema: "Master",
                table: "ServiceEntityType");

            migrationBuilder.DropIndex(
                name: "IX_ServiceEntityType_FkServiceId",
                schema: "Master",
                table: "ServiceEntityType");

            migrationBuilder.DeleteData(
                schema: "Lookup",
                table: "LookupType",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                schema: "Lookup",
                table: "LookupType",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.AddPrimaryKey(
                name: "PK_ServiceEntityType",
                schema: "Master",
                table: "ServiceEntityType",
                columns: new[] { "FkServiceId", "FkEntityTypeId" });

            migrationBuilder.UpdateData(
                schema: "Lookup",
                table: "LookupType",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "TypeAr", "TypeEn" },
                values: new object[] { "Contact Type", "نوع التواصل" });

            migrationBuilder.AddForeignKey(
                name: "FK_Service_Service_ParentServiceId",
                schema: "Master",
                table: "Service",
                column: "ParentServiceId",
                principalSchema: "Master",
                principalTable: "Service",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
