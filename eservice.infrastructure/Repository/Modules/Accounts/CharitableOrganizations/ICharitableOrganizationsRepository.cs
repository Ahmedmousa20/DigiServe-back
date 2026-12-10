using core.Entities.Accounts.CharitableOrganizations;
using core.Models.Accounts.CharitableOrganizations.ReadModels;
using Core.FilterParamsModels;
using Infrastructure.Interfaces;

namespace infra.Repository.Modules.Accounts.CharitableOrganizations;

public interface ICharitableOrganizationsRepository
    : IGenericRepository<CharitableOrganization>
{
    Task<IReadOnlyCollection<ListCharitableOrganizationsModel>> ListAsync(
        PagingAndSortingParams pagingAndSortingParams,
        BaseFilterParams charitableOrganizationFilterParams,
        CancellationToken cancellationToken = default
    );

    Task<CharitableOrganization> GetByLinkedAccountIdAsync(
        int linkedAccountId,
        CancellationToken cancellationToken = default
    );

    Task<CharitableOrganization> GetByRequestNumberAsync(
        string requestNumber,
        CancellationToken cancellationToken = default
    );
}
