using core.Entities.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace infra.Persistence.Configuration;

internal sealed class ApplicantDraftConfiguration : IEntityTypeConfiguration<ApplicantDraft>
{
    public void Configure(EntityTypeBuilder<ApplicantDraft> builder) { }
}
