using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace infra.Persistence.Configuration;

internal sealed class WorkshopLevelOfMediaCoverageConfiguration
    : IEntityTypeConfiguration<core.Entities.Services.Meetings.Workshops.New.WorkshopMediaCoverageLevel>
{
    public void Configure(
        EntityTypeBuilder<core.Entities.Services.Meetings.Workshops.New.WorkshopMediaCoverageLevel> builder
    )
    {
        // LevelOfMediaCoverage
        builder
            .HasOne(x => x.MediaCoverageLevel)
            .WithMany()
            .HasForeignKey(x => x.FkMediaCoverageLevelId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
