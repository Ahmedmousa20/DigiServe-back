using core.Entities.Services.Meetings.Internships.New;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace infra.Persistence.Configuration;

internal sealed class InternshipConfiguration : IEntityTypeConfiguration<Internship>
{
    public void Configure(EntityTypeBuilder<Internship> builder)
    {
        builder.UseTpcMappingStrategy();

        builder.HasKey(x => x.Id);

        // Company
        builder
            .HasOne(x => x.LinkedAccount)
            .WithMany()
            .HasForeignKey(x => x.FKLinkedAccountId)
            .OnDelete(DeleteBehavior.Cascade);

        // Category
        builder
            .HasOne(x => x.Category)
            .WithMany()
            .HasForeignKey(x => x.FKCategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        // Service
        builder.HasOne(x => x.Service).WithMany().HasForeignKey(x => x.FKServiceId).OnDelete(DeleteBehavior.Restrict);

        // Economic Section
        builder
            .HasOne(x => x.EconomicSection)
            .WithMany()
            .HasForeignKey(x => x.FKEconomicSectionId)
            .OnDelete(DeleteBehavior.Restrict);

        // Region
        builder.HasOne(x => x.Region).WithMany().HasForeignKey(x => x.FKRegionId).OnDelete(DeleteBehavior.Restrict);

        // City
        builder.HasOne(x => x.City).WithMany().HasForeignKey(x => x.FKCityId).OnDelete(DeleteBehavior.Restrict);

        // Location
        builder
            .HasOne(x => x.Location)
            .WithMany()
            .HasForeignKey(x => x.FKLocationId)
            .OnDelete(DeleteBehavior.Restrict);

        // Location Category
        builder
            .HasOne(x => x.LocationCategory)
            .WithMany()
            .HasForeignKey(x => x.FKLocationCategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        // Event Manager
        builder
            .HasOne(x => x.EventManager)
            .WithMany()
            .HasForeignKey(x => x.FKEventManagerId)
            .OnDelete(DeleteBehavior.Restrict);

        // Active Participant
        builder
            .HasOne(x => x.ActiveParticipant)
            .WithMany()
            .HasForeignKey(x => x.FKActiveParticipantId)
            .OnDelete(DeleteBehavior.Restrict);

        // Active Participant type
        builder
            .HasOne(x => x.ParticipantType)
            .WithMany()
            .HasForeignKey(x => x.FKParticipantTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        // Internship Type
        builder
            .HasOne(x => x.InternshipType)
            .WithMany()
            .HasForeignKey(x => x.FKInternshipTypeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
