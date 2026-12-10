using core.Models.Services.VisaAttestation.ReadModels;
using core.Models.SharedModels;
using Core.SharedModels.Response;
using infra.Repository.Modules.Services.VisaAttestations;
using infra.UserContext;
using MediatR;

namespace services.Modules.services.VisaAttestation.Queries.GetWithPaging;

public class GetVisaAttestationWithPagingHandler(IVisaAttestationRepository _repo, IUserContext userContext)
    : IRequestHandler<GetVisaAttestationWithPagingQuery, PaginatedResult<VisaAttestationPaginatedModel>>
{
    public async Task<PaginatedResult<VisaAttestationPaginatedModel>> Handle(
        GetVisaAttestationWithPagingQuery request,
        CancellationToken cancellationToken
    )
    {
        var isExternal = userContext.RoleNames.Value.Contains(RoleNames.Applicant);

        if (isExternal)
        {
            return await _repo.GetVisaAttestationWithPaging(
                userContext.LinkedAccountId.Value,
                null,
                request.FilterParams,
                request.PagingAndSortingParams,
                cancellationToken
            );
        }
        else
        {
            request.FilterParams.Visible = true;
            return await _repo.GetVisaAttestationWithPaging(
                null,
                userContext.UserId.Value,
                request.FilterParams,
                request.PagingAndSortingParams,
                cancellationToken
            );
        }
    }
}
