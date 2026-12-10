using Core.FilterParamsModels;
using core.FilterParamsModels.EventReport;
using core.Models.Services;
using Core.SharedModels.Response;
using MediatR;

namespace services.Modules.services.ApplicationInboxRequests.Queries.GetApplicationInboxReports;

public class GetApplicationInboxReportsQuery : IRequest<PaginatedResult<ApplicationInboxReportModel>>
{
    public EventReportFilterParams Filter { get; }
    public PagingAndSortingParams Paging { get; }

    public GetApplicationInboxReportsQuery(EventReportFilterParams filter, PagingAndSortingParams paging)
    {
        Filter = filter;
        Paging = paging;
    }
}
