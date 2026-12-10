using core.Entities.Services;
using core.Extensions;
using core.FilterParamsModels.Services.RequestActionLogs;
using core.Models.Services.RequestActionLogs;
using Core.Entities.Admin.Setting;
using Core.FilterParamsModels;
using Core.SharedModels.Response;
using infra.Utilities;
using Infrastructure.Persistence.Data;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;
using static core.Enum.Enum;

namespace infra.Repository.Modules.Services.RequestActionLogs;

public sealed class RequestActionLogRepository : GenericRepository<RequestActionLog>, IRequestActionLogRepository
{
    public RequestActionLogRepository(ApplicationDBContext context)
        : base(context) { }

    public async Task<PaginatedResult<RequestActionLog>> GetRequestLogsAsync(
        PagingAndSortingParams paginationParams,
        RequestActionLogFilterParams filterParams,
        CancellationToken cancellationToken = default
    )
    {
        var query = context.RequestActionLogs.AsNoTracking().OrderByDescending(x => x.Id).AsQueryable();

        if (filterParams.RequestNumber.HasValue())
            query = query.Where(x => x.RequestNumber == filterParams.RequestNumber);

        if (filterParams.ApplicationNumber.HasValue())
            query = query.Where(x => x.ApplicationNumber == filterParams.ApplicationNumber);

        if (filterParams.FromDate.HasValue)
            query = query.Where(x => x.CreationDate.Date == filterParams.FromDate.Value.Date);

        //if (filterParams.ToDate.HasValue)
        //    query = query.Where(x => x.CreationDate.Date == filterParams.ToDate.Value.Date);

        if (filterParams.FkStatusId.HasValue)
            query = query.Where(x => x.FkStatusId == filterParams.FkStatusId.Value);

        var totalCount = await query.CountAsync(cancellationToken);

        var result = await query
            .Paginate(paginationParams.PageNumber, paginationParams.PageSize)
            .Include(x => x.Status)
            .Include(x => x.EventType)
            .Include(x => x.ActionType)
            .Include(x => x.Process)
            .ToListAsync(cancellationToken);

        return new PaginatedResult<RequestActionLog>()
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

    public async Task<object> GetLastLogByRequestNumber(string requestNumber, CancellationToken cancellationToken)
    {
        var Empslog = await context
            .RequestActionLogs.Where(x =>
                x.RequestNumber == requestNumber
                && x.CreationUserRole != ApplicationRoleNames.Applicant
                && (
                    x.FkActionTypeId == (int)ApplicationInboxActionType.RequestRejected
                    || x.FkActionTypeId == (int)ApplicationInboxActionType.RequestCanceled
                    || x.FkActionTypeId == (int)ApplicationInboxActionType.RequestApproved
                    || x.FkActionTypeId == (int)ApplicationInboxActionType.RequestReturnedToApplicant
                    || x.FkActionTypeId == (int)ApplicationInboxActionType.RequestReturnedForModification
                    || x.FkActionTypeId == (int)ApplicationInboxActionType.RequestBasicApprovedViaEmployeeOrLicenseManager
                    || x.FkActionTypeId == (int)ApplicationInboxActionType.RequestReturnedAfterModification
                    || x.FkActionTypeId == (int)ApplicationInboxActionType.RequestApprovedAndPendingForInvoicePayment
                    || x.FkActionTypeId == (int)ApplicationInboxActionType.RequestAwaitingForReAttachCivilDefense
                )
            )
            .Include(x => x.CreationUser)
            .ThenInclude(x => x.Profile)
            .Include(x => x.Status)
            .OrderByDescending(x => x.CreationDate)
            .Select(x => new RequestActionLogModel
            {
                ExternalMessage = x.ExternalMessage,
                InternalMessage = x.InternalMessage,
                ActorFullNameAr = x.CreationUser.Profile.FullNameAr,
                ActorFullNameEn = x.CreationUser.Profile.FullNameEn,
                CreationDate = x.CreationDate,
                Status = new Core.Models.Admin.Lookup.StatusModel { Name = x.Status.Name, NameAr = x.Status.NameAr },
            })
            .FirstOrDefaultAsync(cancellationToken);

        var applicantLog = await context
            .RequestActionLogs.Where(x =>
                x.RequestNumber == requestNumber
                && x.CreationUserRole == ApplicationRoleNames.Applicant
                && (
                    x.FkActionTypeId == (int)ApplicationInboxActionType.RequestResubmitted
                    || x.FkActionTypeId == (int)ApplicationInboxActionType.RequestSubmitted
                )
            )
            .Include(x => x.CreationUser)
            .ThenInclude(x => x.Profile)
            .Include(x => x.Status)
            .OrderByDescending(x => x.CreationDate)
            .Select(x => new RequestActionLogModel
            {
                ExternalMessage = x.ExternalMessage,
                InternalMessage = x.InternalMessage,
                ActorFullNameAr = x.CreationUser.Profile.FullNameAr,
                ActorFullNameEn = x.CreationUser.Profile.FullNameEn,
                CreationDate = x.CreationDate,
                Status = new Core.Models.Admin.Lookup.StatusModel { Name = x.Status.Name, NameAr = x.Status.NameAr },
            })
            .FirstOrDefaultAsync(cancellationToken);

        return new { employeesLastlog = Empslog, applicantLastLog = applicantLog };
    }

    public async Task<List<RequestActionLog>> GetLogsByRequestNumberAsync(
        string requestNumber,
        bool external,
        CancellationToken cancellationToken = default
    )
    {
        var logs = await context
            .RequestActionLogs.Where(x => x.RequestNumber == requestNumber)
            .Include(x => x.CreationUser)
            .ThenInclude(u => u.Profile)
            .Include(x => x.ActionType)
            .Include(x => x.EventType)
            .Include(x => x.Status)
            .OrderByDescending(x => x.CreationDate)
            .ToListAsync(cancellationToken);

        if (!external)
            return logs;

        var externlStatus = new List<ApplicationRequestStatus>()
        {
            ApplicationRequestStatus.AwaitingForApplicantEditAfterReturn,
            ApplicationRequestStatus.LicenseIssued,
            ApplicationRequestStatus.PendingInvoicePayment,
            ApplicationRequestStatus.CanceledRequest,
            ApplicationRequestStatus.RequestRejected,
            ApplicationRequestStatus.PendingCompletionOfRequirements,
            ApplicationRequestStatus.PendingRequestSelection,
            ApplicationRequestStatus.AwaitingForAttachCivilDefense,
            ApplicationRequestStatus.AwaitingForReAttachCivilDefense,
            ApplicationRequestStatus.Certified,
        };

        var hasAwaitingForAttachCivilDefenseLog = logs.Any(x =>
            x.FkStatusId == (int)ApplicationRequestStatus.AwaitingForAttachCivilDefense
        );

        logs.RemoveAll(x =>
            (
                !externlStatus.Contains((ApplicationRequestStatus)x.FkStatusId)
                && x.FkActionTypeId != (int)ApplicationInboxActionType.RequestSubmitted
                && x.FkActionTypeId != (int)ApplicationInboxActionType.RequestResubmitted
            )
            || (
                x.FkActionTypeId == (int)ApplicationInboxActionType.RequestApproved
                && x.FkProcessId == (int)RequestProcessType.New
                && x.FkStatusId == (int)ApplicationRequestStatus.LicenseIssued
                && !hasAwaitingForAttachCivilDefenseLog
            )
            || x.FkActionTypeId == (int)ApplicationInboxActionType.RequestAssignedToEmployee
        );

        var underProcessingStatus = await context.Status.FindAsync(
            (int)ApplicationRequestStatus.UnderProcessing,
            cancellationToken
        );

        if (logs.Count == 0)
        {
            logs.Add(
                new RequestActionLog
                {
                    ActionType = new EnumValue
                    {
                        NameAr = "تم تقديم الطلب بنجاح",
                        Name = "Your request has been submitted successfully",
                    },
                    CreationUser = new Core.Models.Auth.ApplicationUser
                    {
                        Profile = new Core.Entities.Auth.UserProfile
                        {
                            FullNameAr = "مقدم الطلب",
                            FullNameEn = "Applicant",
                        },
                    },
                    FkStatusId = (int)underProcessingStatus?.Id,
                    Status = underProcessingStatus,
                }
            );
        }
        else
        {
            logs.ForEach(externalLog =>
            {
                if (
                    externalLog.FkActionTypeId == (int)ApplicationInboxActionType.RequestApproved
                    && externalLog.FkProcessId == (int)RequestProcessType.New
                    && externalLog.FkStatusId == (int)ApplicationRequestStatus.LicenseIssued
                    && hasAwaitingForAttachCivilDefenseLog
                )
                {
                    externalLog.ActionType = new EnumValue
                    {
                        NameAr = "تم ارفاق موافقة الدفاع المدني أو شهادة السلامة والوقاية من الحريق",
                        Name = "The Civil Defense approval or fire safety and prevention certificate has been attached",
                    };
                }
                if (externalLog.FkStatusId == (int)ApplicationRequestStatus.PendingRequestSelection)
                {
                    // The resubmit log (after completing requirements) shares this status with the
                    // initial submission; keep its own action title instead of masking it.
                    if (externalLog.FkActionTypeId != (int)ApplicationInboxActionType.RequestResubmitted)
                    {
                        externalLog.ActionType = new EnumValue
                        {
                            NameAr = "تم تقديم الطلب بنجاح",
                            Name = "Your request has been submitted successfully",
                        };
                    }
                    externalLog.FkStatusId = underProcessingStatus?.Id ?? externalLog.FkStatusId;
                    externalLog.Status = underProcessingStatus;
                }
                if (!externlStatus.Contains((ApplicationRequestStatus)externalLog.FkStatusId))
                {
                    externalLog.FkStatusId = underProcessingStatus?.Id ?? externalLog.FkStatusId;
                    externalLog.Status = underProcessingStatus;
                }
            });
        }

        return logs;
    }
}
