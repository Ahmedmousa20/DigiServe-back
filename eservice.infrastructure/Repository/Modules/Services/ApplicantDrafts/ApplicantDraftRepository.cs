using core.Entities.Services;
using Infrastructure.Persistence.Data;
using Infrastructure.Repository;

namespace infra.Repository.Modules.Services.ApplicantDrafts;

public sealed class ApplicantDraftRepository : GenericRepository<ApplicantDraft>, IApplicantDraftRepository
{
    public ApplicantDraftRepository(ApplicationDBContext context)
        : base(context) { }
}
