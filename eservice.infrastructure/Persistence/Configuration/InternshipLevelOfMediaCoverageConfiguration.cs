using core.Entities.Services.Meetings.Internships.New;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace infra.Persistence.Configuration;

internal sealed class InternshipLevelOfMediaCoverageConfiguration
    : IEntityTypeConfiguration<InternshipMediaCoverageLevel>
{
    public void Configure(EntityTypeBuilder<InternshipMediaCoverageLevel> builder)
    {
        // LevelOfMediaCoverage
        builder
            .HasOne(x => x.MediaCoverageLevel)
            .WithMany()
            .HasForeignKey(x => x.FkMediaCoverageLevelId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
