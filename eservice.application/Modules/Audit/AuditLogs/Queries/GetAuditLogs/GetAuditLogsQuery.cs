using core.FilterParamsModels.Audit;
using Core.FilterParamsModels;
using core.Models.Audit;
using Core.SharedModels.Response;
using MediatR;

namespace services.Modules.Audit.AuditLogs.Queries.GetAuditLogs;

public sealed record GetAuditLogsQuery(PagingAndSortingParams PaginationParams, AuditLogFilterParams FilterParams)
    : IRequest<PaginatedResult<AuditLogModel>>;
