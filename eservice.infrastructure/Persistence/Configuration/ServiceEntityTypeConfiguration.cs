using core.Entities.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace infra.Persistence.Configuration;

public class ServiceEntityTypeConfiguration : IEntityTypeConfiguration<ServiceEntityType>
{
    public void Configure(EntityTypeBuilder<ServiceEntityType> builder)
    {
        builder.HasKey(x => x.Id);

        builder.HasData(
            new ServiceEntityType
            {
                Id = 3,
                FkServiceId = 14,
                FkEntityTypeId = 1,
                CreationDate = new DateTime(2005, 8, 8),
                CreationUserId = 1,
                LastUpdateDate = new DateTime(2009, 8, 9),
                LastUpdateUserId = 1,
            },
            new ServiceEntityType
            {
                Id = 8,
                FkServiceId = 21,
                FkEntityTypeId = 2,
                CreationDate = new DateTime(2005, 8, 8),
                CreationUserId = 1,
                LastUpdateDate = new DateTime(2005, 8, 8),
                LastUpdateUserId = 1,
            },
            new ServiceEntityType
            {
                Id = 9,
                FkServiceId = 16,
                FkEntityTypeId = 1,
                CreationDate = new DateTime(2005, 8, 8),
                CreationUserId = 1,
                LastUpdateDate = new DateTime(2005, 8, 8),
                LastUpdateUserId = 1,
            },
            new ServiceEntityType
            {
                Id = 10,
                FkServiceId = 15,
                FkEntityTypeId = 1,
                CreationDate = new DateTime(2005, 8, 8),
                CreationUserId = 1,
                LastUpdateDate = new DateTime(2005, 8, 8),
                LastUpdateUserId = 1,
            },
            new ServiceEntityType
            {
                Id = 12,
                FkServiceId = 22,
                FkEntityTypeId = 3,
                CreationDate = new DateTime(2005, 9, 9),
                CreationUserId = 1,
                LastUpdateDate = new DateTime(2005, 9, 9),
                LastUpdateUserId = 1,
            },
            new ServiceEntityType
            {
                Id = 15,
                FkServiceId = 17,
                FkEntityTypeId = 7,
                CreationDate = new DateTime(1999, 9, 9),
                CreationUserId = 1,
                LastUpdateDate = new DateTime(2005, 5, 9),
                LastUpdateUserId = 1,
            },
            new ServiceEntityType
            {
                Id = 16,
                FkServiceId = 19,
                FkEntityTypeId = 1,
                CreationDate = new DateTime(2005, 9, 9),
                CreationUserId = 1,
                LastUpdateDate = new DateTime(2005, 9, 9),
                LastUpdateUserId = 1,
            },
            new ServiceEntityType
            {
                Id = 17,
                FkServiceId = 20,
                FkEntityTypeId = 1,
                CreationDate = new DateTime(2005, 9, 9),
                CreationUserId = 1,
                LastUpdateDate = new DateTime(2005, 9, 9),
                LastUpdateUserId = 1,
            },
            new ServiceEntityType
            {
                Id = 26,
                FkServiceId = 22,
                FkEntityTypeId = 1,
                CreationDate = new DateTime(2005, 9, 9),
                CreationUserId = 1,
                LastUpdateDate = new DateTime(2005, 9, 9),
                LastUpdateUserId = 1,
            }
        );
    }
}
