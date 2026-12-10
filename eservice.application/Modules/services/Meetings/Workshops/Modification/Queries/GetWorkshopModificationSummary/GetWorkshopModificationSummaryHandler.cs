using AutoMapper;
using core.Models.Services.Meetings.Workshops.Modification.ReadModels;
using core.Models.Services.RequestActionLogs;
using core.Models.SharedModels;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.Meetings.Workshops.Modification;
using infra.Repository.Modules.Services.RequestActionLogs;
using infra.UserContext;
using MediatR;
using Microsoft.EntityFrameworkCore;
using services.Modules.services.Shared.ApplicationRequestShared;
using static core.Enum.Enum;

namespace services.Modules.services.Meetings.Workshops.Modification.Queries.GetWorkshopModificationSummary;

internal sealed class GetWorkshopModificationSummaryHandler(
    IWorkshopModificationRepository _workshopModificationRepository,
    IRequestActionLogRepository requestActionLogRepository,
    IUserContext userContext,
    IWorkshopModificationRepository workshopModificationRepository,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IMapper mapper,
    IApplicationRequestSharedService applicationRequestSharedService
) : IRequestHandler<GetWorkshopModificationSummaryQuery, WorkshopModificationSummaryReadModel?>
{
    public async Task<WorkshopModificationSummaryReadModel?> Handle(
        GetWorkshopModificationSummaryQuery request,
        CancellationToken cancellationToken
    )
    {
        var workshopModification = await workshopModificationRepository.GetByRequestNumberForPreviewAsync(
            request.requestNumber,
            cancellationToken
        );

        var applicationInbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == workshopModification.RequestNumber,
            cancellationToken
        );

        var summary = await _workshopModificationRepository.GetWorkshopModificationSummaryAsync(
            request.requestNumber,
            cancellationToken
        );

        var roleNames = userContext.RoleIds.Exist ? userContext.RoleIds.Value.ToList() : new List<string>();

        var isInternalUser = RoleNames.RoleRank.Select(x => x.Key).Intersect(roleNames).Any();

        var shouldForceUnderProcessing = false;
        if (applicationInbox != null)
        {
            var inboxStatus = (ApplicationRequestStatus)applicationInbox.FKStatusId;

            shouldForceUnderProcessing =
                inboxStatus == ApplicationRequestStatus.AwaitingGeneralManagerDecision
                || inboxStatus == ApplicationRequestStatus.AwaitingLicensingManagerDecision
                || inboxStatus == ApplicationRequestStatus.AwaitingLicenseEmployeeDecision
                || inboxStatus == ApplicationRequestStatus.PendingRequestSelection
                || inboxStatus == ApplicationRequestStatus.ReturnedForModificationToManager
                || inboxStatus == ApplicationRequestStatus.AwaitingForPreviewCivilDefense
                || inboxStatus == ApplicationRequestStatus.ReturnedAfterModification
                || inboxStatus == ApplicationRequestStatus.ReturnedForModification;
        }

        if (applicationInbox != null && !isInternalUser && shouldForceUnderProcessing)
        {
            applicationInbox.FKStatusId = (int)ApplicationRequestStatus.UnderProcessing;
            applicationInbox.StatusNameAr = "قيد الدراسة";
            applicationInbox.StatusNameEn = "Under Processing";
        }

        var logs = await requestActionLogRepository.GetLogsByRequestNumberAsync(
            request.requestNumber,
            userContext.RoleNames.Value.Contains(RoleNames.Applicant),
            cancellationToken
        );

        summary.RequestActionLogs = mapper.Map<List<RequestActionLogModel>>(logs);

        var entityName = await applicationRequestSharedService.GetEntityNameByTypeAsync(
            applicationInbox.EntityTypeId,
            (int)applicationInbox.FkLinkedAccountId,
            cancellationToken
        );

        summary.Modification.EntityNameAr = entityName.NameAr;
        summary.Modification.EntityNameEn = entityName.NameEn;
        return summary;
    }
}
