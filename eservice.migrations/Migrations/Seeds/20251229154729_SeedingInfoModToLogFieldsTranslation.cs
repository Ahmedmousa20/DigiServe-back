using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace infra.Migrations.Seeds
{
    /// <inheritdoc />
    public partial class SeedingInfoModToLogFieldsTranslation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "Log",
                table: "LogFieldsTranslation",
                columns: new[] { "Id", "ColumnName", "FieldNameAr", "FieldNameEn", "TableName" },
                values: new object[,]
                {
                    { 1, "Id", "المعرف", "ID", "InformativeModification" },
                    { 2, "EditReason", "سبب التعديل", "Edit Reason", "InformativeModification" },
                    { 3, "Notes", "ملاحظات", "Notes", "InformativeModification" },
                    {
                        4,
                        "IsFeesNonRefundable",
                        "الرسوم غير قابلة للاسترداد",
                        "Fees Non-Refundable",
                        "InformativeModification",
                    },
                    { 5, "IsCorrectInfo", "المعلومات صحيحة", "Information Is Correct", "InformativeModification" },
                    {
                        6,
                        "IsTermsAndConditions",
                        "الموافقة على الشروط والأحكام",
                        "Terms & Conditions Accepted",
                        "InformativeModification",
                    },
                    { 7, "TimeFrom", "الوقت من", "Time From", "InformativeModification" },
                    { 8, "TimeTo", "الوقت إلى", "Time To", "InformativeModification" },
                    { 9, "Region", "المنطقة", "Region", "InformativeModification" },
                    { 10, "City", "المدينة", "City", "InformativeModification" },
                    { 11, "Neighborhood", "الحي", "Neighborhood", "InformativeModification" },
                    { 12, "Street", "الشارع", "Street", "InformativeModification" },
                    { 13, "LocationDescription", "وصف الموقع", "Location Description", "InformativeModification" },
                    { 14, "LocationLink", "رابط الموقع", "Location Link", "InformativeModification" },
                    { 15, "EventVenueSpace", "مساحة موقع الفعالية", "Event Venue Space", "InformativeModification" },
                    {
                        16,
                        "AmountOfRentedSpace",
                        "مساحة المكان المستأجر",
                        "Rented Space Area",
                        "InformativeModification",
                    },
                    {
                        17,
                        "NumberOfDisplayAreas",
                        "عدد مناطق العرض",
                        "Number of Display Areas",
                        "InformativeModification",
                    },
                    { 18, "InformativeId", "معرف الطلب", "Informative ID", "InformativeModification" },
                    { 19, "CreationDate", "تاريخ الإنشاء", "Creation Date", "InformativeModification" },
                    { 20, "CreationUserId", "مستخدم الإنشاء", "Created By (User ID)", "InformativeModification" },
                    { 21, "LastUpdateDate", "تاريخ آخر تحديث", "Last Update Date", "InformativeModification" },
                    {
                        22,
                        "LastUpdateUserId",
                        "مستخدم آخر تحديث",
                        "Last Updated By (User ID)",
                        "InformativeModification",
                    },
                    { 23, "RequestNumber", "رقم الطلب", "Request Number", "InformativeModification" },
                    { 24, "NameEn", "الاسم بالإنجليزية", "Name (English)", "InformativeModification" },
                    { 25, "NameAr", "الاسم بالعربية", "Name (Arabic)", "InformativeModification" },
                    { 26, "IssueDate", "تاريخ الإصدار", "Issue Date", "InformativeModification" },
                    { 27, "DueDate", "تاريخ الاستحقاق", "Due Date", "InformativeModification" },
                    { 28, "FKLocationCategoryId", "تصنيف الموقع", "Location Category", "InformativeModification" },
                    { 29, "FKRegionId", "معرف المنطقة", "Region ID", "InformativeModification" },
                    { 30, "FKCityId", "معرف المدينة", "City ID", "InformativeModification" },
                    { 31, "FKLocationId", "معرف الموقع", "Location ID", "InformativeModification" },
                    { 32, "NumberRegions", "عدد المناطق", "Number of Regions", "InformativeModification" },
                    { 33, "FKServiceId", "معرف الخدمة", "Service ID", "InformativeModification" },
                    {
                        34,
                        "EventLayoutDocId",
                        "مستند مخطط الفعالية",
                        "Event Layout Document",
                        "InformativeModification",
                    },
                    {
                        35,
                        "MunicipalLicenseDocId",
                        "مستند رخصة البلدية",
                        "Municipal License Document",
                        "InformativeModification",
                    },
                    {
                        36,
                        "BokkEventLocationDocId",
                        "مستند حجز موقع الفعالية",
                        "Event Location Booking Doc",
                        "InformativeModification",
                    },
                    {
                        37,
                        "GeneralEventPlanDocId",
                        "مستند الخطة العامة للفعالية",
                        "General Event Plan Document",
                        "InformativeModification",
                    },
                    {
                        38,
                        "ProductOwnershipDocId",
                        "مستند ملكية المنتج",
                        "Product Ownership Document",
                        "InformativeModification",
                    },
                    { 39, "WorkplanDocId", "مستند خطة العمل", "Work Plan Document", "InformativeModification" },
                }
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(schema: "Log", table: "LogFieldsTranslation", keyColumn: "Id", keyValue: 1);

            migrationBuilder.DeleteData(schema: "Log", table: "LogFieldsTranslation", keyColumn: "Id", keyValue: 2);

            migrationBuilder.DeleteData(schema: "Log", table: "LogFieldsTranslation", keyColumn: "Id", keyValue: 3);

            migrationBuilder.DeleteData(schema: "Log", table: "LogFieldsTranslation", keyColumn: "Id", keyValue: 4);

            migrationBuilder.DeleteData(schema: "Log", table: "LogFieldsTranslation", keyColumn: "Id", keyValue: 5);

            migrationBuilder.DeleteData(schema: "Log", table: "LogFieldsTranslation", keyColumn: "Id", keyValue: 6);

            migrationBuilder.DeleteData(schema: "Log", table: "LogFieldsTranslation", keyColumn: "Id", keyValue: 7);

            migrationBuilder.DeleteData(schema: "Log", table: "LogFieldsTranslation", keyColumn: "Id", keyValue: 8);

            migrationBuilder.DeleteData(schema: "Log", table: "LogFieldsTranslation", keyColumn: "Id", keyValue: 9);

            migrationBuilder.DeleteData(schema: "Log", table: "LogFieldsTranslation", keyColumn: "Id", keyValue: 10);

            migrationBuilder.DeleteData(schema: "Log", table: "LogFieldsTranslation", keyColumn: "Id", keyValue: 11);

            migrationBuilder.DeleteData(schema: "Log", table: "LogFieldsTranslation", keyColumn: "Id", keyValue: 12);

            migrationBuilder.DeleteData(schema: "Log", table: "LogFieldsTranslation", keyColumn: "Id", keyValue: 13);

            migrationBuilder.DeleteData(schema: "Log", table: "LogFieldsTranslation", keyColumn: "Id", keyValue: 14);

            migrationBuilder.DeleteData(schema: "Log", table: "LogFieldsTranslation", keyColumn: "Id", keyValue: 15);

            migrationBuilder.DeleteData(schema: "Log", table: "LogFieldsTranslation", keyColumn: "Id", keyValue: 16);

            migrationBuilder.DeleteData(schema: "Log", table: "LogFieldsTranslation", keyColumn: "Id", keyValue: 17);

            migrationBuilder.DeleteData(schema: "Log", table: "LogFieldsTranslation", keyColumn: "Id", keyValue: 18);

            migrationBuilder.DeleteData(schema: "Log", table: "LogFieldsTranslation", keyColumn: "Id", keyValue: 19);

            migrationBuilder.DeleteData(schema: "Log", table: "LogFieldsTranslation", keyColumn: "Id", keyValue: 20);

            migrationBuilder.DeleteData(schema: "Log", table: "LogFieldsTranslation", keyColumn: "Id", keyValue: 21);

            migrationBuilder.DeleteData(schema: "Log", table: "LogFieldsTranslation", keyColumn: "Id", keyValue: 22);

            migrationBuilder.DeleteData(schema: "Log", table: "LogFieldsTranslation", keyColumn: "Id", keyValue: 23);

            migrationBuilder.DeleteData(schema: "Log", table: "LogFieldsTranslation", keyColumn: "Id", keyValue: 24);

            migrationBuilder.DeleteData(schema: "Log", table: "LogFieldsTranslation", keyColumn: "Id", keyValue: 25);

            migrationBuilder.DeleteData(schema: "Log", table: "LogFieldsTranslation", keyColumn: "Id", keyValue: 26);

            migrationBuilder.DeleteData(schema: "Log", table: "LogFieldsTranslation", keyColumn: "Id", keyValue: 27);

            migrationBuilder.DeleteData(schema: "Log", table: "LogFieldsTranslation", keyColumn: "Id", keyValue: 28);

            migrationBuilder.DeleteData(schema: "Log", table: "LogFieldsTranslation", keyColumn: "Id", keyValue: 29);

            migrationBuilder.DeleteData(schema: "Log", table: "LogFieldsTranslation", keyColumn: "Id", keyValue: 30);

            migrationBuilder.DeleteData(schema: "Log", table: "LogFieldsTranslation", keyColumn: "Id", keyValue: 31);

            migrationBuilder.DeleteData(schema: "Log", table: "LogFieldsTranslation", keyColumn: "Id", keyValue: 32);

            migrationBuilder.DeleteData(schema: "Log", table: "LogFieldsTranslation", keyColumn: "Id", keyValue: 33);

            migrationBuilder.DeleteData(schema: "Log", table: "LogFieldsTranslation", keyColumn: "Id", keyValue: 34);

            migrationBuilder.DeleteData(schema: "Log", table: "LogFieldsTranslation", keyColumn: "Id", keyValue: 35);

            migrationBuilder.DeleteData(schema: "Log", table: "LogFieldsTranslation", keyColumn: "Id", keyValue: 36);

            migrationBuilder.DeleteData(schema: "Log", table: "LogFieldsTranslation", keyColumn: "Id", keyValue: 37);

            migrationBuilder.DeleteData(schema: "Log", table: "LogFieldsTranslation", keyColumn: "Id", keyValue: 38);

            migrationBuilder.DeleteData(schema: "Log", table: "LogFieldsTranslation", keyColumn: "Id", keyValue: 39);
        }
    }
}
