using Core.Entities.Auth;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace infra.Persistence.Configuration;

public class PrivilegeConfiguration : IEntityTypeConfiguration<Privilege>
{
    public void Configure(EntityTypeBuilder<Privilege> builder)
    {
        builder
            .HasOne(p => p.UserProfile)
            .WithMany(u => u.Privileges)
            .HasForeignKey(p => p.FkUserProfile)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(p => p.PrivilegeToPage)
            .WithMany()
            .HasForeignKey(p => p.FkPrivilegeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(p => p.CreationUser)
            .WithMany()
            .HasForeignKey(p => p.CreationUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(p => p.LastUpdateUser)
            .WithMany()
            .HasForeignKey(p => p.LastUpdateUserId)
            .OnDelete(DeleteBehavior.Restrict);

        //// ✅ Seeding Privilege data
        builder.HasData(
            new Privilege
            {
                Id = 1,
                FkUserProfile = 1,
                FkPrivilegeId = 26,
            },
            new Privilege
            {
                Id = 2,
                FkUserProfile = 1,
                FkPrivilegeId = 27,
            },
            new Privilege
            {
                Id = 3,
                FkUserProfile = 1,
                FkPrivilegeId = 28,
            },
            new Privilege
            {
                Id = 4,
                FkUserProfile = 1,
                FkPrivilegeId = 29,
            },
            new Privilege
            {
                Id = 5,
                FkUserProfile = 1,
                FkPrivilegeId = 30,
            },
            new Privilege
            {
                Id = 6,
                FkUserProfile = 1,
                FkPrivilegeId = 31,
            },
            new Privilege
            {
                Id = 7,
                FkUserProfile = 1,
                FkPrivilegeId = 32,
            },
            new Privilege
            {
                Id = 8,
                FkUserProfile = 1,
                FkPrivilegeId = 33,
            },
            new Privilege
            {
                Id = 9,
                FkUserProfile = 1,
                FkPrivilegeId = 34,
            }
        );
    }
}
