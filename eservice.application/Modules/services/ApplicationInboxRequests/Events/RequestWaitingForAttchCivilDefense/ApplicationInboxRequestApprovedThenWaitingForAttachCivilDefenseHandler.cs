using infra.Repository.Modules.Authentication.Role;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.RequestActionLogs;
using Infrastructure.Interfaces;
using integration.Service;
using MediatR;
using services.Helper;
using Services.Logging;
using services.Modules.Portal.Events;
using services.Modules.services.Shared.Guards.Creation;
using services.Templates.License;
using static core.Enum.Enum;

namespace services.Modules.services.ApplicationInboxRequests.Events.RequestWaitingForAttchCivilDefense;

internal class ApplicationInboxRequestApprovedThenWaitingForAttachCivilDefenseHandler(
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IUserProfileRepository userProfileRepository,
    IRequestActionLogRepository requestActionLogRepository,
    IUnitOfWork unitOfWork,
    IRoleRepository roleRepository,
    IWorkflowService workflowService,
    IApplicationInboxRequestCreationPolicyGuard applicationInboxRequestCreationPolicyGuard,
    ILicenseService licenseService,
    IPortalEventService portalEventService,
    IExceptionLoggingService exceptionLoggingService
) : INotificationHandler<ApplicationInboxRequestApprovedThenWaitingForAttachCivilDefenseEvent>
{
    public async Task Handle(
        ApplicationInboxRequestApprovedThenWaitingForAttachCivilDefenseEvent notification,
        CancellationToken cancellationToken
    )
    {
        //await applicationInboxRequestCreationPolicyGuard.AssignRequestToLowestRoleByRequestNumberAsync(
        //    notification.RequestNumber,
        //    cancellationToken
        //);
        var applicationInboxRequest = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == notification.RequestNumber,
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

        if (licenseFileIdAr is not null && licenseFileIdEn is not null)
        {
            applicationInboxRequest.LicenseDocId = licenseFileIdAr;
            applicationInboxRequest.LicenseDocIdEn = licenseFileIdEn;
            applicationInboxRequest.LicenceNumber = generatedLicenseNumber;
            applicationInboxRequest.LicenseIssueDate = todatySaudiDate;
            applicationInboxRequestRepository.Update(applicationInboxRequest);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        try
        {
            await portalEventService.PublishNewApprovedRequestAsync(applicationInboxRequest, cancellationToken);
        }
        catch (Exception exception)
        {
            await exceptionLoggingService.LogExceptionAsync(
                exception,
                $"{nameof(ApplicationInboxRequestApprovedThenWaitingForAttachCivilDefenseHandler)}/{applicationInboxRequest.RequestNumber}"
            );
        }
    }
}
