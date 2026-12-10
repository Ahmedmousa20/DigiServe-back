using infra.Repository.Modules.Services.ApplicationRequests;
using Infrastructure.Interfaces;
using MediatR;
using services.Helper;
using services.Notifications;
using services.Templates.License;
using static core.Enum.Enum;

namespace services.Modules.services.ApplicationInboxRequests.Events.Notification;

internal sealed class NotificationAndLicenseModificationRequestApprovedHandler(
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    INotificationService notificationService,
    ILicenseService licenseService,
    IUnitOfWork unitOfWork
) : INotificationHandler<NotificationAndLicenseModificationRequestApprovedEvent>
{
    public async Task Handle(NotificationAndLicenseModificationRequestApprovedEvent notification, CancellationToken cancellationToken)
    {
        var applicationInboxRequest = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == notification.RequestNumber,
            cancellationToken
        );
        var mainInbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == applicationInboxRequest.ParentRequestNumber,
            cancellationToken
        );
        var todaySaudiDate = GlobalFunction.GetSaudiDateToday();
        var licenseFileIdAr = await licenseService
            .GenerateAsync((ServiceType)mainInbox.FKServiceId,
            mainInbox.RequestNumber,
            mainInbox.LicenceNumber.ToString(),
            todaySaudiDate, TemplateLanguage.Ar);
        var licenseFileIdEn = await licenseService
            .GenerateAsync((ServiceType)mainInbox.FKServiceId,
            mainInbox.RequestNumber,
            mainInbox.LicenceNumber.ToString(),
            todaySaudiDate, TemplateLanguage.En);
        if (licenseFileIdAr is not null && licenseFileIdEn is not null)
        {
            mainInbox.LicenseDocId = licenseFileIdAr;
            mainInbox.LicenseDocIdEn = licenseFileIdEn;
            mainInbox.LicenseIssueDate = todaySaudiDate;
            applicationInboxRequestRepository.Update(mainInbox);
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }

        if (applicationInboxRequest is not null)
            await notificationService.SendToApplicant(applicationInboxRequest);

    }
}
