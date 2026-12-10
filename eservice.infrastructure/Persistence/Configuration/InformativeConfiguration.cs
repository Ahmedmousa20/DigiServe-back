using core.Entities.Services.Exhibition.Informatives.New;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace infra.Persistence.Configuration;

public class InformativeConfiguration : IEntityTypeConfiguration<Informative>
{
    public void Configure(EntityTypeBuilder<Informative> builder)
    {
        builder
            .HasOne(x => x.LocationCategory)
            .WithMany()
            .HasForeignKey(x => x.FKLocationCategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        // Company
        builder
            .HasOne(x => x.LinkedAccount)
            .WithMany()
            .HasForeignKey(x => x.FKLinkedAccountId)
            .OnDelete(DeleteBehavior.Restrict);
        //builder
        //    .HasOne(x => x.RegionObject)
        //    .WithMany()
        //    .HasForeignKey(x => x.FKRegionId)
        //    .OnDelete(DeleteBehavior.Restrict);

        //builder.HasOne(x => x.CityObject).WithMany().HasForeignKey(x => x.FKCityId).OnDelete(DeleteBehavior.Restrict);
    }
}
