//using Microsoft.EntityFrameworkCore.Migrations;

//#nullable disable

//namespace infra.Migrations.Tables
//{
//    /// <inheritdoc />
//    public partial class SeedingOfServiceswithNonIdyntityService : Migration
//    {
//        /// <inheritdoc />
//        protected override void Up(MigrationBuilder migrationBuilder)
//        {
//            migrationBuilder
//                .AlterColumn<int>(
//                    name: "Id",
//                    schema: "Master",
//                    table: "Service",
//                    type: "int",
//                    nullable: false,
//                    oldClrType: typeof(int),
//                    oldType: "int"
//                )
//                .OldAnnotation("SqlServer:Identity", "1, 1");

//            migrationBuilder.UpdateData(
//                schema: "Master",
//                table: "Service",
//                keyColumn: "Id",
//                keyValue: 1,
//                columns: new[] { "Description", "DescriptionAr", "Name", "NameAr" },
//                values: new object[]
//                {
//                    "Meetings licensing service and related activities.",
//                    "خدمة ترخيص الاجتماعات وما يتبعها من فعاليات.",
//                    "Meetings License",
//                    "ترخيص اجتماعات",
//                }
//            );

//            migrationBuilder.UpdateData(
//                schema: "Master",
//                table: "Service",
//                keyColumn: "Id",
//                keyValue: 2,
//                columns: new[] { "Description", "DescriptionAr", "Name", "NameAr" },
//                values: new object[]
//                {
//                    "Exhibitions licensing service for different exhibition types.",
//                    "خدمة ترخيص المعارض وتنظيمها بمختلف أنواعها.",
//                    "Exhibitions License",
//                    "ترخيص المعارض",
//                }
//            );

//            migrationBuilder.UpdateData(
//                schema: "Master",
//                table: "Service",
//                keyColumn: "Id",
//                keyValue: 3,
//                columns: new[] { "Description", "DescriptionAr", "Name", "NameAr" },
//                values: new object[]
//                {
//                    "Conferences licensing service for different conference types.",
//                    "خدمة ترخيص المؤتمرات وتنظيمها بمختلف أنواعها.",
//                    "Conferences License",
//                    "ترخيص المؤتمرات",
//                }
//            );

//            migrationBuilder.UpdateData(
//                schema: "Master",
//                table: "Service",
//                keyColumn: "Id",
//                keyValue: 4,
//                columns: new[] { "Description", "DescriptionAr", "Name", "NameAr", "ParentServiceId" },
//                values: new object[]
//                {
//                    "Meeting service for organizing discussion sessions.",
//                    "خدمة الاجتماع وتنظيم جلسات النقاش.",
//                    "Meeting",
//                    "اجتماع",
//                    1,
//                }
//            );

//            migrationBuilder.UpdateData(
//                schema: "Master",
//                table: "Service",
//                keyColumn: "Id",
//                keyValue: 5,
//                columns: new[] { "Description", "DescriptionAr", "Name", "NameAr", "ParentServiceId" },
//                values: new object[]
//                {
//                    "Workshop service for hands-on activities.",
//                    "خدمة ورش العمل والأنشطة التطبيقية.",
//                    "Workshop",
//                    "ورشة عمل",
//                    1,
//                }
//            );

//            migrationBuilder.UpdateData(
//                schema: "Master",
//                table: "Service",
//                keyColumn: "Id",
//                keyValue: 6,
//                columns: new[] { "Description", "DescriptionAr", "Name", "NameAr", "ParentServiceId" },
//                values: new object[]
//                {
//                    "Training course service for capacity building.",
//                    "خدمة الدورات التدريبية وبناء القدرات.",
//                    "Training Course",
//                    "دورة تدريبية",
//                    1,
//                }
//            );

//            migrationBuilder.UpdateData(
//                schema: "Master",
//                table: "Service",
//                keyColumn: "Id",
//                keyValue: 7,
//                columns: new[] { "Description", "DescriptionAr", "Name", "NameAr", "ParentServiceId" },
//                values: new object[]
//                {
//                    "Lecture service for talks and awareness sessions.",
//                    "خدمة المحاضرات والندوات التوعوية.",
//                    "Lecture",
//                    "محاضرة",
//                    1,
//                }
//            );

//            migrationBuilder.UpdateData(
//                schema: "Master",
//                table: "Service",
//                keyColumn: "Id",
//                keyValue: 8,
//                columns: new[] { "Description", "DescriptionAr", "Name", "NameAr", "ParentServiceId" },
//                values: new object[]
//                {
//                    "Licensing for trade exhibitions of products and services.",
//                    "ترخيص المعارض التجارية للمنتجات والخدمات.",
//                    "Trade Exhibition",
//                    "معرض تجاري",
//                    2,
//                }
//            );

//            migrationBuilder.UpdateData(
//                schema: "Master",
//                table: "Service",
//                keyColumn: "Id",
//                keyValue: 9,
//                columns: new[] { "Description", "DescriptionAr", "Name", "NameAr", "ParentServiceId" },
//                values: new object[]
//                {
//                    "Licensing for consumer goods exhibitions targeted to the public.",
//                    "ترخيص معارض السلع الاستهلاكية الموجهة للجمهور.",
//                    "Consumer Goods Exhibition",
//                    "معرض سلع استهلاكية",
//                    2,
//                }
//            );

