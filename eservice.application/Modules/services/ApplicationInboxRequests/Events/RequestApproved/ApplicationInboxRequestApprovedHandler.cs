using core.Entities.Services;
using infra.Repository.Modules.Authentication.Role;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.RequestActionLogs;
using Infrastructure.Interfaces;
using MediatR;
using services.Helper;
using Services.Logging;
using services.Modules.Portal.Events;
using services.Notifications;
using services.Templates.License;
using services.Utilities;
using static core.Enum.Enum;

namespace services.Modules.services.ApplicationInboxRequests.Events.RequestApproved;

internal sealed class ApplicationInboxRequestApprovedHandler(
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IUserProfileRepository userProfileRepository,
    IRequestActionLogRepository requestActionLogRepository,
    IUnitOfWork unitOfWork,
    IRoleRepository roleRepository,
    ILicenseService licenseService,
    INotificationService notificationService,
    IPortalEventService portalEventService,
    IExceptionLoggingService exceptionLoggingService
) : INotificationHandler<ApplicationInboxRequestApprovedEvent>
{
    public async Task Handle(
        ApplicationInboxRequestApprovedEvent notification,
        CancellationToken cancellationToken
    )
    {
        var applicationInboxRequest = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == notification.RequestNumber,
            cancellationToken
        );

        if (applicationInboxRequest.FKStatusId != (int)ApplicationRequestStatus.LicenseIssued)
        {
            return;
        }

        var applicantUserId = await userProfileRepository.GetUserIdByIdAsync(
            applicationInboxRequest.CreationUserId.Value,
            cancellationToken
        );
        var role = await roleRepository.FindByConditionAsync(
            x => x.RoleName == notification.Role,
            cancellationToken
        );

        var generatedLicenseNumber = GlobalFunction.GenerateSecureLicenseNumber();
        var todatySaudiDate = GlobalFunction.GetSaudiDateToday();

        var licenseFileIdAr = await licenseService.GenerateAsync(
            (ServiceType)applicationInboxRequest.FKServiceId,
            applicationInboxRequest.RequestNumber,
            generatedLicenseNumber.ToString(),
            todatySaudiDate,
            TemplateLanguage.Ar
        );

        var licenseFileIdEn = await licenseService.GenerateAsync(
            (ServiceType)applicationInboxRequest.FKServiceId,
            applicationInboxRequest.RequestNumber,
            generatedLicenseNumber.ToString(),
            todatySaudiDate,
            TemplateLanguage.En
        );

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
            FkEventTypeId = (int)ApplicationInboxEventType.ApplicantionInboxRequestApprovedEvent,
            FkActionTypeId = (int)ApplicationInboxActionType.RequestApproved,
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
            LicenseDocId = applicationInboxRequest.LicenseDocId ?? licenseFileIdAr,
            LicenseDocIdEn = applicationInboxRequest.LicenseDocIdEn ?? licenseFileIdEn,
        };
        if (
            licenseFileIdAr is not null
            && licenseFileIdEn is not null
            && applicationInboxRequest.LicenseDocId is null
            && applicationInboxRequest.LicenseDocIdEn is null
        )
        {
            applicationInboxRequest.LicenseDocId = licenseFileIdAr;
            applicationInboxRequest.LicenseDocIdEn = licenseFileIdEn;
            applicationInboxRequest.LicenceNumber = generatedLicenseNumber;
            applicationInboxRequest.LicenseIssueDate = todatySaudiDate;
            applicationInboxRequestRepository.Update(applicationInboxRequest);
        }
        await requestActionLogRepository.AddAsync(log, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await notificationService.SendToApplicant(applicationInboxRequest);

        // نشر الفعالية على البوابة الإلكترونية - فشل النشر يجب ألا يُفشِل اعتماد الطلب
        try
        {
            // A request that waited for the civil defense attachment was already pushed when it entered
            // AwaitingForAttachCivilDefense, and it can only reach LicenseIssued after that attachment is logged.
            var publishedOnCivilDefenseStep = await requestActionLogRepository.AnyAsync(
                x =>
                    x.RequestNumber == applicationInboxRequest.RequestNumber
                    && x.FkEventTypeId
                        == (int)
                            ApplicationInboxEventType.ApplicationInboxRequestCivilDefenseAttachedEvent,
                cancellationToken
            );

            if (!publishedOnCivilDefenseStep)
            {
                await portalEventService.PublishNewApprovedRequestAsync(
                    applicationInboxRequest,
                    cancellationToken
                );
            }
        }
        catch (Exception exception)
        {
            await exceptionLoggingService.LogExceptionAsync(
                exception,
                $"{nameof(ApplicationInboxRequestApprovedHandler)}/{applicationInboxRequest.RequestNumber}"
            );
        }
    }
}
