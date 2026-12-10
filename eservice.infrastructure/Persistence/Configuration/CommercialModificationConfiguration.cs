using core.Entities.Services.Exhibition.Commercials.Modification;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace infra.Persistence.Configuration;

internal sealed class CommercialModificationConfiguration : IEntityTypeConfiguration<CommercialModification>
{
    public void Configure(EntityTypeBuilder<CommercialModification> builder)
    {
        // Event Manager
        builder.HasOne(x => x.Service).WithMany().HasForeignKey(x => x.FKServiceId).OnDelete(DeleteBehavior.Restrict);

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

        // Company
        builder
            .HasOne(x => x.LinkedAccount)
            .WithMany()
            .HasForeignKey(x => x.FKLinkedAccountId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
