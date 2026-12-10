using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class AddingNationalityTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "NationalityId",
                table: "AspNetUserProfiles",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RegionId",
                table: "AspNetUserProfiles",
                type: "int",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUserProfiles",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NationalityId", "RegionId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "AspNetUserProfiles",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NationalityId", "RegionId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "AspNetUserProfiles",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NationalityId", "RegionId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "AspNetUserProfiles",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NationalityId", "RegionId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "AspNetUserProfiles",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NationalityId", "RegionId" },
                values: new object[] { null, null });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserProfiles_NationalityId",
                table: "AspNetUserProfiles",
                column: "NationalityId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserProfiles_RegionId",
                table: "AspNetUserProfiles",
                column: "RegionId");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserProfiles_Nationality_NationalityId",
                table: "AspNetUserProfiles",
                column: "NationalityId",
                principalSchema: "Lookup",
                principalTable: "Nationality",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserProfiles_Region_RegionId",
                table: "AspNetUserProfiles",
                column: "RegionId",
                principalSchema: "Lookup",
                principalTable: "Region",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserProfiles_Nationality_NationalityId",
                table: "AspNetUserProfiles");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserProfiles_Region_RegionId",
                table: "AspNetUserProfiles");

            migrationBuilder.DropIndex(
                name: "IX_AspNetUserProfiles_NationalityId",
                table: "AspNetUserProfiles");

            migrationBuilder.DropIndex(
                name: "IX_AspNetUserProfiles_RegionId",
                table: "AspNetUserProfiles");

            migrationBuilder.DropColumn(
                name: "NationalityId",
                table: "AspNetUserProfiles");

            migrationBuilder.DropColumn(
                name: "RegionId",
                table: "AspNetUserProfiles");
        }
    }
}
