using core.Entities.Accounts.Governmentals;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace infra.Persistence.Configuration;

internal sealed class GovernmentalConfiguration : IEntityTypeConfiguration<Governmental>
{
    public void Configure(EntityTypeBuilder<Governmental> builder)
    {
        builder.HasKey(x => x.Id);
    }
}
