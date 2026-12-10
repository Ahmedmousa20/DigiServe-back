using core.Entities.Services;
using infra.Repository.Modules.Authentication.Role;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.RequestActionLogs;
using Infrastructure.Interfaces;
using MediatR;
using services.Modules.services.ApplicationInboxRequests.Events.RequsetPicked;
using services.Notifications;
using services.Utilities;
using static core.Enum.Enum;

namespace services.Modules.services.ApplicationInboxRequests.Events.RequestSubmitted;

internal sealed class ApplicationInboxRequestPickedHandler(
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IUserProfileRepository userProfileRepository,
    IRequestActionLogRepository requestActionLogRepository,
    IUnitOfWork unitOfWork,
    IRoleRepository roleRepository,
    INotificationService notificationService
) : INotificationHandler<ApplicationInboxRequestPickedEvent>
{
    public async Task Handle(ApplicationInboxRequestPickedEvent notification, CancellationToken cancellationToken)
    {
        var applicationInboxRequest = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == notification.RequestNumber,
            cancellationToken
        );
        var applicantUserId = await userProfileRepository.GetUserIdByIdAsync(
            applicationInboxRequest.CreationUserId.Value,
            cancellationToken
        );
        var role = await roleRepository.FindByConditionAsync(x => x.RoleName == notification.Role, cancellationToken);

        var model = new ApplicationInboxRequestSubmittedModel
        {
            RequestNumber = applicationInboxRequest.RequestNumber,
            FkStatusId = applicationInboxRequest.FKStatusId,
            FkServiceId = applicationInboxRequest.FKServiceId,
            ActorUserId = notification.ActorUserId.ToLower(),
            ApplicantUserId = notification.ApplicantUserId.ToLower(),
            ExternalMessage = notification.ExternalMessage,
            InternalMessage = notification.InternalMessage,
            Role = notification.Role,
        };
        var log = new RequestActionLog()
        {
            FkEventTypeId = (int)ApplicationInboxEventType.ApplicationInboxRequestPickedEvent,
            FkActionTypeId = (int)ApplicationInboxActionType.RequestPicked,
            RequestNumber = model.RequestNumber,
            FkApplicantUserId = applicantUserId.ToLower(),
            FkCreationUserId = notification.ActorUserId.ToLower(),
            JsonValue = model.SerializeObject(),
            FkStatusId = applicationInboxRequest.FKStatusId,
            ApplicationNumber = applicationInboxRequest.ApplicationNumber,
            CreationUserRole = notification.Role,
            FkProcessId = applicationInboxRequest.ProcessId,
            FKServiceId = applicationInboxRequest.FKServiceId,
            ExternalMessage = notification.ExternalMessage,
            InternalMessage = notification.InternalMessage,
            RoleNameEn = role?.RoleName ?? string.Empty,
            RoleNameAr = role?.RoleNameAr ?? string.Empty,
        };
        await requestActionLogRepository.AddAsync(log, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        if (applicationInboxRequest.FkCurrentAssigneeUserId is not null)
        {
            var assigneeProfile = await userProfileRepository.GetByFilterAsync(p =>
                p.FkUserId == applicationInboxRequest.FkCurrentAssigneeUserId
            );
            if (assigneeProfile is not null)
                await notificationService.SendToInternalUser(applicationInboxRequest, assigneeProfile.Id);
        }
        else
        {
            switch ((ApplicationRequestStatus)applicationInboxRequest.FKStatusId)
            {
                case ApplicationRequestStatus.AwaitingGeneralManagerDecision:
                    if (applicationInboxRequest.GeneralManagerUserId is null)
                        await notificationService.SendToLicenseGeneralManagers(applicationInboxRequest);
                    break;
                case ApplicationRequestStatus.AwaitingLicensingManagerDecision:
                    if (applicationInboxRequest.ManagerLicenceUserId is null)
                    {
                        await notificationService.SendToLicenseManagers(applicationInboxRequest);
                        await notificationService.SendToLicenseGeneralManagers(applicationInboxRequest);
                    }
                    break;
                case ApplicationRequestStatus.AwaitingLicenseEmployeeDecision:
                    if (applicationInboxRequest.EmployeeUserId is null)
                        await notificationService.SendToAllInternalUsers(applicationInboxRequest);
                    break;
            }
        }
    }
}
