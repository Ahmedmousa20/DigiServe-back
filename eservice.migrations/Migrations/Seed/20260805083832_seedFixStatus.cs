using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Seed
{
    /// <inheritdoc />
    public partial class seedFixStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "Lookup",
                table: "Status",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "Name", "NameAr" },
                values: new object[] { "Rejected", "مرفوض" });

            migrationBuilder.UpdateData(
                schema: "Lookup",
                table: "Status",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "Name", "NameAr" },
                values: new object[] { "Paid", "تم الدفع" });

            migrationBuilder.UpdateData(
                schema: "Lookup",
                table: "Status",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "Name", "NameAr" },
                values: new object[] { "Returned for modification to the licensing employee ", "إعادة الطلب لمسؤول التراخيص" });

            migrationBuilder.UpdateData(
                schema: "Lookup",
                table: "Status",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "Name", "NameAr" },
                values: new object[] { "Waiting for the licensing official to review the civil defense requirements.", "بأنتظار مسؤول التراخيص لمراجعة اشتراطات الدفاع المدني" });

            migrationBuilder.UpdateData(
                schema: "Lookup",
                table: "Status",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "Name", "NameAr" },
                values: new object[] { "Returned to the organizer to correct the civil defense requirements", "معاد للمنظم لتصحيح اشتراطات الدفاع المدني" });

            migrationBuilder.UpdateData(
                schema: "Lookup",
                table: "Status",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "Name", "NameAr" },
                values: new object[] { "Returned after applicant correct the civil defense requirements", "معاد بعد تصحيح المقدم لاشتراطات الدفاع المدني " });

            migrationBuilder.UpdateData(
                schema: "Lookup",
                table: "Status",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "Name", "NameAr" },
                values: new object[] { "Certified", "تم التصديق" });

            migrationBuilder.UpdateData(
                schema: "Lookup",
                table: "Status",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "Name", "NameAr" },
                values: new object[] { "Returned for modification to o the licensing manager", "إعادة الطلب لمدير التراخيص" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "Lookup",
                table: "Status",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "Name", "NameAr" },
                values: new object[] { "مرفوض", "Rejected" });

            migrationBuilder.UpdateData(
                schema: "Lookup",
                table: "Status",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "Name", "NameAr" },
                values: new object[] { "تم الدفع", "Paid" });

            migrationBuilder.UpdateData(
                schema: "Lookup",
                table: "Status",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "Name", "NameAr" },
                values: new object[] { "إعادة الطلب لمسؤول التراخيص", "Returned for modification to the licensing employee" });

            migrationBuilder.UpdateData(
                schema: "Lookup",
                table: "Status",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "Name", "NameAr" },
                values: new object[] { "بأنتظار مسؤول التراخيص لمراجعة اشتراطات الدفاع المدني", "Waiting for the licensing official to review the civil defense requirements." });

            migrationBuilder.UpdateData(
                schema: "Lookup",
                table: "Status",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "Name", "NameAr" },
                values: new object[] { "معاد للمنظم لتصحيح اشتراطات الدفاع المدني", "Returned to the organizer to correct the civil defense requirements" });

            migrationBuilder.UpdateData(
                schema: "Lookup",
                table: "Status",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "Name", "NameAr" },
                values: new object[] { "معاد بعد تصحيح المقدم لاشتراطات الدفاع المدني ", "Returned after applicant correct the civil defense requirements" });

            migrationBuilder.UpdateData(
                schema: "Lookup",
                table: "Status",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "Name", "NameAr" },
                values: new object[] { "تم التصديق", "Certified" });

            migrationBuilder.UpdateData(
                schema: "Lookup",
                table: "Status",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "Name", "NameAr" },
                values: new object[] { "إعادة الطلب لمدير التراخيص", "Returned for modification to o the licensing manager" });
        }
    }
}
