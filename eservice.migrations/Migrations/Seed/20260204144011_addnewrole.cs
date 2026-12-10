using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Seed
{
    /// <inheritdoc />
    public partial class addnewrole : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "IsActive", "LastUpdateDate", "LastUpdateUserId", "Name", "NormalizedName", "RoleKey", "RoleName", "RoleNameAr" },
                values: new object[] { "9C966AF2-3A5C-409C-A367-8913601A45EC", null, true, null, null, "READONLYUSER", "READONLYUSER", 11, "READ ONLY USER", "مستخدم قراءه فقط" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "9C966AF2-3A5C-409C-A367-8913601A45EC");
        }
    }
}
