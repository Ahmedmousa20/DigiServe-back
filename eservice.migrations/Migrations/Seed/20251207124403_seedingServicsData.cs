using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace infra.Migrations.Seed
{
    /// <inheritdoc />
    public partial class seedingServicsData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "Master",
                table: "Service",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                schema: "Master",
                table: "Service",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                schema: "Master",
                table: "Service",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                schema: "Master",
                table: "Service",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.UpdateData(
                schema: "Master",
                table: "Service",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreationDate", "Description", "DescriptionAr", "LastUpdateDate", "Name", "NameAr" },
                values: new object[] { new DateTime(2025, 10, 12, 17, 8, 0, 0, DateTimeKind.Unspecified), "Auction event service for commercial bidding.", "خدمة تنظيم المزادات التجارية.", new DateTime(2025, 10, 12, 17, 8, 0, 0, DateTimeKind.Unspecified), "Auction", "مزاد" });

            migrationBuilder.UpdateData(
                schema: "Master",
                table: "Service",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreationDate", "Description", "DescriptionAr", "Icon", "LastUpdateDate", "Name", "NameAr" },
                values: new object[] { new DateTime(2025, 10, 12, 17, 12, 0, 0, DateTimeKind.Unspecified), "Employment fair service for job seekers.", "خدمة فعاليات التوظيف والتطوير المهني.", "ODc0M2FjZDYtMmE4Ny00OWIwLTg3ZjctMjE3YjA3MGViZmQ1LnBuZw==", new DateTime(2025, 10, 12, 17, 12, 0, 0, DateTimeKind.Unspecified), "Employment", "توظيف" });

            migrationBuilder.UpdateData(
                schema: "Master",
                table: "Service",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreationDate", "Description", "DescriptionAr", "LastUpdateDate", "Name", "NameAr" },
                values: new object[] { new DateTime(2025, 10, 12, 17, 13, 0, 0, DateTimeKind.Unspecified), "Charitable event service for non-profit causes.", "خدمة الفعاليات الخيرية.", new DateTime(2025, 10, 12, 17, 13, 0, 0, DateTimeKind.Unspecified), "Charitable", "فعالية خيرية" });

            migrationBuilder.UpdateData(
                schema: "Master",
                table: "Service",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreationDate", "Description", "DescriptionAr", "LastUpdateDate", "Name", "NameAr", "ParentServiceId" },
                values: new object[] { new DateTime(2025, 10, 12, 17, 14, 0, 0, DateTimeKind.Unspecified), "Conference event service.", "خدمة المؤتمرات الرسمية.", new DateTime(2025, 10, 12, 17, 14, 0, 0, DateTimeKind.Unspecified), "Conference", "مؤتمر", null });

            migrationBuilder.UpdateData(
                schema: "Master",
                table: "Service",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreationDate", "Description", "DescriptionAr", "LastUpdateDate", "Name", "NameAr", "ParentServiceId" },
                values: new object[] { new DateTime(2025, 10, 12, 17, 15, 0, 0, DateTimeKind.Unspecified), "Gathering service.", "خدمة تنظيم الملتقيات.", new DateTime(2025, 10, 12, 17, 15, 0, 0, DateTimeKind.Unspecified), "Gathering", "ملتقى", null });

            migrationBuilder.UpdateData(
                schema: "Master",
                table: "Service",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreationDate", "Description", "DescriptionAr", "LastUpdateDate", "Name", "NameAr", "ParentServiceId" },
                values: new object[] { new DateTime(2025, 10, 12, 17, 16, 0, 0, DateTimeKind.Unspecified), "Forum event service.", "خدمة تنظيم المنتديات.", new DateTime(2025, 10, 12, 17, 16, 0, 0, DateTimeKind.Unspecified), "Forum", "منتدى", null });

            migrationBuilder.UpdateData(
                schema: "Master",
                table: "Service",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreationDate", "Description", "DescriptionAr", "Icon", "LastUpdateDate", "Name", "NameAr", "ParentServiceId" },
                values: new object[] { new DateTime(2025, 10, 12, 17, 17, 0, 0, DateTimeKind.Unspecified), "Seminar event service.", "خدمة تنظيم الندوات.", "ODc0M2FjZDYtMmE4Ny00OWIwLTg3ZjctMjE3YjA3MGViZmQ1LnBuZw==", new DateTime(2025, 10, 12, 17, 17, 0, 0, DateTimeKind.Unspecified), "Seminar", "ندوة", null });

            migrationBuilder.InsertData(
                schema: "Master",
                table: "Service",
                columns: new[] { "Id", "CreationDate", "CreationUserId", "Description", "DescriptionAr", "Icon", "IsActive", "LastUpdateDate", "LastUpdateUserId", "Name", "NameAr", "ParentServiceId" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 10, 12, 17, 1, 0, 0, DateTimeKind.Unspecified), 1, "Meeting service for organizing discussion sessions.", "خدمة الاجتماعات وتنظيم جلسات النقاش.", "ODc0M2FjZDYtMmE4Ny00OWIwLTg3ZjctMjE3YjA3MGViZmQ1LnBuZw==", true, new DateTime(2025, 10, 12, 17, 1, 0, 0, DateTimeKind.Unspecified), 1, "Meeting", "اجتماع", null },
                    { 2, new DateTime(2025, 10, 12, 17, 2, 0, 0, DateTimeKind.Unspecified), 1, "Workshop service for training and educational activities.", "خدمة ورش العمل التدريبية والتعليمية.", "ODc0M2FjZDYtMmE4Ny00OWIwLTg3ZjctMjE3YjA3MGViZmQ1LnBuZw==", true, new DateTime(2025, 10, 12, 17, 2, 0, 0, DateTimeKind.Unspecified), 1, "Workshop", "ورشة عمل", null },
                    { 3, new DateTime(2025, 10, 12, 17, 3, 0, 0, DateTimeKind.Unspecified), 1, "Service for organizing training courses.", "خدمة تنظيم الدورات التدريبية.", "ODc0M2FjZDYtMmE4Ny00OWIwLTg3ZjctMjE3YjA3MGViZmQ1LnBuZw==", true, new DateTime(2025, 10, 12, 17, 3, 0, 0, DateTimeKind.Unspecified), 1, "Training Course", "دورة تدريبية", null },
                    { 4, new DateTime(2025, 10, 12, 17, 4, 0, 0, DateTimeKind.Unspecified), 1, "Lecture event service for scientific and cultural topics.", "خدمة تنظيم المحاضرات العلمية والثقافية.", "ODc0M2FjZDYtMmE4Ny00OWIwLTg3ZjctMjE3YjA3MGViZmQ1LnBuZw==", true, new DateTime(2025, 10, 12, 17, 4, 0, 0, DateTimeKind.Unspecified), 1, "Lecture", "محاضرة", null },
                    { 5, new DateTime(2025, 10, 12, 17, 5, 0, 0, DateTimeKind.Unspecified), 1, "Exhibition service for commercial and artistic events.", "خدمة تنظيم المعارض التجارية والفنية.", "ODc0M2FjZDYtMmE4Ny00OWIwLTg3ZjctMjE3YjA3MGViZmQ1LnBuZw==", true, new DateTime(2025, 10, 12, 17, 5, 0, 0, DateTimeKind.Unspecified), 1, "Exhibition", "معرض", null },
                    { 6, new DateTime(2025, 10, 12, 17, 6, 0, 0, DateTimeKind.Unspecified), 1, "Informative event service for media-related activities.", "خدمة الفعاليات الإعلامية والتوعوية.", "ODc0M2FjZDYtMmE4Ny00OWIwLTg3ZjctMjE3YjA3MGViZmQ1LnBuZw==", true, new DateTime(2025, 10, 12, 17, 6, 0, 0, DateTimeKind.Unspecified), 1, "Informative", "فعالية إعلامية", null },
                    { 7, new DateTime(2025, 10, 12, 17, 7, 0, 0, DateTimeKind.Unspecified), 1, "Awareness event service for public safety and health education.", "خدمة الفعاليات التوعوية والصحية.", "ODc0M2FjZDYtMmE4Ny00OWIwLTg3ZjctMjE3YjA3MGViZmQ1LnBuZw==", true, new DateTime(2025, 10, 12, 17, 7, 0, 0, DateTimeKind.Unspecified), 1, "Awareness", "فعالية توعوية", null },
                    { 9, new DateTime(2025, 10, 12, 17, 9, 0, 0, DateTimeKind.Unspecified), 1, "Visual arts service for artistic showcases.", "خدمة الفعاليات الفنية والبصرية.", "ODc0M2FjZDYtMmE4Ny00OWIwLTg3ZjctMjE3YjA3MGViZmQ1LnBuZw==", true, new DateTime(2025, 10, 12, 17, 9, 0, 0, DateTimeKind.Unspecified), 1, "Visual Arts", "فنون بصرية", null },
                    { 10, new DateTime(2025, 10, 12, 17, 10, 0, 0, DateTimeKind.Unspecified), 1, "Commercial event service for marketing activities.", "خدمة الفعاليات التجارية والتسويقية.", "ODc0M2FjZDYtMmE4Ny00OWIwLTg3ZjctMjE3YjA3MGViZmQ1LnBuZw==", true, new DateTime(2025, 10, 12, 17, 10, 0, 0, DateTimeKind.Unspecified), 1, "Commercial", "فعالية تجارية", null },
                    { 11, new DateTime(2025, 10, 12, 17, 11, 0, 0, DateTimeKind.Unspecified), 1, "Consumer goods exhibition service.", "خدمة معارض السلع الاستهلاكية.", "ODc0M2FjZDYtMmE4Ny00OWIwLTg3ZjctMjE3YjA3MGViZmQ1LnBuZw==", true, new DateTime(2025, 10, 12, 17, 11, 0, 0, DateTimeKind.Unspecified), 1, "Consumer Goods", "سلع استهلاكية", null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "Master",
                table: "Service",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                schema: "Master",
                table: "Service",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                schema: "Master",
                table: "Service",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                schema: "Master",
                table: "Service",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                schema: "Master",
                table: "Service",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                schema: "Master",
                table: "Service",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                schema: "Master",
                table: "Service",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                schema: "Master",
                table: "Service",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                schema: "Master",
                table: "Service",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                schema: "Master",
                table: "Service",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.UpdateData(
                schema: "Master",
                table: "Service",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreationDate", "Description", "DescriptionAr", "LastUpdateDate", "Name", "NameAr" },
                values: new object[] { new DateTime(2025, 10, 12, 17, 13, 20, 0, DateTimeKind.Unspecified), "The main service that contains subservices", "الخدمة الرئيسية التي تحتوي على الخدمات الفرعية", new DateTime(2025, 10, 12, 17, 13, 20, 0, DateTimeKind.Unspecified), "1111", "ترخيص الاجتماعات" });

            migrationBuilder.UpdateData(
                schema: "Master",
                table: "Service",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreationDate", "Description", "DescriptionAr", "Icon", "LastUpdateDate", "Name", "NameAr" },
                values: new object[] { new DateTime(2025, 10, 12, 17, 16, 49, 0, DateTimeKind.Unspecified), "User registration service", "خدمة تسجيل المستخدمين في النظام", "NjQxZTQwY2QtNmJkNy00NTVlLTg5Y2MtMWQyYmYyZmI1MGJhLnBuZw==", new DateTime(2025, 10, 12, 17, 16, 49, 0, DateTimeKind.Unspecified), "12222", "ترخيص المعارض" });

            migrationBuilder.UpdateData(
                schema: "Master",
                table: "Service",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreationDate", "Description", "DescriptionAr", "LastUpdateDate", "Name", "NameAr" },
                values: new object[] { new DateTime(2025, 10, 12, 17, 17, 10, 0, DateTimeKind.Unspecified), "The main service that contains subservices", "الخدمة الرئيسية التي تحتوي على الخدمات الفرعية", new DateTime(2025, 10, 12, 17, 17, 10, 0, DateTimeKind.Unspecified), "33333Service", "ترخيص المؤتمرات" });

            migrationBuilder.UpdateData(
                schema: "Master",
                table: "Service",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreationDate", "Description", "DescriptionAr", "LastUpdateDate", "Name", "NameAr", "ParentServiceId" },
                values: new object[] { new DateTime(2025, 10, 12, 17, 17, 12, 0, DateTimeKind.Unspecified), "The main service that contains subservices", "الخدمة الرئيسية التي تحتوي على الخدمات الفرعية", new DateTime(2025, 10, 12, 17, 17, 12, 0, DateTimeKind.Unspecified), "1111111", "دورة تدريبية", 8 });

            migrationBuilder.UpdateData(
                schema: "Master",
                table: "Service",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreationDate", "Description", "DescriptionAr", "LastUpdateDate", "Name", "NameAr", "ParentServiceId" },
                values: new object[] { new DateTime(2025, 10, 12, 17, 17, 12, 0, DateTimeKind.Unspecified), "The main service that contains subservices", "الخدمة الرئيسية التي تحتوي على الخدمات الفرعية", new DateTime(2025, 10, 12, 17, 17, 12, 0, DateTimeKind.Unspecified), "22222222", "دورة تدريبية", 8 });

            migrationBuilder.UpdateData(
                schema: "Master",
                table: "Service",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreationDate", "Description", "DescriptionAr", "LastUpdateDate", "Name", "NameAr", "ParentServiceId" },
                values: new object[] { new DateTime(2025, 10, 12, 17, 17, 13, 0, DateTimeKind.Unspecified), "The main service that contains subservices", "الخدمة الرئيسية التي تحتوي على الخدمات الفرعية", new DateTime(2025, 10, 12, 17, 17, 13, 0, DateTimeKind.Unspecified), "333333333", "دورة تدريبية", 8 });

            migrationBuilder.UpdateData(
                schema: "Master",
                table: "Service",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreationDate", "Description", "DescriptionAr", "Icon", "LastUpdateDate", "Name", "NameAr", "ParentServiceId" },
                values: new object[] { new DateTime(2025, 10, 12, 17, 17, 13, 0, DateTimeKind.Unspecified), "The main service that contains subservices", "الخدمة الرئيسية التي تحتوي على الخدمات الفرعية", "NjQxZTQwY2QtNmJkNy00NTVlLTg5Y2MtMWQyYmYyZmI1MGJhLnBuZw==", new DateTime(2025, 10, 12, 17, 17, 13, 0, DateTimeKind.Unspecified), "111111111", "اجتماع", 12 });

            migrationBuilder.InsertData(
                schema: "Master",
                table: "Service",
                columns: new[] { "Id", "CreationDate", "CreationUserId", "Description", "DescriptionAr", "Icon", "IsActive", "LastUpdateDate", "LastUpdateUserId", "Name", "NameAr", "ParentServiceId" },
                values: new object[,]
                {
                    { 19, new DateTime(2025, 10, 12, 17, 17, 38, 0, DateTimeKind.Unspecified), 1, "User registration service", "خدمة تسجيل المستخدمين في النظام", "NjQxZTQwY2QtNmJkNy00NTVlLTg5Y2MtMWQyYmYyZmI1MGJhLnBuZw==", true, new DateTime(2025, 10, 12, 17, 17, 38, 0, DateTimeKind.Unspecified), 1, "222222222", "اجتماع", 12 },
                    { 20, new DateTime(2025, 10, 12, 17, 17, 43, 0, DateTimeKind.Unspecified), 1, "User registration service", "خدمة تسجيل المستخدمين في النظام", "NjQxZTQwY2QtNmJkNy00NTVlLTg5Y2MtMWQyYmYyZmI1MGJhLnBuZw==", true, new DateTime(2025, 10, 12, 17, 17, 43, 0, DateTimeKind.Unspecified), 1, "3333333333", "اجتماع", 12 },
                    { 21, new DateTime(2025, 10, 12, 17, 17, 48, 0, DateTimeKind.Unspecified), 1, "User registration service", "خدمة تسجيل المستخدمين في النظام", "ODc0M2FjZDYtMmE4Ny00OWIwLTg3ZjctMjE3YjA3MGViZmQ1LnBuZw==", true, new DateTime(2025, 10, 12, 17, 17, 48, 0, DateTimeKind.Unspecified), 1, "1111111111", "ورشة عمل", 13 },
                    { 22, new DateTime(2025, 10, 12, 17, 18, 51, 0, DateTimeKind.Unspecified), 1, "User registration service", "خدمة تسجيل المستخدمين في النظام", "ODc0M2FjZDYtMmE4Ny00OWIwLTg3ZjctMjE3YjA3MGViZmQ1LnBuZw==", true, new DateTime(2025, 10, 12, 17, 18, 51, 0, DateTimeKind.Unspecified), 1, "22222222222", "ورشة عمل", 13 }
                });
        }
    }
}
