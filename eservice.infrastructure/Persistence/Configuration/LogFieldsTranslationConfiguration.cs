using core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace infra.Persistence.Configuration;

public class LogFieldsTranslationConfiguration : IEntityTypeConfiguration<LogFieldsTranslation>
{
    public void Configure(EntityTypeBuilder<LogFieldsTranslation> builder)
    {
        builder.HasData(
            new LogFieldsTranslation
            {
                Id = 1,
                TableName = "InformativeModification",
                ColumnName = "Id",
                FieldNameEn = "ID",
                FieldNameAr = "المعرف",
            },
            new LogFieldsTranslation
            {
                Id = 2,
                TableName = "InformativeModification",
                ColumnName = "EditReason",
                FieldNameEn = "Edit Reason",
                FieldNameAr = "سبب التعديل",
            },
            new LogFieldsTranslation
            {
                Id = 3,
                TableName = "InformativeModification",
                ColumnName = "Notes",
                FieldNameEn = "Notes",
                FieldNameAr = "ملاحظات",
            },
            new LogFieldsTranslation
            {
                Id = 4,
                TableName = "InformativeModification",
                ColumnName = "IsFeesNonRefundable",
                FieldNameEn = "Fees Non-Refundable",
                FieldNameAr = "الرسوم غير قابلة للاسترداد",
            },
            new LogFieldsTranslation
            {
                Id = 5,
                TableName = "InformativeModification",
                ColumnName = "IsCorrectInfo",
                FieldNameEn = "Information Is Correct",
                FieldNameAr = "المعلومات صحيحة",
            },
            new LogFieldsTranslation
            {
                Id = 6,
                TableName = "InformativeModification",
                ColumnName = "IsTermsAndConditions",
                FieldNameEn = "Terms & Conditions Accepted",
                FieldNameAr = "الموافقة على الشروط والأحكام",
            },
            new LogFieldsTranslation
            {
                Id = 7,
                TableName = "InformativeModification",
                ColumnName = "TimeFrom",
                FieldNameEn = "Time From",
                FieldNameAr = "الوقت من",
            },
            new LogFieldsTranslation
            {
                Id = 8,
                TableName = "InformativeModification",
                ColumnName = "TimeTo",
                FieldNameEn = "Time To",
                FieldNameAr = "الوقت إلى",
            },
            new LogFieldsTranslation
            {
                Id = 9,
                TableName = "InformativeModification",
                ColumnName = "Region",
                FieldNameEn = "Region",
                FieldNameAr = "المنطقة",
            },
            new LogFieldsTranslation
            {
                Id = 10,
                TableName = "InformativeModification",
                ColumnName = "City",
                FieldNameEn = "City",
                FieldNameAr = "المدينة",
            },
            new LogFieldsTranslation
            {
                Id = 11,
                TableName = "InformativeModification",
                ColumnName = "Neighborhood",
                FieldNameEn = "Neighborhood",
                FieldNameAr = "الحي",
            },
            new LogFieldsTranslation
            {
                Id = 12,
                TableName = "InformativeModification",
                ColumnName = "Street",
                FieldNameEn = "Street",
                FieldNameAr = "الشارع",
            },
            new LogFieldsTranslation
            {
                Id = 13,
                TableName = "InformativeModification",
                ColumnName = "LocationDescription",
                FieldNameEn = "Location Description",
                FieldNameAr = "وصف الموقع",
            },
            new LogFieldsTranslation
            {
                Id = 14,
                TableName = "InformativeModification",
                ColumnName = "LocationLink",
                FieldNameEn = "Location Link",
                FieldNameAr = "رابط الموقع",
            },
            new LogFieldsTranslation
            {
                Id = 15,
                TableName = "InformativeModification",
                ColumnName = "EventVenueSpace",
                FieldNameEn = "Event Venue Space",
                FieldNameAr = "مساحة موقع الفعالية",
            },
            new LogFieldsTranslation
            {
                Id = 16,
                TableName = "InformativeModification",
                ColumnName = "AmountOfRentedSpace",
                FieldNameEn = "Rented Space Area",
                FieldNameAr = "مساحة المكان المستأجر",
            },
            new LogFieldsTranslation
            {
                Id = 17,
                TableName = "InformativeModification",
                ColumnName = "NumberOfDisplayAreas",
                FieldNameEn = "Number of Display Areas",
                FieldNameAr = "عدد مناطق العرض",
            },
            new LogFieldsTranslation
            {
                Id = 18,
                TableName = "InformativeModification",
                ColumnName = "InformativeId",
                FieldNameEn = "Informative ID",
                FieldNameAr = "معرف الطلب",
            },
            new LogFieldsTranslation
            {
                Id = 19,
                TableName = "InformativeModification",
                ColumnName = "CreationDate",
                FieldNameEn = "Creation Date",
                FieldNameAr = "تاريخ الإنشاء",
            },
            new LogFieldsTranslation
            {
                Id = 20,
                TableName = "InformativeModification",
                ColumnName = "CreationUserId",
                FieldNameEn = "Created By (User ID)",
                FieldNameAr = "مستخدم الإنشاء",
            },
            new LogFieldsTranslation
            {
                Id = 21,
                TableName = "InformativeModification",
                ColumnName = "LastUpdateDate",
                FieldNameEn = "Last Update Date",
                FieldNameAr = "تاريخ آخر تحديث",
            },
            new LogFieldsTranslation
            {
                Id = 22,
                TableName = "InformativeModification",
                ColumnName = "LastUpdateUserId",
                FieldNameEn = "Last Updated By (User ID)",
                FieldNameAr = "مستخدم آخر تحديث",
            },
            new LogFieldsTranslation
            {
                Id = 23,
                TableName = "InformativeModification",
                ColumnName = "RequestNumber",
                FieldNameEn = "Request Number",
                FieldNameAr = "رقم الطلب",
            },
            new LogFieldsTranslation
            {
                Id = 24,
                TableName = "InformativeModification",
                ColumnName = "NameEn",
                FieldNameEn = "Name (English)",
                FieldNameAr = "الاسم بالإنجليزية",
            },
            new LogFieldsTranslation
            {
                Id = 25,
                TableName = "InformativeModification",
                ColumnName = "NameAr",
                FieldNameEn = "Name (Arabic)",
                FieldNameAr = "الاسم بالعربية",
            },
            new LogFieldsTranslation
            {
                Id = 26,
                TableName = "InformativeModification",
                ColumnName = "IssueDate",
                FieldNameEn = "Issue Date",
                FieldNameAr = "تاريخ الإصدار",
            },
            new LogFieldsTranslation
            {
                Id = 27,
                TableName = "InformativeModification",
                ColumnName = "DueDate",
                FieldNameEn = "Due Date",
                FieldNameAr = "تاريخ الاستحقاق",
            },
            new LogFieldsTranslation
            {
                Id = 28,
                TableName = "InformativeModification",
                ColumnName = "FKLocationCategoryId",
                FieldNameEn = "Location Category",
                FieldNameAr = "تصنيف الموقع",
            },
            new LogFieldsTranslation
            {
                Id = 29,
                TableName = "InformativeModification",
                ColumnName = "FKRegionId",
                FieldNameEn = "Region ID",
                FieldNameAr = "معرف المنطقة",
            },
            new LogFieldsTranslation
            {
                Id = 30,
                TableName = "InformativeModification",
                ColumnName = "FKCityId",
                FieldNameEn = "City ID",
                FieldNameAr = "معرف المدينة",
            },
            new LogFieldsTranslation
            {
                Id = 31,
                TableName = "InformativeModification",
                ColumnName = "FKLocationId",
                FieldNameEn = "Location ID",
                FieldNameAr = "معرف الموقع",
            },
            new LogFieldsTranslation
            {
                Id = 32,
                TableName = "InformativeModification",
                ColumnName = "NumberRegions",
                FieldNameEn = "Number of Regions",
                FieldNameAr = "عدد المناطق",
            },
            new LogFieldsTranslation
            {
                Id = 33,
                TableName = "InformativeModification",
                ColumnName = "FKServiceId",
                FieldNameEn = "Service ID",
                FieldNameAr = "معرف الخدمة",
            },
            new LogFieldsTranslation
            {
                Id = 34,
                TableName = "InformativeModification",
                ColumnName = "EventLayoutDocId",
                FieldNameEn = "Event Layout Document",
                FieldNameAr = "مستند مخطط الفعالية",
            },
            new LogFieldsTranslation
            {
                Id = 35,
                TableName = "InformativeModification",
                ColumnName = "MunicipalLicenseDocId",
                FieldNameEn = "Municipal License Document",
                FieldNameAr = "مستند رخصة البلدية",
            },
            new LogFieldsTranslation
            {
                Id = 36,
                TableName = "InformativeModification",
                ColumnName = "BokkEventLocationDocId",
                FieldNameEn = "Event Location Booking Doc",
                FieldNameAr = "مستند حجز موقع الفعالية",
            },
            new LogFieldsTranslation
            {
                Id = 37,
                TableName = "InformativeModification",
                ColumnName = "GeneralEventPlanDocId",
                FieldNameEn = "General Event Plan Document",
                FieldNameAr = "مستند الخطة العامة للفعالية",
            },
            new LogFieldsTranslation
            {
                Id = 38,
                TableName = "InformativeModification",
                ColumnName = "ProductOwnershipDocId",
                FieldNameEn = "Product Ownership Document",
                FieldNameAr = "مستند ملكية المنتج",
            },
            new LogFieldsTranslation
            {
                Id = 39,
                TableName = "InformativeModification",
                ColumnName = "WorkplanDocId",
                FieldNameEn = "Work Plan Document",
                FieldNameAr = "مستند خطة العمل",
            }
        );
    }
}
