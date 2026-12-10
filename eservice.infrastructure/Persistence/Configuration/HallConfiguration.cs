using core.Entities.Accounts.CapabilitiesHeadquarters.Halls;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace infra.Persistence.Configuration;

internal sealed class HallConfiguration : IEntityTypeConfiguration<Hall>
{
    public void Configure(EntityTypeBuilder<Hall> builder)
    {
        builder.HasKey(x => x.Id);

        builder
            .HasOne(h => h.CapabilitiesHeadquarter)
            .WithMany(ch => ch.Halls)
            .HasForeignKey(h => h.FKCapabilitiesHeadquarterId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
