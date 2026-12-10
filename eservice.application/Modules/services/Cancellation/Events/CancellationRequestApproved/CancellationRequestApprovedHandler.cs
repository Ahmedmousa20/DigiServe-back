using core.Entities.services;
using core.Entities.Services;
using infra.Repository.Modules.Authentication.Role;
using infra.Repository.Modules.Lookup;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.Meetings.Cancellation;
using infra.Repository.Modules.Services.RequestActionLogs;
using Infrastructure.Interfaces;
using MediatR;
using Services.Logging;
using services.Modules.Portal.Events;
using services.Modules.services.ApplicationInboxRequests.Events.RequsetPicked;
using services.Notifications;
using services.Utilities;
using static core.Enum.Enum;

namespace services.Modules.services.Cancellation.Events.CancellationRequestApproved;

internal sealed class CancellationRequestApprovedHandler(
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IUnitOfWork unitOfWork,
    ICancellationRepository cancellationRepository,
    IRequestActionLogRepository requestActionLogRepository,
    IStatusRepository statusRepository,
    IRoleRepository roleRepository,
    INotificationService notificationService,
    IGenericRepository<ServicesCalender> servicesCalenderRepository,
    IPortalEventService portalEventService,
    IExceptionLoggingService exceptionLoggingService
) : INotificationHandler<CancellationRequestApprovedEvent>
{
    public async Task Handle(CancellationRequestApprovedEvent notification, CancellationToken cancellationToken)
    {
        var cancellationRequest = await cancellationRepository.FindByConditionAsync(
            x => x.RequestNumber == notification.RequestNumber,
            cancellationToken
        );
        ApplicationInboxRequest? cancellationINbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == cancellationRequest.RequestNumber,
            cancellationToken
        );
        var role = await roleRepository.FindByConditionAsync(x => x.RoleName == notification.Role, cancellationToken);
        var parentRequestInbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == cancellationRequest.ParentRequestNumber,
            cancellationToken
        );
        var status = await statusRepository.GetByIdAsync(
            (int)ApplicationRequestStatus.CanceledRequest,
            cancellationToken
        );
        parentRequestInbox.FKStatusId = status.Id;
        parentRequestInbox.StatusNameAr = status.Name;
        parentRequestInbox.StatusNameEn = status.NameAr;

        var model = new ApplicationInboxRequestPickedModel
        {
            FkServiceId = parentRequestInbox.FKServiceId,
            RequestNumber = notification.RequestNumber,
            FkStatusId = parentRequestInbox.FKStatusId,
        };
        var log = new RequestActionLog()
        {
            RequestNumber = notification.RequestNumber,
            FkActionTypeId = (int)ApplicationInboxActionType.RequestCanceled,
            FkEventTypeId = (int)ApplicationInboxEventType.CancellationRequestApprovedEvent,
            CreationUserRole = notification.Role,
            FkApplicantUserId = notification.ApplicantUserId,
            FkCreationUserId = notification.ActorUserId,
            JsonValue = model.SerializeObject(),
            FkStatusId = cancellationINbox.FKStatusId,
            ApplicationNumber = cancellationINbox.ApplicationNumber,
            FKServiceId = cancellationINbox.FKServiceId,
            FkProcessId = cancellationINbox.ProcessId,
            RoleNameEn = role.RoleName,
            RoleNameAr = role.RoleNameAr,
        };
        applicationInboxRequestRepository.Update(parentRequestInbox);
        await requestActionLogRepository.AddAsync(log, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await RemoveFromPortalAsync(parentRequestInbox.RequestNumber, cancellationToken);
        await notificationService.SendToApplicant(parentRequestInbox);
    }

    private async Task RemoveFromPortalAsync(string parentRequestNumber, CancellationToken cancellationToken)
    {
        try
        {
            // Only requests with calendar documents were ever published to the portal.
            if (
                !await servicesCalenderRepository.AnyAsync(
                    x => x.RequestNumber == parentRequestNumber,
                    cancellationToken
                )
            )
                return;

            await portalEventService.RemoveRequestAsync(parentRequestNumber, cancellationToken);
        }
        catch (Exception exception)
        {
            await PortalEventLog.WriteAsync(
                "CANCELLATION APPROVED - EVENT REMOVAL FROM PORTAL FAILED",
                parentRequestNumber,
                exception.ToString()
            );

            await exceptionLoggingService.LogExceptionAsync(
                exception,
                $"{nameof(CancellationRequestApprovedHandler)}/{parentRequestNumber}"
            );
        }
    }
}
