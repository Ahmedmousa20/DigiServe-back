using core.Models.Services;
using Core.SharedModels.Response;
using infra.Repository.Modules.Services.ApplicationRequests;
using MediatR;

namespace services.Modules.services.ApplicationInboxRequests.Queries.GetApplicationInboxReports;

public sealed class GetApplicationInboxReportsHandler(IApplicationInboxRequestRepository _repo)
    : IRequestHandler<GetApplicationInboxReportsQuery, PaginatedResult<ApplicationInboxReportModel>>
{
    public async Task<PaginatedResult<ApplicationInboxReportModel>> Handle(
        GetApplicationInboxReportsQuery request,
        CancellationToken cancellationToken
    )
    {
        return await _repo.GetApplicationInboxReportsAsync(request.Filter, request.Paging, cancellationToken);
    }
}
