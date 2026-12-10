using core.Entities.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace infra.Persistence.Configuration;

public class ServiceConfiguration : IEntityTypeConfiguration<Service>
{
    public void Configure(EntityTypeBuilder<Service> builder)
    {
        var icon = "ODc0M2FjZDYtMmE4Ny00OWIwLTg3ZjctMjE3YjA3MGViZmQ1LnBuZw==";
        var baseDate = new DateTime(2025, 10, 12, 17, 00, 00);

        builder.HasData(
            // =========================
            // Parents
            // =========================
            new Service
            {
                Id = 1,
                NameAr = "ترخيص اجتماعات",
                Name = "Meetings License",
                ParentServiceId = null,
                DescriptionAr = "خدمة ترخيص الاجتماعات وما يتبعها من فعاليات.",
                Description = "Meetings licensing service and related activities.",
                Icon = icon,
                IsActive = true,
                CreationDate = baseDate.AddMinutes(1),
                CreationUserId = 1,
                LastUpdateDate = baseDate.AddMinutes(1),
                LastUpdateUserId = 1,
            },
            new Service
            {
                Id = 2,
                NameAr = "ترخيص المعارض",
                Name = "Exhibitions License",
                ParentServiceId = null,
                DescriptionAr = "خدمة ترخيص المعارض وتنظيمها بمختلف أنواعها.",
                Description = "Exhibitions licensing service for different exhibition types.",
                Icon = icon,
                IsActive = true,
                CreationDate = baseDate.AddMinutes(2),
                CreationUserId = 1,
                LastUpdateDate = baseDate.AddMinutes(2),
                LastUpdateUserId = 1,
            },
            new Service
            {
                Id = 3,
                NameAr = "ترخيص المؤتمرات",
                Name = "Conferences License",
                ParentServiceId = null,
                DescriptionAr = "خدمة ترخيص المؤتمرات وتنظيمها بمختلف أنواعها.",
                Description = "Conferences licensing service for different conference types.",
                Icon = icon,
                IsActive = true,
                CreationDate = baseDate.AddMinutes(3),
                CreationUserId = 1,
                LastUpdateDate = baseDate.AddMinutes(3),
                LastUpdateUserId = 1,
            },
            // =========================
            // Children of: ترخيص اجتماعات (ParentServiceId = 1)
            // =========================
            new Service
            {
                Id = 4,
                NameAr = "اجتماع",
                Name = "Meeting",
                ParentServiceId = 1,
                DescriptionAr = "خدمة الاجتماع وتنظيم جلسات النقاش.",
                Description = "Meeting service for organizing discussion sessions.",
                Icon = icon,
                IsActive = true,
                CreationDate = baseDate.AddMinutes(4),
                CreationUserId = 1,
                LastUpdateDate = baseDate.AddMinutes(4),
                LastUpdateUserId = 1,
            },
            new Service
            {
                Id = 5,
                NameAr = "ورشة عمل",
                Name = "Workshop",
                ParentServiceId = 1,
                DescriptionAr = "خدمة ورش العمل والأنشطة التطبيقية.",
                Description = "Workshop service for hands-on activities.",
                Icon = icon,
                IsActive = true,
                CreationDate = baseDate.AddMinutes(5),
                CreationUserId = 1,
                LastUpdateDate = baseDate.AddMinutes(5),
                LastUpdateUserId = 1,
            },
            new Service
            {
                Id = 6,
                NameAr = "دورة تدريبية",
                Name = "Training Course",
                ParentServiceId = 1,
                DescriptionAr = "خدمة الدورات التدريبية وبناء القدرات.",
                Description = "Training course service for capacity building.",
                Icon = icon,
                IsActive = true,
                CreationDate = baseDate.AddMinutes(6),
                CreationUserId = 1,
                LastUpdateDate = baseDate.AddMinutes(6),
                LastUpdateUserId = 1,
            },
            new Service
            {
                Id = 7,
                NameAr = "محاضرة",
                Name = "Lecture",
                ParentServiceId = 1,
                DescriptionAr = "خدمة المحاضرات والندوات التوعوية.",
                Description = "Lecture service for talks and awareness sessions.",
                Icon = icon,
                IsActive = true,
                CreationDate = baseDate.AddMinutes(7),
                CreationUserId = 1,
                LastUpdateDate = baseDate.AddMinutes(7),
                LastUpdateUserId = 1,
            },
            // =========================
            // Children of: ترخيص المعارض (ParentServiceId = 2)
            // =========================
            new Service
            {
                Id = 8,
                NameAr = "معرض تجاري",
                Name = "Trade Exhibition",
                ParentServiceId = 2,
                DescriptionAr = "ترخيص المعارض التجارية للمنتجات والخدمات.",
                Description = "Licensing for trade exhibitions of products and services.",
                Icon = icon,
                IsActive = true,
                CreationDate = baseDate.AddMinutes(8),
                CreationUserId = 1,
                LastUpdateDate = baseDate.AddMinutes(8),
                LastUpdateUserId = 1,
            },
            new Service
            {
                Id = 9,
                NameAr = "معرض سلع استهلاكية",
                Name = "Consumer Goods Exhibition",
                ParentServiceId = 2,
                DescriptionAr = "ترخيص معارض السلع الاستهلاكية الموجهة للجمهور.",
                Description = "Licensing for consumer goods exhibitions targeted to the public.",
                Icon = icon,
                IsActive = true,
                CreationDate = baseDate.AddMinutes(9),
                CreationUserId = 1,
                LastUpdateDate = baseDate.AddMinutes(9),
                LastUpdateUserId = 1,
            },
            new Service
            {
                Id = 10,
                NameAr = "معرض مزاد",
                Name = "Auction Exhibition",
                ParentServiceId = 1,
                DescriptionAr = "ترخيص معارض المزاد لعرض وبيع المنتجات عبر المزادات.",
                Description = "Licensing for auction exhibitions to display and sell items via auctions.",
                Icon = icon,
                IsActive = true,
                CreationDate = baseDate.AddMinutes(10),
                CreationUserId = 1,
                LastUpdateDate = baseDate.AddMinutes(10),
                LastUpdateUserId = 1,
            },
            new Service
            {
                Id = 11,
                NameAr = "معرض توعوي",
                Name = "Awareness Exhibition",
                ParentServiceId = 2,
                DescriptionAr = "ترخيص المعارض التوعوية لنشر المعرفة والتثقيف.",
                Description = "Licensing for awareness exhibitions for education and outreach.",
                Icon = icon,
                IsActive = true,
                CreationDate = baseDate.AddMinutes(11),
                CreationUserId = 1,
                LastUpdateDate = baseDate.AddMinutes(11),
                LastUpdateUserId = 1,
            },
            new Service
            {
                Id = 12,
                NameAr = "معرض تعريفي",
                Name = "Introductory Exhibition",
                ParentServiceId = 2,
                DescriptionAr = "ترخيص المعارض التعريفية للتعريف بالجهات والمنتجات والخدمات.",
                Description = "Licensing for introductory exhibitions to introduce entities, products, or services.",
                Icon = icon,
                IsActive = true,
                CreationDate = baseDate.AddMinutes(12),
                CreationUserId = 1,
                LastUpdateDate = baseDate.AddMinutes(12),
                LastUpdateUserId = 1,
            },
            new Service
            {
                Id = 13,
                NameAr = "معرض غير ربحي",
                Name = "Non-Profit Exhibition",
                ParentServiceId = 2,
                DescriptionAr = "ترخيص المعارض غير الربحية ذات الأهداف المجتمعية.",
                Description = "Licensing for non-profit exhibitions with community goals.",
                Icon = icon,
                IsActive = true,
                CreationDate = baseDate.AddMinutes(13),
                CreationUserId = 1,
                LastUpdateDate = baseDate.AddMinutes(13),
                LastUpdateUserId = 1,
            },
            new Service
            {
                Id = 14,
                NameAr = "معرض توظيف",
                Name = "Job Fair",
                ParentServiceId = 2,
                DescriptionAr = "ترخيص معارض التوظيف لربط الباحثين عن عمل بجهات التوظيف.",
                Description = "Licensing for job fairs connecting job seekers with employers.",
                Icon = icon,
                IsActive = true,
                CreationDate = baseDate.AddMinutes(14),
                CreationUserId = 1,
                LastUpdateDate = baseDate.AddMinutes(14),
                LastUpdateUserId = 1,
            },
            // =========================
            // Children of: ترخيص المؤتمرات (ParentServiceId = 3)
            // =========================
            new Service
            {
                Id = 15,
                NameAr = "ملتقى تجاري",
                Name = "Forum Commercial",
                ParentServiceId = 3,
                DescriptionAr = "ترخيص الملتقيات لتنظيم لقاءات تجمع المهتمين بموضوع محدد.",
                Description = "Licensing for gatherings that bring interested participants around a specific topic.",
                Icon = icon,
                IsActive = true,
                CreationDate = baseDate.AddMinutes(15),
                CreationUserId = 1,
                LastUpdateDate = baseDate.AddMinutes(15),
                LastUpdateUserId = 1,
            },
            new Service
            {
                Id = 16,
                NameAr = "مؤتمر",
                Name = "Conference",
                ParentServiceId = 3,
                DescriptionAr = "ترخيص المؤتمرات لعرض ومناقشة الموضوعات على نطاق واسع.",
                Description = "Licensing for conferences to present and discuss topics at scale.",
                Icon = icon,
                IsActive = true,
                CreationDate = baseDate.AddMinutes(16),
                CreationUserId = 1,
                LastUpdateDate = baseDate.AddMinutes(16),
                LastUpdateUserId = 1,
            },
            new Service
            {
                Id = 17,
                NameAr = "منتدى",
                Name = "Forum",
                ParentServiceId = 3,
                DescriptionAr = "ترخيص المنتديات لتبادل الخبرات والمعرفة بين المشاركين.",
                Description = "Licensing for forums to exchange expertise and knowledge among participants.",
                Icon = icon,
                IsActive = true,
                CreationDate = baseDate.AddMinutes(17),
                CreationUserId = 1,
                LastUpdateDate = baseDate.AddMinutes(17),
                LastUpdateUserId = 1,
            },
            new Service
            {
                Id = 18,
                NameAr = "ندوة",
                Name = "Seminar",
                ParentServiceId = 3,
                DescriptionAr = "ترخيص الندوات لتنظيم جلسات نقاش وطرح محاور متخصصة.",
                Description = "Licensing for seminars to organize discussions and specialized topics.",
                Icon = icon,
                IsActive = true,
                CreationDate = baseDate.AddMinutes(18),
                CreationUserId = 1,
                LastUpdateDate = baseDate.AddMinutes(18),
                LastUpdateUserId = 1,
            },
            new Service
            {
                Id = 19,
                NameAr = "ملتقى إستهلاكي",
                Name = "Forum Consumptive",
                ParentServiceId = 3,
                DescriptionAr = "ترخيص المؤتمرات لعرض ومناقشة الموضوعات على نطاق واسع.",
                Description = "Licensing for conferences to present and discuss topics at scale.",
                Icon = icon,
                IsActive = true,
                CreationDate = baseDate.AddMinutes(16),
                CreationUserId = 1,
                LastUpdateDate = baseDate.AddMinutes(16),
                LastUpdateUserId = 1,
            },
            new Service
            {
                Id = 20,
                NameAr = "طلب تصديق تأشيرة",
                Name = "Visa Attestation",
                ParentServiceId = 3,
                DescriptionAr = "ترخيص المؤتمرات لعرض ومناقشة الموضوعات على نطاق واسع.",
                Description = "Licensing for conferences to present and discuss topics at scale.",
                Icon = icon,
                IsActive = true,
                CreationDate = baseDate.AddMinutes(16),
                CreationUserId = 1,
                LastUpdateDate = baseDate.AddMinutes(16),
                LastUpdateUserId = 1,
            }
        );
    }
}
