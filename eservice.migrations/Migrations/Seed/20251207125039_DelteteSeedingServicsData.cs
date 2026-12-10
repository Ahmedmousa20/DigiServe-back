using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace infra.Migrations.Seed
{
    /// <inheritdoc />
    public partial class DelteteSeedingServicsData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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
                keyValue: 8);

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

            migrationBuilder.DeleteData(
                schema: "Master",
                table: "Service",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                schema: "Master",
                table: "Service",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                schema: "Master",
                table: "Service",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                schema: "Master",
                table: "Service",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                schema: "Master",
                table: "Service",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                schema: "Master",
                table: "Service",
                keyColumn: "Id",
                keyValue: 17);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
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
                    { 8, new DateTime(2025, 10, 12, 17, 8, 0, 0, DateTimeKind.Unspecified), 1, "Auction event service for commercial bidding.", "خدمة تنظيم المزادات التجارية.", "ODc0M2FjZDYtMmE4Ny00OWIwLTg3ZjctMjE3YjA3MGViZmQ1LnBuZw==", true, new DateTime(2025, 10, 12, 17, 8, 0, 0, DateTimeKind.Unspecified), 1, "Auction", "مزاد", null },
                    { 9, new DateTime(2025, 10, 12, 17, 9, 0, 0, DateTimeKind.Unspecified), 1, "Visual arts service for artistic showcases.", "خدمة الفعاليات الفنية والبصرية.", "ODc0M2FjZDYtMmE4Ny00OWIwLTg3ZjctMjE3YjA3MGViZmQ1LnBuZw==", true, new DateTime(2025, 10, 12, 17, 9, 0, 0, DateTimeKind.Unspecified), 1, "Visual Arts", "فنون بصرية", null },
                    { 10, new DateTime(2025, 10, 12, 17, 10, 0, 0, DateTimeKind.Unspecified), 1, "Commercial event service for marketing activities.", "خدمة الفعاليات التجارية والتسويقية.", "ODc0M2FjZDYtMmE4Ny00OWIwLTg3ZjctMjE3YjA3MGViZmQ1LnBuZw==", true, new DateTime(2025, 10, 12, 17, 10, 0, 0, DateTimeKind.Unspecified), 1, "Commercial", "فعالية تجارية", null },
                    { 11, new DateTime(2025, 10, 12, 17, 11, 0, 0, DateTimeKind.Unspecified), 1, "Consumer goods exhibition service.", "خدمة معارض السلع الاستهلاكية.", "ODc0M2FjZDYtMmE4Ny00OWIwLTg3ZjctMjE3YjA3MGViZmQ1LnBuZw==", true, new DateTime(2025, 10, 12, 17, 11, 0, 0, DateTimeKind.Unspecified), 1, "Consumer Goods", "سلع استهلاكية", null },
                    { 12, new DateTime(2025, 10, 12, 17, 12, 0, 0, DateTimeKind.Unspecified), 1, "Employment fair service for job seekers.", "خدمة فعاليات التوظيف والتطوير المهني.", "ODc0M2FjZDYtMmE4Ny00OWIwLTg3ZjctMjE3YjA3MGViZmQ1LnBuZw==", true, new DateTime(2025, 10, 12, 17, 12, 0, 0, DateTimeKind.Unspecified), 1, "Employment", "توظيف", null },
                    { 13, new DateTime(2025, 10, 12, 17, 13, 0, 0, DateTimeKind.Unspecified), 1, "Charitable event service for non-profit causes.", "خدمة الفعاليات الخيرية.", "ODc0M2FjZDYtMmE4Ny00OWIwLTg3ZjctMjE3YjA3MGViZmQ1LnBuZw==", true, new DateTime(2025, 10, 12, 17, 13, 0, 0, DateTimeKind.Unspecified), 1, "Charitable", "فعالية خيرية", null },
                    { 14, new DateTime(2025, 10, 12, 17, 14, 0, 0, DateTimeKind.Unspecified), 1, "Conference event service.", "خدمة المؤتمرات الرسمية.", "ODc0M2FjZDYtMmE4Ny00OWIwLTg3ZjctMjE3YjA3MGViZmQ1LnBuZw==", true, new DateTime(2025, 10, 12, 17, 14, 0, 0, DateTimeKind.Unspecified), 1, "Conference", "مؤتمر", null },
                    { 15, new DateTime(2025, 10, 12, 17, 15, 0, 0, DateTimeKind.Unspecified), 1, "Gathering service.", "خدمة تنظيم الملتقيات.", "ODc0M2FjZDYtMmE4Ny00OWIwLTg3ZjctMjE3YjA3MGViZmQ1LnBuZw==", true, new DateTime(2025, 10, 12, 17, 15, 0, 0, DateTimeKind.Unspecified), 1, "Gathering", "ملتقى", null },
                    { 16, new DateTime(2025, 10, 12, 17, 16, 0, 0, DateTimeKind.Unspecified), 1, "Forum event service.", "خدمة تنظيم المنتديات.", "ODc0M2FjZDYtMmE4Ny00OWIwLTg3ZjctMjE3YjA3MGViZmQ1LnBuZw==", true, new DateTime(2025, 10, 12, 17, 16, 0, 0, DateTimeKind.Unspecified), 1, "Forum", "منتدى", null },
                    { 17, new DateTime(2025, 10, 12, 17, 17, 0, 0, DateTimeKind.Unspecified), 1, "Seminar event service.", "خدمة تنظيم الندوات.", "ODc0M2FjZDYtMmE4Ny00OWIwLTg3ZjctMjE3YjA3MGViZmQ1LnBuZw==", true, new DateTime(2025, 10, 12, 17, 17, 0, 0, DateTimeKind.Unspecified), 1, "Seminar", "ندوة", null }
                });
        }
    }
}
