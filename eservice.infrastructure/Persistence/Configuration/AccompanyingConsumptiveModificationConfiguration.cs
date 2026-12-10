using core.Entities.Services.Summit.AccompanyingConsumptives.Modification;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace infra.Persistence.Configuration;

public class AccompanyingConsumptiveModificationConfiguration
    : IEntityTypeConfiguration<AccompanyingConsumptiveModification>
{
    public void Configure(EntityTypeBuilder<AccompanyingConsumptiveModification> builder)
    {
        builder.HasOne(x => x.Service).WithMany().HasForeignKey(x => x.FKServiceId).OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(x => x.LocationCategory)
            .WithMany()
            .HasForeignKey(x => x.FKLocationCategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(x => x.RegionObject)
            .WithMany()
            .HasForeignKey(x => x.FKRegionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.CityObject).WithMany().HasForeignKey(x => x.FKCityId).OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Location).WithMany().HasForeignKey(x => x.FKLocationId).OnDelete(DeleteBehavior.Restrict);

        // Company
        builder
            .HasOne(x => x.LinkedAccount)
            .WithMany()
            .HasForeignKey(x => x.FKLinkedAccountId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
