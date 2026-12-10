using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configuration;

public class DefaultActionConfiguration : IEntityTypeConfiguration<DefaultAction>
{
    public void Configure(EntityTypeBuilder<DefaultAction> builder)
    {
        builder.HasData(
            new DefaultAction
            {
                Id = 1,
                Name = "Create",
                NameAr = "إضافة",
                Hint = "إنشاء طلب",
                IsActive = true,
            },
            new DefaultAction
            {
                Id = 2,
                Name = "Update",
                NameAr = "تعديل",
                Hint = "تعديل طلب",
                IsActive = true,
            },
            new DefaultAction
            {
                Id = 3,
                Name = "View",
                NameAr = "عرض",
                Hint = "عرض طلب",
                IsActive = true,
            }
        );
    }
}
