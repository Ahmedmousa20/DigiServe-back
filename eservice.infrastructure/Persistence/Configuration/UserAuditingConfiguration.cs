using Core.Entities.Auth;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class UserAuditingConfiguration : IEntityTypeConfiguration<UserAuditing>
{
    public void Configure(EntityTypeBuilder<UserAuditing> entity)
    {
        entity.ToTable("AspNetUserAuditing");
        entity.HasKey(a => a.AuditId);

        entity
            .HasOne(a => a.User)
            .WithOne(u => u.Auditing)
            .HasForeignKey<UserAuditing>(a => a.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
