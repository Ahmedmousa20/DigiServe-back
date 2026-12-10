using core.Entities.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace infra.Persistence.Configuration;

public sealed class RequestActionLogConfiguration : IEntityTypeConfiguration<RequestActionLog>
{
    public void Configure(EntityTypeBuilder<RequestActionLog> builder)
    {
        builder
            .HasOne(x => x.CreationUser)
            .WithMany()
            .HasForeignKey(x => x.FkCreationUserId)
            .OnDelete(DeleteBehavior.Restrict);
        builder
            .HasOne(x => x.ApplicationUser)
            .WithMany()
            .HasForeignKey(x => x.FkApplicantUserId)
            .OnDelete(DeleteBehavior.Restrict);
        builder
            .HasOne(x => x.EventType)
            .WithMany()
            .HasForeignKey(x => x.FkEventTypeId)
            .OnDelete(DeleteBehavior.Restrict);
        builder
            .HasOne(x => x.ActionType)
            .WithMany()
            .HasForeignKey(x => x.FkActionTypeId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Process).WithMany().HasForeignKey(x => x.FkProcessId).OnDelete(DeleteBehavior.Restrict);
    }
}
