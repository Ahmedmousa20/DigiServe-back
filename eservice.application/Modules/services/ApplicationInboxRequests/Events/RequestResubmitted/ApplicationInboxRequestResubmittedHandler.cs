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

namespace services.Modules.services.ApplicationInboxRequests.Events.RequestResubmitted;

internal sealed class ApplicationInboxRequestResubmittedHandler(
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IUserProfileRepository userProfileRepository,
    IRequestActionLogRepository requestActionLogRepository,
    IUnitOfWork unitOfWork,
    IRoleRepository roleRepository,
    INotificationService notificationService
) : INotificationHandler<ApplicationInboxRequestResubmittedEvent>
{
    public async Task Handle(ApplicationInboxRequestResubmittedEvent notification, CancellationToken cancellationToken)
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

        // Applicant edited and resubmitted the request: reset the internal-to-external duration timer.
        applicationInboxRequest.ExternalReturnTimerStartDate = DateTime.UtcNow;
        applicationInboxRequestRepository.Update(applicationInboxRequest);

        var model = new ApplicationInboxRequestResubmittedModel
        {
            RequestNumber = applicationInboxRequest.RequestNumber,
            FkStatusId = applicationInboxRequest.FKStatusId,
            FkServiceId = applicationInboxRequest.FKServiceId,
        };
        var log = new RequestActionLog()
        {
            FkEventTypeId = (int)ApplicationInboxEventType.ApplicationInboxRequestReSubmittedEvent,
            FkActionTypeId = (int)ApplicationInboxActionType.RequestResubmitted,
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
