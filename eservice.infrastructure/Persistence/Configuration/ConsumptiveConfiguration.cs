using core.Entities.Services.Exhibition.Consumptives.New;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace infra.Persistence.Configuration;

internal sealed class ConsumptiveConfiguration : IEntityTypeConfiguration<Consumptive>
{
    public void Configure(EntityTypeBuilder<Consumptive> builder)
    {
        builder.HasOne(x => x.Category).WithMany().HasForeignKey(x => x.FKCategoryId).OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(x => x.ClassificationGroup)
            .WithMany()
            .HasForeignKey(x => x.FKClassificationGroupId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(x => x.EconomicSection)
            .WithMany()
            .HasForeignKey(x => x.FKEconomicSectionId)
            .OnDelete(DeleteBehavior.Restrict);

        // Company
        builder
            .HasOne(x => x.LinkedAccount)
            .WithMany()
            .HasForeignKey(x => x.FKLinkedAccountId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
