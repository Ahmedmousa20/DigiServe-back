using core.FilterParamsModels.Audit;
using Core.FilterParamsModels;
using core.Models.Audit;
using Core.SharedModels.Response;

namespace infra.Repository.Modules.Audit;

// Read-only on purpose: audit rows are written through IAuditLogService and never changed.
public interface IAuditLogRepository
{
    Task<PaginatedResult<AuditLogModel>> GetAuditLogsAsync(
        PagingAndSortingParams paginationParams,
        AuditLogFilterParams filterParams,
        CancellationToken cancellationToken = default
    );

    Task<AuditLogModel?> GetAuditLogAsync(long id, CancellationToken cancellationToken = default);
}
