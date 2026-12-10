using core.Entities.Accounts.Speakers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace infra.Persistence.Configuration;

internal sealed class SpeakerEventConfiguration : IEntityTypeConfiguration<SpeakerEvent>
{
    public void Configure(EntityTypeBuilder<SpeakerEvent> builder)
    {
        builder.HasKey(x => x.Id);

        builder
            .HasOne(x => x.Category)
            .WithOne()
            .HasForeignKey<SpeakerEvent>(x => x.FKCategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(x => x.ClassificationGroup)
            .WithOne()
            .HasForeignKey<SpeakerEvent>(x => x.FKClassificationGroupId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(x => x.EconomicSection)
            .WithOne()
            .HasForeignKey<SpeakerEvent>(x => x.FKEconomicSectionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
