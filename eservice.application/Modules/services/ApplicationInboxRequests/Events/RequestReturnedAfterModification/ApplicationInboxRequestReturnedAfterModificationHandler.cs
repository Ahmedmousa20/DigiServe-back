using core.Entities.Services;
using infra.Repository.Modules.Authentication.Role;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.RequestActionLogs;
using Infrastructure.Interfaces;
using MediatR;
using services.Modules.services.ApplicationInboxRequests.Events.RequestApproved;
using services.Notifications;
using services.Utilities;
using static core.Enum.Enum;

namespace services.Modules.services.ApplicationInboxRequests.Events.RequestReturnedAfterModification;

internal sealed class ApplicationInboxRequestReturnedAfterModificationHandler(
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IUserProfileRepository userProfileRepository,
    IRequestActionLogRepository requestActionLogRepository,
    IUnitOfWork unitOfWork,
    IRoleRepository roleRepository,
    INotificationService notificationService
) : INotificationHandler<ApplicationInboxRequestReturnedAfterModificationEvent>
{
    public async Task Handle(
        ApplicationInboxRequestReturnedAfterModificationEvent notification,
        CancellationToken cancellationToken
    )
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
        var model = new ApplicationInboxRequestApprovedModel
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
            FkEventTypeId = (int)ApplicationInboxEventType.ApplicantionInboxRequestReturnedAfterModificationEvent,
            FkActionTypeId = (int)ApplicationInboxActionType.RequestReturnedAfterModification,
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
        // On Approve, Flowable follows this callback with the normal approve callback, which logs the decision
        // itself; logging here too shows the same approval twice. A pick (handing the request on) still logs here.
        if (notification.Decision != Decision.Approve)
        {
            await requestActionLogRepository.AddAsync(log, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
        var generalManagerProfile = await userProfileRepository.GetByFilterAsync(p =>
            p.FkUserId == applicationInboxRequest.GeneralManagerUserId
        );
        if (generalManagerProfile is not null)
            await notificationService.SendToInternalUser(applicationInboxRequest, generalManagerProfile.Id);
    }
}
