using Microsoft.EntityFrameworkCore;

namespace infra.Persistence.Configuration;

public static class ModelBuilderExtensions
{
    public static void ApplyCustomRelationships(this ModelBuilder modelBuilder)
    {
        //modelBuilder.Entity<FeedBackQuestionChecked>()
        //    .HasOne(f => f.FeedBackResult)
        //    .WithMany()
        //    .HasForeignKey(f => f.FkFeedBackResultId)
        //    .OnDelete(DeleteBehavior.Restrict);

        //modelBuilder.Entity<FeedBackQuestionChecked>()
        //    .HasOne(f => f.Question)
        //    .WithMany()
        //    .HasForeignKey(f => f.QuestionId)
        //    .OnDelete(DeleteBehavior.Restrict); // أو .NoAction
    }
}
