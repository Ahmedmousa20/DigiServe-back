using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class Add_AdSid_Upn_SamAccountName_To_ApplicationUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AdSid",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SamAccountName",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Upn",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "16AE87EA-3EA3-4DB4-AF00-52FFC0365181",
                columns: new[] { "AdSid", "SamAccountName", "Upn" },
                values: new object[] { null, null, null });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "28cc28dd-1211-41d6-b64b-38de77e1f200",
                columns: new[] { "AdSid", "SamAccountName", "Upn" },
                values: new object[] { null, null, null });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "2E1B17B7-955F-4232-8FBC-C3269A20BD60",
                columns: new[] { "AdSid", "SamAccountName", "Upn" },
                values: new object[] { null, null, null });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "31CA605F-770C-423E-9E26-1FAB0F41089B",
                columns: new[] { "AdSid", "SamAccountName", "Upn" },
                values: new object[] { null, null, null });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "94331C63-46F5-4C9E-8D12-243AB861B278",
                columns: new[] { "AdSid", "SamAccountName", "Upn" },
                values: new object[] { null, null, null });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "A48FA24C-82DE-48D6-8318-6FD891EE9320",
                columns: new[] { "AdSid", "SamAccountName", "Upn" },
                values: new object[] { null, null, null });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "A8AAE130-37B2-449B-B316-044ABBE172D9",
                columns: new[] { "AdSid", "SamAccountName", "Upn" },
                values: new object[] { null, null, null });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "ab871aba-8c80-4bc0-a909-7af4e3e9294a",
                columns: new[] { "AdSid", "SamAccountName", "Upn" },
                values: new object[] { null, null, null });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "ae3f41cc-a773-4665-bbfd-441c378c6ac8",
                columns: new[] { "AdSid", "SamAccountName", "Upn" },
                values: new object[] { null, null, null });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "c424a101-51fa-42df-a688-f3d985d4a667",
                columns: new[] { "AdSid", "SamAccountName", "Upn" },
                values: new object[] { null, null, null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AdSid",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "SamAccountName",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "Upn",
                table: "AspNetUsers");
        }
    }
}
