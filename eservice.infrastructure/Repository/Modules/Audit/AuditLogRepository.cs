using core.Entities.Audit;
using core.Extensions;
using core.FilterParamsModels.Audit;
using Core.FilterParamsModels;
using core.Models.Audit;
using Core.SharedModels.Response;
using infra.Utilities;
using Infrastructure.Persistence.Data;
using Microsoft.EntityFrameworkCore;

namespace infra.Repository.Modules.Audit;

public sealed class AuditLogRepository(ApplicationDBContext context) : IAuditLogRepository
{
    public async Task<PaginatedResult<AuditLogModel>> GetAuditLogsAsync(
        PagingAndSortingParams paginationParams,
        AuditLogFilterParams filterParams,
        CancellationToken cancellationToken = default
    )
    {
        var query = context.AuditLogs.AsNoTracking();

        if (filterParams.EntityType.HasValue())
            query = query.Where(x => x.EntityType == filterParams.EntityType);

        if (filterParams.EntityId.HasValue())
            query = query.Where(x => x.EntityId == filterParams.EntityId);

        if (filterParams.Action.HasValue())
            query = query.Where(x => x.Action == filterParams.Action);

        if (filterParams.Module.HasValue())
            query = query.Where(x => x.Module == filterParams.Module);

        if (filterParams.ReferenceNumber.HasValue())
            query = query.Where(x => x.ReferenceNumber == filterParams.ReferenceNumber);

        if (filterParams.ActorProfileId.HasValue)
            query = query.Where(x => x.ActorProfileId == filterParams.ActorProfileId.Value);

        if (filterParams.ActorUserId.HasValue())
            query = query.Where(x => x.ActorUserId == filterParams.ActorUserId);

        if (filterParams.FromDate.HasValue)
        {
            var from = filterParams.FromDate.Value.Date;
            query = query.Where(x => x.OccurredAtUtc >= from);
        }

        if (filterParams.ToDate.HasValue)
        {
            var to = filterParams.ToDate.Value.Date.AddDays(1);
            query = query.Where(x => x.OccurredAtUtc < to);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var result = await ToModel(
                query
                    .OrderByDescending(x => x.Id)
                    .Paginate(paginationParams.PageNumber, paginationParams.PageSize)
            )
            .ToListAsync(cancellationToken);

        return new PaginatedResult<AuditLogModel>()
        {
            List = result,
            PaginationInfo = new PagingInfo()
            {
                CurrentPage = paginationParams.PageNumber,
                PageSize = paginationParams.PageSize,
                TotalItems = totalCount,
            },
        };
    }

    public async Task<AuditLogModel?> GetAuditLogAsync(long id, CancellationToken cancellationToken = default) =>
        await ToModel(context.AuditLogs.AsNoTracking().Where(x => x.Id == id)).FirstOrDefaultAsync(cancellationToken);

    private static IQueryable<AuditLogModel> ToModel(IQueryable<AuditLog> query) =>
        query.Select(x => new AuditLogModel
        {
            Id = x.Id,
            EntityType = x.EntityType,
            EntityId = x.EntityId,
            Action = x.Action,
            Module = x.Module,
            ReferenceNumber = x.ReferenceNumber,
            BeforeJson = x.BeforeJson,
            AfterJson = x.AfterJson,
            ChangedFields = x.ChangedFields,
            AttachmentDocId = x.AttachmentDocId,
            Notes = x.Notes,
            ActorProfileId = x.ActorProfileId,
            ActorUserId = x.ActorUserId,
            ActorNameAr = x.ActorNameAr,
            ActorNameEn = x.ActorNameEn,
            ActorRoles = x.ActorRoles,
            ActorIp = x.ActorIp,
            OccurredAtUtc = x.OccurredAtUtc,
        });
}
