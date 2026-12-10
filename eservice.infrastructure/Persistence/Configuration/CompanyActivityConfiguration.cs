using core.Entities.Setting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace infra.Persistence.Configuration;

internal sealed class CompanyActivityConfiguration : IEntityTypeConfiguration<CompanyActivity>
{
    public void Configure(EntityTypeBuilder<CompanyActivity> builder)
    {
        builder.ToTable(nameof(CompanyActivity), "Setting");
        builder.HasData(
            new CompanyActivity()
            {
                Id = 1,
                ExternalActivityId = "823001",
                Name = "Organizing and managing exhibitions and conferences",
                NameAr = "تنظيم وادارة المعارض والمؤتمرات",
                CreationDate = default,
                EntityTypeId = 1,
            },
            new CompanyActivity()
            {
                Id = 2,
                ExternalActivityId = "823009",
                Name = "Other activities for organizing conferences and trade fairs",
                NameAr = "أنشطة أخري لتنظيم المؤتمرات والمعارض التجارية",
                CreationDate = default,
                EntityTypeId = 1,
            },
            new CompanyActivity()
            {
                Id = 3,
                ExternalActivityId = "823006",
                Name = "Other activities for organizing conferences and trade fairs",
                NameAr = "أنشطة أخري لتنظيم المؤتمرات والمعارض التجارية",
                CreationDate = default,
                EntityTypeId = 1,
            },
            new CompanyActivity()
            {
                Id = 4,
                ExternalActivityId = "551050",
                Name = "Operating exhibition and conference centers and facilities",
                NameAr = "قصور وصالات الأفراح والمناسبات مع الإقامة",
                CreationDate = default,
                EntityTypeId = 1,
            },
            new CompanyActivity()
            {
                Id = 5,
                ExternalActivityId = "551081",
                Name = "Tourist accommodation facilities management",
                NameAr = "إدارة مرافق الايواء السياحي",
                CreationDate = default,
                EntityTypeId = 1,
            },
            new CompanyActivity()
            {
                Id = 6,
                ExternalActivityId = "551011",
                Name = "Hotels",
                NameAr = "الفنادق",
                CreationDate = default,
                EntityTypeId = 1,
            },
            new CompanyActivity()
            {
                Id = 7,
                ExternalActivityId = "551022",
                Name = "Hotel apartments",
                NameAr = "الشقق الفندقية",
                CreationDate = default,
                EntityTypeId = 1,
            },
            new CompanyActivity()
            {
                Id = 8,
                ExternalActivityId = "681030",
                Name = "Management and operation of hotel apartments",
                NameAr = "إدارة وتشغيل الشقق الفندقية",
                CreationDate = default,
                EntityTypeId = 1,
            },
            new CompanyActivity()
            {
                Id = 9,
                ExternalActivityId = "551013",
                Name = "Hereditary hotels",
                NameAr = "الفنادق الوراثية",
                CreationDate = default,
                EntityTypeId = 1,
            },
            new CompanyActivity()
            {
                Id = 10,
                ExternalActivityId = "551023",
                Name = "Hotel villas",
                NameAr = "الفلل الفندقية",
                CreationDate = default,
                EntityTypeId = 1,
            }
        );
    }
}
