using Core.Entities.Admin.Setting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configuration;

public class EnumMainConfiguration : IEntityTypeConfiguration<EnumMain>
{
    public void Configure(EntityTypeBuilder<EnumMain> builder)
    {
        #region  Seeding

        builder.HasData(
            new EnumMain
            {
                Id = 1,
                Name = "Gender",
                NameAr = "الجنس",
                CreationDate = default,
                IsActive = true,
            },
            new EnumMain
            {
                Id = 2,
                Name = "Marital Status",
                NameAr = "الحالة الاجتماعية",
                CreationDate = default,
                IsActive = true,
            },
            new EnumMain
            {
                Id = 3,
                Name = "Feedbackpage",
                NameAr = "التقييم",
                CreationDate = default,
                IsActive = true,
            },
            new EnumMain
            {
                Id = 4,
                Name = "PositiveFeedback",
                NameAr = "التقييم الايجابي",
                CreationDate = default,
                IsActive = true,
            },
            new EnumMain
            {
                Id = 5,
                Name = "NegativeFeedback",
                NameAr = "التقييم السلبي",
                CreationDate = default,
                IsActive = true,
            },
            new EnumMain
            {
                Id = 6,
                Name = "SurveyQuestionsAnswers",
                NameAr = "اجابات اسئلة الاستبيان",
                CreationDate = default,
                IsActive = true,
            },
            new EnumMain
            {
                Id = 7,
                Name = "Privileges",
                NameAr = "الامتيازات",
                CreationDate = default,
                IsActive = true,
            },
            new EnumMain
            {
                Id = 9,
                Name = "Permanent Site",
                NameAr = "موقع دائم",
                CreationDate = default,
                IsActive = true,
            },
            new EnumMain
            {
                Id = 10,
                Name = "Temporary Site",
                NameAr = "موقع مؤقت",
                CreationDate = default,
                IsActive = true,
            },
            new EnumMain
            {
                Id = 11,
                Name = "Process type",
                NameAr = "نوع العملية",
                CreationDate = default,
                IsActive = true,
            },
            new EnumMain
            {
                Id = 12,
                Name = "Application inbox Event Type",
                NameAr = "نوع حدث الطلب",
                CreationDate = default,
                IsActive = true,
            },
            new EnumMain
            {
                Id = 13,
                Name = "Application inbox Action Type",
                NameAr = "القرار المتخذ",
                CreationDate = default,
                IsActive = true,
            },
            new EnumMain
            {
                Id = 15,
                Name = "Temporary Site For Commercial",
                NameAr = "موقع مؤقت للتجارى",
                CreationDate = default,
                IsActive = true,
            },
            new EnumMain
            {
                Id = 16,
                Name = "Email and SMS Preferred Language",
                NameAr = "اللغة المفضلة للبريد الإلكتروني والرسائل القصيرة",
                CreationDate = default,
                IsActive = true,
            },
            // ملكية المنشأة: stored on CapabilitiesHeadquarter.FkOwnershipId by hosting-venue registration
            new EnumMain
            {
                Id = 17,
                Name = "Establishment Ownership",
                NameAr = "ملكية المنشأة",
                CreationDate = default,
                IsActive = true,
            }
        );
        #endregion
    }
}
