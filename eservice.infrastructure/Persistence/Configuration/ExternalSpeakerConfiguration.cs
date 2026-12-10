using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace infra.Persistence.Configuration;

internal class ExternalSpeakerConfiguration : IEntityTypeConfiguration<ExternalSpeaker>
{
    public void Configure(EntityTypeBuilder<ExternalSpeaker> builder)
    {
        builder
            .HasOne(x => x.Nationality)
            .WithMany()
            .HasForeignKey(x => x.FkNationalityId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Country).WithMany().HasForeignKey(x => x.FkCountryId).OnDelete(DeleteBehavior.Restrict);
    }
}
