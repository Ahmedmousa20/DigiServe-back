using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class addFkDepartmentIdAndFkJobIdinUserProfileRelatedWithLookup : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "JobTitle",
                table: "AspNetUserProfiles");

            migrationBuilder.DropColumn(
                name: "JobTitleAr",
                table: "AspNetUserProfiles");

            migrationBuilder.DropColumn(
                name: "ManagementName",
                table: "AspNetUserProfiles");

            migrationBuilder.AddColumn<int>(
                name: "FkDepartmentId",
                table: "AspNetUserProfiles",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "FkJobId",
                table: "AspNetUserProfiles",
                type: "int",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUserProfiles",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "FkDepartmentId", "FkJobId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "AspNetUserProfiles",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "FkDepartmentId", "FkJobId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "AspNetUserProfiles",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "FkDepartmentId", "FkJobId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "AspNetUserProfiles",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "FkDepartmentId", "FkJobId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "AspNetUserProfiles",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "FkDepartmentId", "FkJobId" },
                values: new object[] { null, null });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserProfiles_FkDepartmentId",
                table: "AspNetUserProfiles",
                column: "FkDepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserProfiles_FkJobId",
                table: "AspNetUserProfiles",
                column: "FkJobId");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserProfiles_Lookup_FkDepartmentId",
                table: "AspNetUserProfiles",
                column: "FkDepartmentId",
                principalSchema: "Lookup",
                principalTable: "Lookup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserProfiles_Lookup_FkJobId",
                table: "AspNetUserProfiles",
                column: "FkJobId",
                principalSchema: "Lookup",
                principalTable: "Lookup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserProfiles_Lookup_FkDepartmentId",
                table: "AspNetUserProfiles");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserProfiles_Lookup_FkJobId",
                table: "AspNetUserProfiles");

            migrationBuilder.DropIndex(
                name: "IX_AspNetUserProfiles_FkDepartmentId",
                table: "AspNetUserProfiles");

            migrationBuilder.DropIndex(
                name: "IX_AspNetUserProfiles_FkJobId",
                table: "AspNetUserProfiles");

            migrationBuilder.DropColumn(
                name: "FkDepartmentId",
                table: "AspNetUserProfiles");

            migrationBuilder.DropColumn(
                name: "FkJobId",
                table: "AspNetUserProfiles");

            migrationBuilder.AddColumn<string>(
                name: "JobTitle",
                table: "AspNetUserProfiles",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "JobTitleAr",
                table: "AspNetUserProfiles",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ManagementName",
                table: "AspNetUserProfiles",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUserProfiles",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "JobTitle", "JobTitleAr", "ManagementName" },
                values: new object[] { "مدير النظام", null, "الإدارة" });

            migrationBuilder.UpdateData(
                table: "AspNetUserProfiles",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "JobTitle", "JobTitleAr", "ManagementName" },
                values: new object[] { "مدير فرعي النظام", null, "الإدارة" });

            migrationBuilder.UpdateData(
                table: "AspNetUserProfiles",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "JobTitle", "JobTitleAr", "ManagementName" },
                values: new object[] { "مقدم الطلب", null, "Portal" });

            migrationBuilder.UpdateData(
                table: "AspNetUserProfiles",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "JobTitle", "JobTitleAr", "ManagementName" },
                values: new object[] { "موظف التراخيص", null, "License" });

            migrationBuilder.UpdateData(
                table: "AspNetUserProfiles",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "JobTitle", "JobTitleAr", "ManagementName" },
                values: new object[] { "مدير ادارة التراخيص", null, "License" });
        }
    }
}
