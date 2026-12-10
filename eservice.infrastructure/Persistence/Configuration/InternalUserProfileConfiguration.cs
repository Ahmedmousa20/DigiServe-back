using core.Entities.Auth;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace infra.Persistence.Configuration;

public class InternalUserProfileConfiguration : IEntityTypeConfiguration<InternalUserProfile>
{
    public void Configure(EntityTypeBuilder<InternalUserProfile> builder)
    {
        builder
            .HasOne(p => p.User)
            .WithOne(u => u.InternalUserProfile)
            .HasForeignKey<InternalUserProfile>(p => p.FkUserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasOne(r => r.Job)
            .WithMany(d => d.InternalProfileForJobs)
            .HasForeignKey(r => r.FkJobId)
            .OnDelete(DeleteBehavior.Restrict);

        // العلاقة الثانية: Destination
        builder
            .HasOne(r => r.Department)
            .WithMany(d => d.InternalProfileForDepartments)
            .HasForeignKey(r => r.FkDepartmentId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
