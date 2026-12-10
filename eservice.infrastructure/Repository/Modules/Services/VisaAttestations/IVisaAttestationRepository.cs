using core.Entities.Services.VisaAttestationsRequests;
using Core.FilterParamsModels;
using core.FilterParamsModels.Services.VisaAttestation;
using core.Models.Services.VisaAttestation.ReadModels;
using Core.SharedModels.Response;
using Infrastructure.Interfaces;

namespace infra.Repository.Modules.Services.VisaAttestations;

public interface IVisaAttestationRepository : IGenericRepository<VisaAttestationRequest>
{
    Task<PaginatedResult<VisaAttestationPaginatedModel>> GetVisaAttestationWithPaging(
        int? linkedAccountId,
        string? userId,
        VisaAttestationFilterParams filter,
        PagingAndSortingParams paging,
        CancellationToken cancellationToken = default
    );
}
