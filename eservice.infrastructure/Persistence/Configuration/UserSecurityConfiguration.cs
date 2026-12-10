using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class UserSecurityConfiguration : IEntityTypeConfiguration<UserSecurity>
{
    public void Configure(EntityTypeBuilder<UserSecurity> entity)
    {
        entity.ToTable("AspNetUserSecurity");
        entity.HasKey(s => s.SecurityId);

        entity
            .HasOne(s => s.User)
            .WithOne(u => u.Security)
            .HasForeignKey<UserSecurity>(s => s.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
