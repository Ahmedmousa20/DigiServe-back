using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class seedUpdateAccountsDataRole : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "IsActive", "LastUpdateDate", "LastUpdateUserId", "Name", "NormalizedName", "RoleKey", "RoleName", "RoleNameAr" },
                values: new object[] { "14D44E90-3641-462D-AF1F-45FAF49E8B6C", null, true, null, null, "UPDATEACCOUNTSDATAUSER", "UPDATEACCOUNTSDATAUSER", 13, "UPDATE ACCOUNTS DATA USER", "مستخدم تحديث بيانات الحسابات" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "14D44E90-3641-462D-AF1F-45FAF49E8B6C");
        }
    }
}
