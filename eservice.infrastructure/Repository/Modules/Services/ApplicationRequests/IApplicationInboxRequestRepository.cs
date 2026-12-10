using core.Entities.services;
using Core.FilterParamsModels;
using core.FilterParamsModels.EventReport;
using core.FilterParamsModels.services;
using core.Models.services;
using core.Models.Services;
using Core.SharedModels.Response;
using Infrastructure.Interfaces;

namespace infra.Repository.Modules.Services.ApplicationRequests;

public interface IApplicationInboxRequestRepository : IGenericRepository<ApplicationInboxRequest>
{
    Task<(int DecisionLogCount, int MyTasksCount, int finalRequestsCount)> GetByStatisticsIdsAsync(
        IEnumerable<int> myTasksStatusIds,
        IEnumerable<int> decisionLogStatusIds,
        IEnumerable<int> finalRequestsStatusIds,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// سجل الطلبات الخاص بالمقر - يجلب الطلبات المرتبطة بالمقر مع التصفية والترتيب والترقيم
    /// </summary>
    Task<PaginatedResult<LocationRequestModel>> GetLocationRequestsAsync(
        int locationId,
        LocationRequestsFilterParams filter,
        PagingAndSortingParams paging,
        CancellationToken cancellationToken = default
    );

    Task<PaginatedResult<ApplicantInboxRequestModel>> GetApplicantInboxWithStatusAsync(
        int? profileId,
        ApplicantInboxFilterParams filter,
        PagingAndSortingParams paging,
        CancellationToken cancellationToken = default
    );

    Task<string> GetProcessInstanceByRequestNumberAsync(
        string requestNumber,
        CancellationToken cancellationToken = default
    );

    Task<bool> IsRequestHasAssigneeAsync(string requestNumber, CancellationToken cancellationToken = default);
    Task<PaginatedResult<ApplicationInboxReportModel>> GetApplicationInboxReportsAsync(
        EventReportFilterParams filter,
        PagingAndSortingParams paging,
        CancellationToken cancellationToken = default
    );

    Task<ApplicationInboxRequest> GetServiceIdByRequestNumberAsync(
        string requestNumber,
        CancellationToken cancellationToken = default
    );
}
