using core.Entities.Setting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace infra.Persistence.Configuration;

public class EntityTypeConfiguration : IEntityTypeConfiguration<EntityType>
{
    public void Configure(EntityTypeBuilder<EntityType> builder)
    {
        #region Seeding
        //Seeding
        builder.HasData(
            new EntityType
            {
                Id = 1,
                NameAr = "شركات تنظيم المعارض والمؤتمرات",
                Name = "Exhibition and Converntion Companies",
                CreationDate = default,
                Link = "comercial-register-verification",
                IsActive = true,
            },
            new EntityType
            {
                Id = 2,
                NameAr = "شركات ومؤسسات القطاع الخاص",
                Name = "Private Sector Companies",
                Link = "private-sector-company",
                IsActive = true,
            },
            new EntityType
            {
                Id = 3,
                NameAr = "شركات ومؤسسات المزادات",
                Name = "Auction Companies",
                Link = "/",
                IsActive = true,
            },
            new EntityType
            {
                Id = 4,
                NameAr = "المقرات المستضيفة",
                Name = "Host headquarters",
                Link = "verify-entity",
                IsActive = true,
            },
            new EntityType
            {
                Id = 5,
                NameAr = "مركز معارض ومؤتمرات",
                Name = "Exhibition and Conference Center",
                Link = "/",
                IsActive = true,
                ParentEntityTypeId = 4,
            },
            new EntityType
            {
                Id = 6,
                NameAr = "قاعات متعددة الإستخدام",
                Name = "Multi-purpose halls",
                Link = "/",
                IsActive = true,
                ParentEntityTypeId = 4,
            },
            new EntityType
            {
                Id = 7,
                NameAr = "فنادق",
                Name = "Hotels",
                Link = "/",
                IsActive = true,
                ParentEntityTypeId = 4,
            },
            new EntityType
            {
                Id = 8,
                NameAr = "غرف اجتماعات مستقلة",
                Name = "Independent meeting rooms",
                Link = "/",
                IsActive = true,
                ParentEntityTypeId = 4,
            },
            new EntityType
            {
                Id = 9,
                NameAr = "منشأة مؤقتة",
                Name = "temporary facility",
                Link = "/",
                IsActive = true,
                ParentEntityTypeId = 4,
            },
            //new EntityType
            //{
            //    Id = 10,
            //    NameAr = "متحدثين",
            //    Name = "speaker",
            //    Link = "/",
            //    IsActive = true,
            //    ParentEntityTypeId = 4,
            //},
            //new EntityType
            //{
            //    Id = 11,
            //    NameAr = "جهات حكومية",
            //    Name = "Governmental organization",
            //    Link = "/",
            //    IsActive = true,
            //    ParentEntityTypeId = 4,
            //},
            new EntityType
            {
                Id = 12,
                NameAr = "جمعيات مهنية و علمية و صحية",
                Name = "Professional Scientific Health Association",
                Link = "professional-scientific",
                IsActive = true,
                ParentEntityTypeId = 4,
            },
            new EntityType
            {
                Id = 13,
                NameAr = "جمعيات خيرية",
                Name = "Charitable Organizations",
                Link = "chairitable-organization",
                IsActive = true,
                ParentEntityTypeId = 4,
            },
            new EntityType
            {
                Id = 14,
                NameAr = "معاهد و مراكز تدريب",
                Name = "Traning Center",
                Link = "training-center",
                IsActive = true,
                ParentEntityTypeId = 4,
            }
        );

        #endregion
    }
}
