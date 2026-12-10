using core.Entities.Services;
using infra.Repository.Modules.Authentication.Role;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.RequestActionLogs;
using Infrastructure.Interfaces;
using MediatR;
using services.Utilities;
using static core.Enum.Enum;

namespace services.Modules.services.ApplicationInboxRequests.Events.RequestBasicApproved;

internal sealed class ApplicationInboxRequestBasicApprovedHandler(
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IUserProfileRepository userProfileRepository,
    IRequestActionLogRepository requestActionLogRepository,
    IUnitOfWork unitOfWork,
    IRoleRepository roleRepository
) : INotificationHandler<ApplicationInboxRequestBasicApprovedEvent>
{
    public async Task Handle(
        ApplicationInboxRequestBasicApprovedEvent notification,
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

        var model = new ApplicationInboxRequestBasicApprovedModel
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
            FkEventTypeId = (int)ApplicationInboxEventType.ApplicationInboxRequestApprovedBasiclyEvent,
            FkActionTypeId = (int)ApplicationInboxActionType.RequestBasicApprovedViaEmployeeOrLicenseManager,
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
    }
}
