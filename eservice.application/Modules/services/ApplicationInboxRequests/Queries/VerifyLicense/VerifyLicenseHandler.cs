using core.Entities.Payments;
using core.Models.Services;
using infra.Repository.Modules.Services.ApplicationRequests;
using Infrastructure.Interfaces;
using MediatR;
using services.Helper;
using static core.Enum.Enum;

namespace services.Modules.services.ApplicationInboxRequests.Queries.VerifyLicense;

internal sealed class VerifyLicenseHandler(
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IGenericRepository<Invoice> invoiceRepository
) : IRequestHandler<VerifyLicenseQuery, LicenseVerificationModel>
{
    public async Task<LicenseVerificationModel> Handle(VerifyLicenseQuery request, CancellationToken cancellationToken)
    {
        var isNumber = long.TryParse(request.licenseNumber, out var numericalLicenseNumber);
        if (!isNumber || numericalLicenseNumber == 0)
            return new LicenseVerificationModel() { Status = LicenseStatus.NotAuthenticated };

        var inbox = await applicationInboxRequestRepository.GetByFilterAsync(
            x => x.LicenceNumber == numericalLicenseNumber && (x.FKStatusId == (int)ApplicationStatusEnum.LicenseIssued ||
          x.FKStatusId == (int)ApplicationStatusEnum.PendingAttachmentOfCivilDefenseLicense ||
          x.FKStatusId == (int)ApplicationRequestStatus.AwaitingForReAttachCivilDefense || x.FKStatusId == (int)ApplicationRequestStatus.AwaitingForPreviewCivilDefense),
            cancellationToken
        );

        if (inbox is null)
            return new LicenseVerificationModel() { Status = LicenseStatus.NotAuthenticated };

        var todaySaudiDate = GlobalFunction.GetSaudiDateToday();
        if (inbox.DueDateGregorian < todaySaudiDate)
            return new LicenseVerificationModel() { Status = LicenseStatus.NotValid };

        var amount = (await invoiceRepository.FindByConditionAsync(i => i.FKRequestId == inbox.RequestNumber))
            .FirstOrDefault()
            ?.Amount;
        return new LicenseVerificationModel()
        {
            Status = LicenseStatus.Verified,
            Request = inbox,
            Amount = amount,
        };
    }
}
