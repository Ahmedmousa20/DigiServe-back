using core.Entities.Services;
using infra.Repository.Modules.Authentication.Role;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.RequestActionLogs;
using Infrastructure.Interfaces;
using MediatR;
using services.Notifications;
using services.Utilities;
using static core.Enum.Enum;

namespace services.Modules.services.ApplicationInboxRequests.Events.RequestPendingForInvoicePayment;

internal class ApplicationInboxRequestPendingForInvoicePaymentHandler(
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IUserProfileRepository userProfileRepository,
    IUnitOfWork unitOfWork,
    IRequestActionLogRepository requestActionLogRepository,
    IRoleRepository roleRepository,
    INotificationService notificationService
) : INotificationHandler<ApplicationInboxRequestPendingForInvoicePaymentEvent>
{
    public async Task Handle(
        ApplicationInboxRequestPendingForInvoicePaymentEvent notification,
        CancellationToken cancellationToken
    )
    {
        if (
            await requestActionLogRepository.AnyAsync(x =>
                x.RequestNumber == notification.RequestNumber
                && x.FkEventTypeId
                    == (int)ApplicationInboxEventType.ApplicationInboxRequestPendingForInvoicePaymentEvent
                && x.FkActionTypeId == (int)ApplicationInboxActionType.RequestApprovedAndPendingForInvoicePayment
            )
        )
            return;

        var applicationInboxRequest = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == notification.RequestNumber,
            cancellationToken
        );
        var applicantUserId = await userProfileRepository.GetUserIdByIdAsync(
            applicationInboxRequest.CreationUserId.Value,
            cancellationToken
        );

        var role = await roleRepository.FindByConditionAsync(x => x.RoleName == notification.Role, cancellationToken);

        var model = new ApplicationInboxRequestPendingForInvoicePaymentModel
        {
            RequestNumber = applicationInboxRequest.RequestNumber,
            FkStatusId = applicationInboxRequest.FKStatusId,
            FkServiceId = applicationInboxRequest.FKServiceId,
            ActorUserId = notification.ActorUserId?.ToLower() ?? string.Empty,
            ApplicantUserId = notification.ApplicantUserId?.ToLower() ?? string.Empty,
            ExternalMessage = notification.ExternalMessage,
            InternalMessage = notification.InternalMessage,
            Role = notification.Role ?? string.Empty,
        };

        var log = new RequestActionLog()
        {
            FkEventTypeId = (int)ApplicationInboxEventType.ApplicationInboxRequestPendingForInvoicePaymentEvent,
            FkActionTypeId = (int)ApplicationInboxActionType.RequestApprovedAndPendingForInvoicePayment,
            RequestNumber = model.RequestNumber,
            FkApplicantUserId = applicantUserId.ToLower(),
            FkCreationUserId = notification.ActorUserId?.ToLower() ?? applicantUserId.ToLower(),
            JsonValue = model.SerializeObject(),
            FkStatusId = applicationInboxRequest.FKStatusId,
            ApplicationNumber = applicationInboxRequest.ApplicationNumber,
            CreationUserRole = notification.Role ?? string.Empty,
            FkProcessId = applicationInboxRequest.ProcessId,
            FKServiceId = applicationInboxRequest.FKServiceId,
            ExternalMessage = notification.ExternalMessage,
            InternalMessage = notification.InternalMessage,
            RoleNameEn = role?.RoleName ?? string.Empty,
            RoleNameAr = role?.RoleNameAr ?? string.Empty,
        };

        await requestActionLogRepository.AddAsync(log, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await notificationService.SendToApplicant(
            applicationInboxRequest,
            NotificationTemplateType.BillGenerated
        );
    }
}
