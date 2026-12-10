using core.Entities.Lookup;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace infra.Persistence.Configuration;

public class LookupTypeConfiguration : IEntityTypeConfiguration<LookupType>
{
    public void Configure(EntityTypeBuilder<LookupType> builder)
    {
        builder.HasData(
            new LookupType
            {
                Id = 1,
                TypeAr = "النوع",
                TypeEn = "Gender",
                IsActive = true,
            },
            new LookupType
            {
                Id = 2,
                TypeAr = "الحالة الاجتماعية",
                TypeEn = "Marital Status",
                IsActive = true,
            },
            new LookupType
            {
                Id = 3,
                TypeAr = "الدولة",
                TypeEn = "Country",
                IsActive = true,
            },
            new LookupType
            {
                Id = 4,
                TypeAr = "المدينة",
                TypeEn = "City",
                IsActive = true,
            },
            new LookupType
            {
                Id = 5,
                TypeAr = "نوع التواصل",
                TypeEn = "Contact Type",
                IsActive = true,
            },
            new LookupType
            {
                Id = 6,
                TypeAr = "الوظيفة",
                TypeEn = "Job",
                IsActive = true,
            },
            new LookupType
            {
                Id = 7,
                TypeAr = "القسم",
                TypeEn = "Department",
                IsActive = true,
            },
            new LookupType
            {
                Id = 8,
                TypeAr = "المستوى التعليمي",
                TypeEn = "Educational Level",
                IsActive = true,
            },
            new LookupType
            {
                Id = 9,
                TypeAr = "الجنسية",
                TypeEn = "Nationality",
                IsActive = true,
            },
            new LookupType
            {
                Id = 10,
                TypeAr = "المنطقة",
                TypeEn = "Region",
                IsActive = true,
            },
            new LookupType
            {
                Id = 11,
                TypeAr = "الفئات المستهدفة",
                TypeEn = "Target Groups",
                IsActive = true,
            },
            new LookupType
            {
                Id = 12,
                TypeAr = "انواع الدفع",
                TypeEn = "Payment Types",
                IsActive = true,
            },
            new LookupType
            {
                Id = 13,
                TypeAr = "نوع الوثيقه ",
                TypeEn = "Document Type",
                IsActive = true,
            },
            new LookupType
            {
                Id = 14,
                TypeAr = "قوالب الملاحظات",
                TypeEn = "Notes Templates",
                IsActive = true,
            },
            //new LookupType
            //{
            //    Id = 15,
            //    TypeAr = "نوع الحضور ",
            //    TypeEn = "Human Type",
            //    IsActive = true,
            //},
            //new LookupType
            //{
            //    Id = 16,
            //    TypeAr = "الجهات المشاركة",
            //    TypeEn = "Participating entities",
            //    IsActive = true,
            //},
            //new LookupType
            //{
            //    Id = 17,
            //    TypeAr = "مستوى التغطية الإعلامية",
            //    TypeEn = "Level of media coverage",
            //    IsActive = true,
            //},
            //new LookupType
            //{
            //    Id = 18,
            //    TypeAr = "نوع الدورة التدريبية",
            //    TypeEn = "Internship type",
            //    IsActive = true,
            //},
            new LookupType
            {
                Id = 19,
                TypeAr = "نوع الحضور للإستهلاكي",
                TypeEn = "Human Type For Consumptive",
                IsActive = true,
            },
            new LookupType
            {
                Id = 21,
                TypeAr = "نوع المنتجات ",
                TypeEn = "Product Type",
                IsActive = true,
            },
            new LookupType
            {
                Id = 22,
                TypeAr = "الفئات المستهدفة للمعرض",
                TypeEn = "Target Groups For Exhibition",
                IsActive = true,
            },
            new LookupType
            {
                Id = 23,
                TypeAr = "الجهات المستهدفة للمعرض",
                TypeEn = "Target Entities For Exhibition",
                IsActive = true,
            }
        );
    }
}
