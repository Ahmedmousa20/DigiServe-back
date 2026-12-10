using core.Entities.Services;
using Core.FilterParamsModels;
using core.FilterParamsModels.Services.RequestActionLogs;
using Core.SharedModels.Response;
using Infrastructure.Interfaces;

namespace infra.Repository.Modules.Services.RequestActionLogs;

public interface IRequestActionLogRepository : IGenericRepository<RequestActionLog>
{
    Task<PaginatedResult<RequestActionLog>> GetRequestLogsAsync(
        PagingAndSortingParams paginationParams,
        RequestActionLogFilterParams filterParams,
        CancellationToken cancellationToken = default
    );

    Task<object> GetLastLogByRequestNumber(string requestNumber, CancellationToken cancellationToken);

    Task<List<RequestActionLog>> GetLogsByRequestNumberAsync(
        string requestNumber,
        bool external,
        CancellationToken cancellationToken = default
    );
}
