using core.Entities.Accounts.CapabilitiesHeadquarters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace infra.Persistence.Configuration;

public sealed class CapabilitiesHeadquarterConfiguration : IEntityTypeConfiguration<CapabilitiesHeadquarter>
{
    public void Configure(EntityTypeBuilder<CapabilitiesHeadquarter> builder)
    {
        builder.HasOne(x => x.Type).WithMany().HasForeignKey(x => x.FKTypeId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Category).WithMany().HasForeignKey(x => x.FKCategoryId).OnDelete(DeleteBehavior.Restrict);
        builder
            .HasOne(x => x.SubCategory)
            .WithMany()
            .HasForeignKey(x => x.FKSubCategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
