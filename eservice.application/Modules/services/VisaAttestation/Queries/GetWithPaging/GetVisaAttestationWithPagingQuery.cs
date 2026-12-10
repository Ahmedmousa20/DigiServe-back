using core.FilterParamsModels.Services.VisaAttestation;
using core.Models.Services.VisaAttestation.ReadModels;
using Core.SharedModels.Response;
using MediatR;

namespace services.Modules.services.VisaAttestation.Queries.GetWithPaging;

public class GetVisaAttestationWithPagingQuery(
    Core.FilterParamsModels.PagingAndSortingParams pagingAndSortingParams,
    VisaAttestationFilterParams filterParams
) : IRequest<PaginatedResult<VisaAttestationPaginatedModel>>
{
    public Core.FilterParamsModels.PagingAndSortingParams PagingAndSortingParams { get; set; } = pagingAndSortingParams;
    public VisaAttestationFilterParams FilterParams { get; set; } = filterParams;
}
