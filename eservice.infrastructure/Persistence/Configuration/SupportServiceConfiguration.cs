using core.Entities.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace infra.Persistence.Configuration;

public class SupportServiceConfiguration : IEntityTypeConfiguration<SupportService>
{
    public void Configure(EntityTypeBuilder<SupportService> builder)
    {
        builder.HasData(
            new SupportService
            {
                Id = 1,
                NameAr = "طلب تصديق تأشيرة",
                Name = "Visa Authentication Request",
                Icon = "NjQxZTQwY2QtNmJkNy00NTVlLTg5Y2MtMWQyYmYyZmI1MGJhLnBuZw==",
                FkEntityTypeId = 1,
                CreationDate = new DateTime(2005, 1, 9),
                CreationUserId = 1,
                LastUpdateDate = new DateTime(2005, 5, 9),
                LastUpdateUserId = 1,
            },
            new SupportService
            {
                Id = 3,
                NameAr = "اشعار مشاركة شخصيات عامة",
                Name = "Public Figures Participation Notification",
                Icon = "NjQxZTQwY2QtNmJkNy00NTVlLTg5Y2MtMWQyYmYyZmI1MGJhLnBuZw==",
                FkEntityTypeId = 1,
                CreationDate = new DateTime(2005, 9, 9),
                CreationUserId = 1,
                LastUpdateDate = new DateTime(2005, 9, 9),
                LastUpdateUserId = 1,
            },
            new SupportService
            {
                Id = 4,
                NameAr = "طلب الموافقة على المتحدثين",
                Name = "Speaker Approval Request",
                Icon = "NjQxZTQwY2QtNmJkNy00NTVlLTg5Y2MtMWQyYmYyZmI1MGJhLnBuZw==",
                FkEntityTypeId = 1,
                CreationDate = new DateTime(2005, 6, 9),
                CreationUserId = 1,
                LastUpdateDate = new DateTime(2005, 6, 9),
                LastUpdateUserId = 1,
            },
            new SupportService
            {
                Id = 5,
                NameAr = "التواصل مع خدمة العملاء",
                Name = "Contact Customer Service",
                Icon = "NjQxZTQwY2QtNmJkNy00NTVlLTg5Y2MtMWQyYmYyZmI1MGJhLnBuZw==",
                FkEntityTypeId = 1,
                CreationDate = new DateTime(2005, 9, 9),
                CreationUserId = 1,
                LastUpdateDate = new DateTime(2005, 6, 9),
            },
            new SupportService
            {
                Id = 6,
                NameAr = "خدمة رقمية",
                Name = "Digital Service",
                Icon = "NjQxZTQwY2QtNmJkNy00NTVlLTg5Y2MtMWQyYmYyZmI1MGJhLnBuZw==",
                FkEntityTypeId = 9,
                CreationDate = new DateTime(2025, 10, 15, 8, 34, 25),
                CreationUserId = 1,
            },
            new SupportService
            {
                Id = 15,
                NameAr = "خدمة رقمية ",
                Name = "Service ",
                Icon = "NjQxZTQwY2QtNmJkNy00NTVlLTg5Y2MtMWQyYmYyZmI1MGJhLnBuZw==",
                FkEntityTypeId = 8,
                CreationDate = new DateTime(2025, 10, 15, 8, 46, 4),
                CreationUserId = 1,
            }
        );
    }
}