//            migrationBuilder.UpdateData(
//                schema: "Master",
//                table: "Service",
//                keyColumn: "Id",
//                keyValue: 10,
//                columns: new[] { "Description", "DescriptionAr", "Name", "NameAr", "ParentServiceId" },
//                values: new object[]
//                {
//                    "Licensing for auction exhibitions to display and sell items via auctions.",
//                    "ترخيص معارض المزاد لعرض وبيع المنتجات عبر المزادات.",
//                    "Auction Exhibition",
//                    "معرض مزاد",
//                    2,
//                }
//            );

//            migrationBuilder.UpdateData(
//                schema: "Master",
//                table: "Service",
//                keyColumn: "Id",
//                keyValue: 11,
//                columns: new[] { "Description", "DescriptionAr", "Name", "NameAr", "ParentServiceId" },
//                values: new object[]
//                {
//                    "Licensing for awareness exhibitions for education and outreach.",
//                    "ترخيص المعارض التوعوية لنشر المعرفة والتثقيف.",
//                    "Awareness Exhibition",
//                    "معرض توعوي",
//                    2,
//                }
//            );

//            migrationBuilder.UpdateData(
//                schema: "Master",
//                table: "Service",
//                keyColumn: "Id",
//                keyValue: 12,
//                columns: new[] { "Description", "DescriptionAr", "Name", "NameAr", "ParentServiceId" },
//                values: new object[]
//                {
//                    "Licensing for introductory exhibitions to introduce entities, products, or services.",
//                    "ترخيص المعارض التعريفية للتعريف بالجهات والمنتجات والخدمات.",
//                    "Introductory Exhibition",
//                    "معرض تعريفي",
//                    2,
//                }
//            );

//            migrationBuilder.UpdateData(
//                schema: "Master",
//                table: "Service",
//                keyColumn: "Id",
//                keyValue: 13,
//                columns: new[] { "Description", "DescriptionAr", "Name", "NameAr", "ParentServiceId" },
//                values: new object[]
//                {
//                    "Licensing for non-profit exhibitions with community goals.",
//                    "ترخيص المعارض غير الربحية ذات الأهداف المجتمعية.",
//                    "Non-Profit Exhibition",
//                    "معرض غير ربحي",
//                    2,
//                }
//            );

//            migrationBuilder.UpdateData(
//                schema: "Master",
//                table: "Service",
//                keyColumn: "Id",
//                keyValue: 14,
//                columns: new[] { "Description", "DescriptionAr", "Name", "NameAr", "ParentServiceId" },
//                values: new object[]
//                {
//                    "Licensing for job fairs connecting job seekers with employers.",
//                    "ترخيص معارض التوظيف لربط الباحثين عن عمل بجهات التوظيف.",
//                    "Job Fair",
//                    "معرض توظيف",
//                    2,
//                }
//            );

//            migrationBuilder.UpdateData(
//                schema: "Master",
//                table: "Service",
//                keyColumn: "Id",
//                keyValue: 15,
//                columns: new[] { "Description", "DescriptionAr", "Name", "ParentServiceId" },
//                values: new object[]
//                {
//                    "Licensing for gatherings that bring interested participants around a specific topic.",
//                    "ترخيص الملتقيات لتنظيم لقاءات تجمع المهتمين بموضوع محدد.",
//                    "Forum Gathering",
//                    3,
//                }
//            );

//            migrationBuilder.UpdateData(
//                schema: "Master",
//                table: "Service",
//                keyColumn: "Id",
//                keyValue: 16,
//                columns: new[] { "Description", "DescriptionAr", "Name", "NameAr", "ParentServiceId" },
//                values: new object[]
//                {
//                    "Licensing for conferences to present and discuss topics at scale.",
//                    "ترخيص المؤتمرات لعرض ومناقشة الموضوعات على نطاق واسع.",
//                    "Conference",
//                    "مؤتمر",
//                    3,
//                }
//            );

//            migrationBuilder.UpdateData(
//                schema: "Master",
//                table: "Service",
//                keyColumn: "Id",
//                keyValue: 17,
//                columns: new[] { "Description", "DescriptionAr", "Name", "NameAr", "ParentServiceId" },
//                values: new object[]
//                {
//                    "Licensing for forums to exchange expertise and knowledge among participants.",
//                    "ترخيص المنتديات لتبادل الخبرات والمعرفة بين المشاركين.",
//                    "Forum",
//                    "منتدى",
//                    3,
//                }
//            );

//            migrationBuilder.InsertData(
//                schema: "Master",
//                table: "Service",
//                columns: new[]
//                {
//                    "Id",
//                    "CreationDate",
//                    "CreationUserId",
//                    "Description",
//                    "DescriptionAr",
//                    "Icon",
//                    "IsActive",
//                    "LastUpdateDate",
//                    "LastUpdateUserId",
//                    "Name",
//                    "NameAr",
//                    "ParentServiceId",
//                },
//                values: new object[]
//                {
//                    18,
//                    new DateTime(2025, 10, 12, 17, 18, 0, 0, DateTimeKind.Unspecified),
//                    1,
//                    "Licensing for seminars to organize discussions and specialized topics.",
//                    "ترخيص الندوات لتنظيم جلسات نقاش وطرح محاور متخصصة.",
//                    "ODc0M2FjZDYtMmE4Ny00OWIwLTg3ZjctMjE3YjA3MGViZmQ1LnBuZw==",
//                    true,
//                    new DateTime(2025, 10, 12, 17, 18, 0, 0, DateTimeKind.Unspecified),
//                    1,
//                    "Seminar",
//                    "ندوة",
//                    3,
//                }
//            );
//        }

//        /// <inheritdoc />
//        protected override void Down(MigrationBuilder migrationBuilder) { }
//    }
//}
