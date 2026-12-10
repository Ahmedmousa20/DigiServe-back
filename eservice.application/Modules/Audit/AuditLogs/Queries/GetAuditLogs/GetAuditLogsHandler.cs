using core.Models.Audit;
using Core.SharedModels.Response;
using infra.Repository.Modules.Audit;
using MediatR;

namespace services.Modules.Audit.AuditLogs.Queries.GetAuditLogs;

internal sealed class GetAuditLogsHandler(IAuditLogRepository auditLogRepository)
    : IRequestHandler<GetAuditLogsQuery, PaginatedResult<AuditLogModel>>
{
    public Task<PaginatedResult<AuditLogModel>> Handle(
        GetAuditLogsQuery request,
        CancellationToken cancellationToken
    ) => auditLogRepository.GetAuditLogsAsync(request.PaginationParams, request.FilterParams, cancellationToken);
}
