using infra.Repository.Modules.Services.ApplicationRequests;
using Infrastructure.Interfaces;
using MediatR;
using services.Helper;
using services.Templates.License;
using static core.Enum.Enum;

namespace services.Modules.services.ApplicationInboxRequests.Commands.RegenerateLicense;

internal sealed class RegenerateLicenseHandler(
    IUnitOfWork unitOfWork,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    ILicenseService licenseService
) : IRequestHandler<RegenerateLicenseCommand>
{
    public async Task Handle(RegenerateLicenseCommand request, CancellationToken cancellationToken)
    {
        var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == request.RequestNumber,
            cancellationToken
        );
        if (
            inbox.FKStatusId == (int)ApplicationStatusEnum.LicenseIssued
            || inbox.FKStatusId == (int)ApplicationStatusEnum.PendingAttachmentOfCivilDefenseLicense
            || inbox.FKStatusId == (int)ApplicationRequestStatus.AwaitingForReAttachCivilDefense
            || inbox.FKStatusId == (int)ApplicationRequestStatus.AwaitingGeneralManagerDecision
        )
        {
            var todaySaudiDate = GlobalFunction.GetSaudiDateToday();
            var generatedLicenseNumber = GlobalFunction.GenerateSecureLicenseNumber();
            if (inbox.LicenceNumber == 0)
            {
                inbox.LicenceNumber = generatedLicenseNumber;
            }
            var licenseFileIdAr = await licenseService.GenerateAsync(
                (ServiceType)inbox.FKServiceId,
                inbox.RequestNumber,
                inbox.LicenceNumber.ToString(),
                inbox.LicenseIssueDate ?? todaySaudiDate,
                TemplateLanguage.Ar
            );

            var licenseFileIdEn = await licenseService.GenerateAsync(
                (ServiceType)inbox.FKServiceId,
                inbox.RequestNumber,
                inbox.LicenceNumber.ToString(),
                inbox.LicenseIssueDate ?? todaySaudiDate,
                TemplateLanguage.En
            );

            inbox.LicenseDocId = licenseFileIdAr;
            inbox.LicenseDocIdEn = licenseFileIdEn;
            inbox.LicenseIssueDate = inbox.LicenseIssueDate ?? todaySaudiDate;
            applicationInboxRequestRepository.Update(inbox);
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
