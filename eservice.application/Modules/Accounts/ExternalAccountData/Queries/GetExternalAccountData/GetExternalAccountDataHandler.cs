using core.Models.Accounts.ExternalAccountData;
using Core.SharedModels.Response;
using infra.Repository.Modules.Authentication.UserProfile;
using MediatR;

namespace services.Modules.Accounts.ExternalAccountData.Queries.GetExternalAccountData;

internal sealed class GetExternalAccountDataHandler(IUserProfileRepository userProfileRepository)
    : IRequestHandler<GetExternalAccountDataQuery, PaginatedResult<ExternalAccountDataModel>>
{
    public Task<PaginatedResult<ExternalAccountDataModel>> Handle(
        GetExternalAccountDataQuery request,
        CancellationToken cancellationToken
    ) =>
        userProfileRepository.GetExternalAccountDataAsync(
            request.PaginationParams,
            request.FilterParams,
            cancellationToken
        );
}
