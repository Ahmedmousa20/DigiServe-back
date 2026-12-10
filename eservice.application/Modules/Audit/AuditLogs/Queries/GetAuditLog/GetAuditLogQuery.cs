using core.Models.Audit;
using MediatR;

namespace services.Modules.Audit.AuditLogs.Queries.GetAuditLog;

public sealed record GetAuditLogQuery(long Id) : IRequest<AuditLogModel>;
