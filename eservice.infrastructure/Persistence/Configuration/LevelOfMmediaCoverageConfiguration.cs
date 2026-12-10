using core.Entities.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace infra.Persistence.Configuration;

internal sealed class LevelOfMmediaCoverageConfiguration : IEntityTypeConfiguration<LevelOfMediaCoverage>
{
    public void Configure(EntityTypeBuilder<LevelOfMediaCoverage> builder)
    {
        builder.ToTable(nameof(LevelOfMediaCoverage), nameof(core.Entities.Services));
        builder.HasKey(x => x.Id);
    }
}
