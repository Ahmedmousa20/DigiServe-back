using core.Entities.Services.Exhibition.Consumptives.Modification;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace infra.Persistence.Configuration;

internal sealed class ConsumptiveModificationConfiguration : IEntityTypeConfiguration<ConsumptiveModification>
{
    public void Configure(EntityTypeBuilder<ConsumptiveModification> builder)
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
