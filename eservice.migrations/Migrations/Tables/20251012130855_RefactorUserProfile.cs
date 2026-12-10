using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class RefactorUserProfile : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CanPrint",
                table: "AspNetUserProfiles");

            migrationBuilder.DropColumn(
                name: "FirstName",
                table: "AspNetUserProfiles");

            migrationBuilder.DropColumn(
                name: "FirstNameAr",
                table: "AspNetUserProfiles");

            migrationBuilder.DropColumn(
                name: "IsEventLeader",
                table: "AspNetUserProfiles");

            migrationBuilder.DropColumn(
                name: "IsSecret",
                table: "AspNetUserProfiles");

            migrationBuilder.DropColumn(
                name: "IsVacation",
                table: "AspNetUserProfiles");

            migrationBuilder.DropColumn(
                name: "LastName",
                table: "AspNetUserProfiles");

            migrationBuilder.DropColumn(
                name: "LastNameAr",
                table: "AspNetUserProfiles");

            migrationBuilder.DropColumn(
                name: "MiddleName",
                table: "AspNetUserProfiles");

            migrationBuilder.DropColumn(
                name: "MiddleNameAr",
                table: "AspNetUserProfiles");

            migrationBuilder.RenameColumn(
                name: "FullName",
                table: "AspNetUserProfiles",
                newName: "FullNameEn");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "FullNameEn",
                table: "AspNetUserProfiles",
                newName: "FullName");

            migrationBuilder.AddColumn<bool>(
                name: "CanPrint",
                table: "AspNetUserProfiles",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "FirstName",
                table: "AspNetUserProfiles",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FirstNameAr",
                table: "AspNetUserProfiles",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "IsEventLeader",
                table: "AspNetUserProfiles",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsSecret",
                table: "AspNetUserProfiles",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsVacation",
                table: "AspNetUserProfiles",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "LastName",
                table: "AspNetUserProfiles",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LastNameAr",
                table: "AspNetUserProfiles",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "MiddleName",
                table: "AspNetUserProfiles",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MiddleNameAr",
                table: "AspNetUserProfiles",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUserProfiles",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CanPrint", "FirstName", "FirstNameAr", "IsEventLeader", "IsSecret", "IsVacation", "LastName", "LastNameAr", "MiddleName", "MiddleNameAr" },
                values: new object[] { false, "System", "مدير", null, true, false, "Admin", "النظام", " ", "" });

            migrationBuilder.UpdateData(
                table: "AspNetUserProfiles",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CanPrint", "FirstName", "FirstNameAr", "IsEventLeader", "IsSecret", "IsVacation", "LastName", "LastNameAr", "MiddleName", "MiddleNameAr" },
                values: new object[] { false, "Sub", "مدير", null, true, false, "Admin", "النظام", "System", "فرعي" });

            migrationBuilder.UpdateData(
                table: "AspNetUserProfiles",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CanPrint", "FirstName", "FirstNameAr", "IsEventLeader", "IsSecret", "IsVacation", "LastName", "LastNameAr", "MiddleName", "MiddleNameAr" },
                values: new object[] { false, "Applicant", "مقدم", null, true, false, "", "", " ", "" });

            migrationBuilder.UpdateData(
                table: "AspNetUserProfiles",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CanPrint", "FirstName", "FirstNameAr", "IsEventLeader", "IsSecret", "IsVacation", "LastName", "LastNameAr", "MiddleName", "MiddleNameAr" },
                values: new object[] { false, "employee License", "موظف تراخيص", null, true, false, "", "", " ", "" });

            migrationBuilder.UpdateData(
                table: "AspNetUserProfiles",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CanPrint", "FirstName", "FirstNameAr", "IsEventLeader", "IsSecret", "IsVacation", "LastName", "LastNameAr", "MiddleName", "MiddleNameAr" },
                values: new object[] { false, "Manager License", "مدير ادارة تراخيص", null, true, false, "", "", " ", "" });
        }
    }
}
