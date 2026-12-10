using Core.Exceptions;
using core.Models.Audit;
using infra.Repository.Modules.Audit;
using MediatR;
using Services.Error;

namespace services.Modules.Audit.AuditLogs.Queries.GetAuditLog;

internal sealed class GetAuditLogHandler(IAuditLogRepository auditLogRepository)
    : IRequestHandler<GetAuditLogQuery, AuditLogModel>
{
    public async Task<AuditLogModel> Handle(GetAuditLogQuery request, CancellationToken cancellationToken) =>
        await auditLogRepository.GetAuditLogAsync(request.Id, cancellationToken)
        ?? throw new NotFoundException(ErrorMessages.NotFound);
}
