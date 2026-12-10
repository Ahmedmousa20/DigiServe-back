using core.Entities.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace infra.Persistence.Configuration;

public class FeedBackQuestionCheckedConfiguration : IEntityTypeConfiguration<FeedBackQuestionChecked>
{
    public void Configure(EntityTypeBuilder<FeedBackQuestionChecked> builder)
    {
        builder
            .HasOne(x => x.FeedBackResult)
            .WithMany(r => r.FeedBackQuestionChecked)
            .HasForeignKey(x => x.FeedBackResultId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
