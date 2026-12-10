using core.Entities.Payments;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace infra.Persistence.Configuration;

internal sealed class AccountPriceConfiguration : IEntityTypeConfiguration<AccountPrice>
{
    public void Configure(EntityTypeBuilder<AccountPrice> builder)
    {
        builder.HasData(
            // شركات تنظيم المعارض والمؤتمرات
            new()
            {
                Id = 1,
                FkEntityTypeId = 1,
                Price = 500,
            },
            // شركات ومؤسسات القطاع الخاص
            new()
            {
                Id = 2,
                FkEntityTypeId = 2,
                Price = 500,
            },
            // شركات ومؤسسات المزادات
            new()
            {
                Id = 3,
                FkEntityTypeId = 3,
                Price = 500,
            },
            // المقرات المستضيفة
            new()
            {
                Id = 4,
                FkEntityTypeId = 4,
                Price = 500,
            },
            // مركز معارض ومؤتمرات
            new()
            {
                Id = 5,
                FkEntityTypeId = 5,
                Price = 500,
            },
            // قاعات متعددة الإستخدام
            new()
            {
                Id = 6,
                FkEntityTypeId = 6,
                Price = 500,
            },
            // فنادق
            new()
            {
                Id = 7,
                FkEntityTypeId = 7,
                Price = 500,
            },
            // غرف اجتماعات مستقلة
            new()
            {
                Id = 8,
                FkEntityTypeId = 8,
                Price = 500,
            },
            // منشأة مؤقتة
            new()
            {
                Id = 9,
                FkEntityTypeId = 9,
                Price = 500,
            },
            // متحدثين
            new()
            {
                Id = 10,
                FkEntityTypeId = 10,
                Price = 500,
            },
            // جهات حكومية
            new()
            {
                Id = 11,
                FkEntityTypeId = 11,
                Price = 500,
            }
        );
    }
}
