using core.Entities.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace infra.Persistence.Configuration;

internal sealed class EventManagerConfiguration : IEntityTypeConfiguration<EventManager>
{
    public void Configure(EntityTypeBuilder<EventManager> builder)
    {
        builder
            .HasOne(x => x.UserProfile)
            .WithMany()
            .HasForeignKey(x => x.FKUserProfileId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasOne(x => x.DocumentType)
            .WithMany()
            .HasForeignKey(x => x.FKDocumentTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(x => x.Nationality)
            .WithMany()
            .HasForeignKey(x => x.FKNationalityId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(x => x.EducationLevel)
            .WithMany()
            .HasForeignKey(x => x.FKEducationLevelId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Gander).WithMany().HasForeignKey(x => x.FKGanderId).OnDelete(DeleteBehavior.Restrict);
    }
}
