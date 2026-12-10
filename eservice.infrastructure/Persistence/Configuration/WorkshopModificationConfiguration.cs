using core.Entities.Services.Meetings.Workshops.Modification;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace infra.Persistence.Configuration;

internal sealed class WorkshopModificationConfiguration : IEntityTypeConfiguration<WorkshopModification>
{
    public void Configure(EntityTypeBuilder<WorkshopModification> builder)
    {
        builder.ToTable("Workshop_Modification", "Meetings");

        // Region
        builder.HasOne(x => x.Region).WithMany().HasForeignKey(x => x.FKRegionId).OnDelete(DeleteBehavior.Restrict);

        // City
        builder.HasOne(x => x.City).WithMany().HasForeignKey(x => x.FKCityId).OnDelete(DeleteBehavior.Restrict);

        // Location
        builder
            .HasOne(x => x.Location)
            .WithMany()
            .HasForeignKey(x => x.FKLocationId)
            .OnDelete(DeleteBehavior.Restrict);

        // Location Category
        builder
            .HasOne(x => x.LocationCategory)
            .WithMany()
            .HasForeignKey(x => x.FKLocationCategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
