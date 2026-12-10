using core.Entities.Accounts.TrainingCenters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace infra.Persistence.Configuration;

internal sealed class TrainingCenterConfiguration : IEntityTypeConfiguration<TrainingCenter>
{
    public void Configure(EntityTypeBuilder<TrainingCenter> builder) { }
}
