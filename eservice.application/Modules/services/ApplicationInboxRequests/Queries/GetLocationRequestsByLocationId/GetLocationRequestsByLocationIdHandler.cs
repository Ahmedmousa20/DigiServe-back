using core.Models.services;
using Core.SharedModels.Response;
using infra.Repository.Modules.Services.ApplicationRequests;
using MediatR;

namespace services.Modules.services.ApplicationInboxRequests.Queries.GetLocationRequestsByLocationId;

internal sealed class GetLocationRequestsByLocationIdHandler(IApplicationInboxRequestRepository applicationInboxRequestRepository)
    : IRequestHandler<GetLocationRequestsByLocationIdQuery, PaginatedResult<LocationRequestModel>>
{
    public Task<PaginatedResult<LocationRequestModel>> Handle(
        GetLocationRequestsByLocationIdQuery request,
        CancellationToken cancellationToken
    ) =>
        applicationInboxRequestRepository.GetLocationRequestsAsync(
            request.LocationId,
            request.Filter,
            request.Paging,
            cancellationToken
        );
}
