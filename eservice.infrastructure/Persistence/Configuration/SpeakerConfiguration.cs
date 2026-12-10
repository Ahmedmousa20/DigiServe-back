using core.Entities.Accounts.Speakers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace infra.Persistence.Configuration;

internal sealed class SpeakerConfiguration : IEntityTypeConfiguration<Speaker>
{
    public void Configure(EntityTypeBuilder<Speaker> builder)
    {
        builder.HasKey(x => x.Id);
        builder
            .HasOne(x => x.EducationLevel)
            .WithMany()
            .HasForeignKey(x => x.FkEducationLevelId)
            .OnDelete(DeleteBehavior.Restrict);
        builder
            .HasOne(x => x.Nationality)
            .WithMany()
            .HasForeignKey(x => x.FkNationalityId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Gender).WithMany().HasForeignKey(x => x.FkGenderId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Region).WithMany().HasForeignKey(x => x.FkRegionId).OnDelete(DeleteBehavior.Restrict);
        builder
            .HasOne(x => x.ResidenceCountry)
            .WithMany()
            .HasForeignKey(x => x.FkResidenceCountryId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.City).WithMany().HasForeignKey(x => x.FkCityId).OnDelete(DeleteBehavior.Restrict);
    }
}
