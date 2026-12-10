using core.Entities.services;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace infra.Persistence.Configuration;

internal sealed class ApplicationInboxRequestConfiguration : IEntityTypeConfiguration<ApplicationInboxRequest>
{
    public void Configure(EntityTypeBuilder<ApplicationInboxRequest> builder)
    {
        builder.HasIndex(x => x.ApplicationNumber).IsUnique(true);
        builder.HasOne(x => x.Company).WithMany().HasForeignKey(x => x.FkCompanyId).OnDelete(DeleteBehavior.Restrict);
    }
}
