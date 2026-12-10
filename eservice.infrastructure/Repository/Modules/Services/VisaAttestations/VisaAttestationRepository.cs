using core.Entities.Services.VisaAttestationsRequests;
using Core.FilterParamsModels;
using core.FilterParamsModels.Services.VisaAttestation;
using core.Models.Services.VisaAttestation.ReadModels;
using Core.SharedModels.Response;
using Infrastructure.Persistence.Data;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;
using static core.Enum.Enum;

namespace infra.Repository.Modules.Services.VisaAttestations;

public class VisaAttestationRepository : GenericRepository<VisaAttestationRequest>, IVisaAttestationRepository
{
    public VisaAttestationRepository(ApplicationDBContext context)
        : base(context) { }

    public async Task<PaginatedResult<VisaAttestationPaginatedModel>> GetVisaAttestationWithPaging(
        int? linkedAccountId,
        string? userId,
        VisaAttestationFilterParams filter,
        PagingAndSortingParams paging,
        CancellationToken cancellationToken = default
    )
    {
        var query =
            from visa in context.VisaAttestation
            join inbox in context.ApplicationInboxRequests on visa.RequestNumber equals inbox.RequestNumber
            join parentJoin in context.ApplicationInboxRequests
                on inbox.ParentRequestNumber equals parentJoin.RequestNumber
                into parentGroup
            from parent in parentGroup.DefaultIfEmpty()
            select new
            {
                visa,
                inbox,
                parent,
            };

        if (linkedAccountId.HasValue)
        {
            query = query.Where(x => x.inbox.FkLinkedAccountId == linkedAccountId.Value);
        }
        //else
        //{
        //    query = query.Where(x => x.inbox.FkCurrentAssigneeUserId == userId);
        //}
        if (filter?.ApplicantUnderProcessingStatusIds is not null)
        {
            query = query.Where(x => filter.ApplicantUnderProcessingStatusIds.ToList().Contains(x.inbox.FKStatusId));
        }

        if (!string.IsNullOrEmpty(filter.ApplicationNumber))
        {
            query = query.Where(x =>
                x.inbox.ApplicationNumber != null && x.inbox.ApplicationNumber.Contains(filter.ApplicationNumber)
            );
        }

        if (filter.CreationDateFrom.HasValue)
        {
            query = query.Where(x => x.visa.CreationDate >= filter.CreationDateFrom.Value);
        }

        if (filter.CreationDateTo.HasValue)
        {
            query = query.Where(x => x.visa.CreationDate <= filter.CreationDateTo.Value);
        }

        if (filter.EntityTypeId.HasValue)
        {
            query = query.Where(x => x.inbox.EntityTypeId == filter.EntityTypeId.Value);
        }

        if (filter.FKServiceId.HasValue)
        {
            query = query.Where(x => x.inbox.FKServiceId == filter.FKServiceId.Value);
        }

        if (filter.IssueDateGregorianFrom.HasValue)
        {
            query = query.Where(x => x.inbox.IssueDateGregorian >= filter.IssueDateGregorianFrom.Value);
        }

        if (filter.DueDateGregorianTo.HasValue)
        {
            query = query.Where(x => x.inbox.DueDateGregorian <= filter.DueDateGregorianTo.Value);
        }

        if (filter.FKStatusId.HasValue)
        {
            query = query.Where(x => x.inbox.FKStatusId == filter.FKStatusId.Value);
        }

        if (!string.IsNullOrEmpty(filter.EmployeeUserId))
        {
            query = query.Where(x => x.inbox.EmployeeUserId == filter.EmployeeUserId);
        }

        if (filter.Visible is not null)
        {
            query = query.Where(x => x.inbox.Visible == filter.Visible.Value);
        }

        var totalItems = await query.CountAsync(cancellationToken);

        var skip = (paging.PageNumber - 1) * paging.PageSize;

        var ApplicantUnderProcessingStatusIds = new int[]
        {
            (int)ApplicationStatusEnum.PendingRequestSelection, // 9
            (int)ApplicationStatusEnum.AwaitingResponsibleDecision, // 10
            (int)ApplicationStatusEnum.AwaitingManagerDecision, // 11
            (int)ApplicationStatusEnum.AwaitingGeneralManagerDecision, // 12
            (int)ApplicationStatusEnum.ReturnedAfterCompletingRequirements, // 13
            (int)ApplicationStatusEnum.AwaitingModification, // 14
            (int)ApplicationRequestStatus.AwaitingForPreviewCivilDefense, // 14
        };

        var projectedQuery = query
            .OrderByDescending(x => x.visa.CreationDate) // Default sorting
            .Skip(skip)
            .Take(paging.PageSize)
            .Select(x => new VisaAttestationPaginatedModel
            {
                ApplicationNumber = x.inbox.ApplicationNumber,
                CreationDate = x.visa.CreationDate,
                EntityAr = x.inbox.EntityAr,
                EntityEn = x.inbox.EntityEn,
                ParentApplicationNumber = x.parent != null ? x.parent.ApplicationNumber : null,
                ShortName = x.inbox.ShortName,
                ServiceNameAr = x.inbox.ServiceNameAr,
                ServiceNameEn = x.inbox.ServiceNameEn,
                ParentIssueDateGregorian = x.parent != null ? x.parent.IssueDateGregorian : null,
                StatusNameAr =
                    ApplicantUnderProcessingStatusIds.Any(a => a == x.inbox.FKStatusId) && linkedAccountId != null
                        ? "قيد الدراسة"
                        : x.inbox.StatusNameAr,
                StatusNameEn =
                    ApplicantUnderProcessingStatusIds.Any(a => a == x.inbox.FKStatusId) && linkedAccountId != null
                        ? "Under Processing"
                        : x.inbox.StatusNameEn,
                EmployeeNameAr = x.inbox.EmployeeNameAr,
                EmployeeNameEn = x.inbox.EmployeeNameEn,
                RequestNumber = x.inbox.RequestNumber,
                FkStatusId = x.inbox.FKStatusId,
                FkCurrentAssigneeUserId = x.inbox.FkCurrentAssigneeUserId,
                FkServiceId = x.inbox.FKServiceId,
                Visible = x.inbox.Visible,
            });

        var list = await projectedQuery.ToListAsync(cancellationToken);

        var paginationInfo = new PagingInfo
        {
            CurrentPage = paging.PageNumber,
            PageSize = paging.PageSize,
            TotalItems = totalItems,
        };

        return new PaginatedResult<VisaAttestationPaginatedModel> { List = list, PaginationInfo = paginationInfo };
    }
}
