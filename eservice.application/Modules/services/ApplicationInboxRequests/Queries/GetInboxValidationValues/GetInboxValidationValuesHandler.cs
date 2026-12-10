using core.Models.Services;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.UserContext;
using MediatR;
using static core.Enum.Enum;

namespace services.Modules.services.ApplicationInboxRequests.Queries.GetInboxValidationValues;

internal sealed class GetInboxValidationValuesHandler(
    IUserContext userContext,
    IApplicationInboxRequestRepository applicationInboxRequestRepository
) : IRequestHandler<GetInboxValidationValuesQuery, ApplicationInboxValidationValuesModel>
{
    public async Task<ApplicationInboxValidationValuesModel> Handle(
        GetInboxValidationValuesQuery request,
        CancellationToken cancellationToken
    )
    {
        var organizerId = (await applicationInboxRequestRepository.GetByFilterAsync(x => x.RequestNumber == request.requestNumber)).CreationUserId;
        var result = new ApplicationInboxValidationValuesModel();
        var anotherInboxCount = await applicationInboxRequestRepository.CountAsync(x => x.FKServiceId == (int)request.serviceId && x.RequestNumber != request.requestNumber && x.CreationUserId == organizerId, cancellationToken);
        result.IsNotAppliedBefore = (anotherInboxCount == 0);

        var licenseIssuedApplicationNumbers = (await applicationInboxRequestRepository.FindByConditionAsync(x => x.FKServiceId == (int)request.serviceId && x.RequestNumber != request.requestNumber && x.CreationUserId == organizerId && x.FKStatusId == (int)ApplicationStatusEnum.LicenseIssued && x.DueDateGregorian <= DateTime.Now)).Select(x => x.ApplicationNumber).ToList();
        if (licenseIssuedApplicationNumbers.Count != 0)
        {
            result.IsLicensingIssuedWithValidEnddate = true;
            result.LicenseIssuedRequestNumbers = string.Join(',', licenseIssuedApplicationNumbers);
        }
        var pendingCancellationOrModificationsApplicationNumbers = (await applicationInboxRequestRepository.FindByConditionAsync(x => x.FKServiceId == (int)request.serviceId && x.RequestNumber != request.requestNumber && x.CreationUserId == organizerId && x.FKStatusId != (int)ApplicationStatusEnum.LicenseIssued && (x.ProcessId == (int)RequestProcessType.CancellationRequest || x.ProcessId == (int)RequestProcessType.ModificationRequest))).Select(x => x.ApplicationNumber).ToList();
        if (pendingCancellationOrModificationsApplicationNumbers.Count != 0)
        {
            result.IsPendingCancellationOrModificationsRequests = true;
            result.PendingCancellationOrModificationsRequestNumbers = string.Join(',', pendingCancellationOrModificationsApplicationNumbers);
        }
        return result;
    }
}
