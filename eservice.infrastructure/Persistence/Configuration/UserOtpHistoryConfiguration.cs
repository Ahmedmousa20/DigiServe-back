using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class UserOtpHistoryConfiguration : IEntityTypeConfiguration<UserOtpHistory>
{
    public void Configure(EntityTypeBuilder<UserOtpHistory> entity)
    {
        entity.ToTable("AspNetUserOtpHistory");
        entity.HasKey(o => o.OtpId);

        entity
            .HasOne(o => o.User)
            .WithMany(u => u.OtpHistories)
            .HasForeignKey(o => o.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
