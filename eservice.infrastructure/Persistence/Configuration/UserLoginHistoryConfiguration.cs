using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class UserLoginHistoryConfiguration : IEntityTypeConfiguration<UserLoginHistory>
{
    public void Configure(EntityTypeBuilder<UserLoginHistory> entity)
    {
        entity.ToTable("AspNetUserLoginHistory");
        entity.HasKey(l => l.LoginHistoryId);

        entity
            .HasOne(l => l.User)
            .WithMany(u => u.LoginHistories)
            .HasForeignKey(l => l.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
