using infra.Repository.Modules.Services.ApplicationRequests;
using infra.UserContext;
using MediatR;
using static core.Enum.Enum;

namespace services.Modules.services.ApplicationInboxRequests.Queries.GetCurrentCount;

internal sealed class GetCurrentApplicationInboxRequestCountHandler(
    IUserContext userContext,
    IApplicationInboxRequestRepository applicationInboxRequestRepository
) : IRequestHandler<GetCurrentApplicationInboxRequestCountQuery, int>
{
    public async Task<int> Handle(
        GetCurrentApplicationInboxRequestCountQuery request,
        CancellationToken cancellationToken
    )
    {
        return await applicationInboxRequestRepository.CountAsync(
            x =>
                x.CreationUserId == userContext.ProfileId.Value
                && !(
                    (
                        x.FKStatusId == (int)ApplicationStatusEnum.LicenseIssued
                        && x.ProcessId == (int)ApplicationProcessType.Cancellation
                    )
                    || (
                        x.FKStatusId == (int)ApplicationStatusEnum.RequestRejected
                        && x.ProcessId == (int)ApplicationProcessType.Cancellation
                    )
                    || (
                        x.FKStatusId == (int)ApplicationStatusEnum.CanceledRequest
                        && x.ProcessId == (int)ApplicationProcessType.Cancellation
                    )
                    || (
                        x.FKStatusId == (int)ApplicationStatusEnum.LicenseIssued
                        && x.ProcessId == (int)ApplicationProcessType.Modification
                    )
                    || (
                        x.FKStatusId == (int)ApplicationStatusEnum.RequestRejected
                        && x.ProcessId == (int)ApplicationProcessType.Modification
                    )
                    || (
                        x.FKStatusId == (int)ApplicationStatusEnum.CanceledRequest
                        && x.ProcessId == (int)ApplicationProcessType.Modification
                    )
                ),
            cancellationToken
        );
    }
}
