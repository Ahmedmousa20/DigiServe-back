using core.Entities.Services;
using core.Models.SharedModels;
using infra.Repository.Modules.Authentication.Role;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.RequestActionLogs;
using Infrastructure.Interfaces;
using MediatR;
using services.Notifications;
using services.Utilities;
using static core.Enum.Enum;

namespace services.Modules.services.ApplicationInboxRequests.Events.RequestSubmitted;

internal sealed class ApplicationInboxRequestSubmittedHandler(
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IUserProfileRepository userProfileRepository,
    IRequestActionLogRepository requestActionLogRepository,
    IUnitOfWork unitOfWork,
    IRoleRepository roleRepository,
    INotificationService notificationService
) : INotificationHandler<ApplicationInboxRequestSubmittedEvent>
{
    public async Task Handle(ApplicationInboxRequestSubmittedEvent notification, CancellationToken cancellationToken)
    {
        var applicationInboxRequest = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == notification.RequestNumber,
            cancellationToken
        );
        var applicantUserId = await userProfileRepository.GetUserIdByIdAsync(
            applicationInboxRequest.CreationUserId.Value,
            cancellationToken
        );
        var role = await roleRepository.FindByConditionAsync(x => x.RoleName == RoleNames.Applicant, cancellationToken);

        var model = new ApplicationInboxRequestSubmittedModel
        {
            RequestNumber = applicationInboxRequest.RequestNumber,
            FkStatusId = applicationInboxRequest.FKStatusId,
            FkServiceId = applicationInboxRequest.FKServiceId,
            ActorUserId = applicantUserId.ToLower(),
            ApplicantUserId = applicantUserId.ToLower(),
            Role = notification.Role,
        };
        var log = new RequestActionLog()
        {
            FkEventTypeId = (int)ApplicationInboxEventType.ApplicationInboxRequestSubmittedEvent,
            FkActionTypeId = (int)ApplicationInboxActionType.RequestSubmitted,
            RequestNumber = model.RequestNumber,
            FkApplicantUserId = applicantUserId.ToLower(),
            FkCreationUserId = applicantUserId.ToLower(),
            JsonValue = model.SerializeObject(),
            FkStatusId = applicationInboxRequest.FKStatusId,
            ApplicationNumber = applicationInboxRequest.ApplicationNumber,
            FkProcessId = applicationInboxRequest.ProcessId,
            FKServiceId = applicationInboxRequest.FKServiceId,
            ExternalMessage = notification.ExternalMessage,
            InternalMessage = notification.InternalMessage,
            CreationUserRole = RoleNames.Applicant,
            RoleNameEn = role?.RoleName ?? string.Empty,
            RoleNameAr = role?.RoleNameAr ?? string.Empty,
        };
        await requestActionLogRepository.AddAsync(log, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await notificationService.SendToAllInternalUsers(applicationInboxRequest);
        await notificationService.SendToApplicant(applicationInboxRequest);
    }
}
