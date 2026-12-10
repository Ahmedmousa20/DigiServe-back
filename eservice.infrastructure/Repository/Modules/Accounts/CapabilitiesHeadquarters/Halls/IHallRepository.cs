using core.Entities.Accounts.CapabilitiesHeadquarters.Halls;
using Core.FilterParamsModels;
using core.FilterParamsModels.Accounts.Halls;
using Infrastructure.Interfaces;

namespace infra.Repository.Modules.Accounts.CapabilitiesHeadquarters.Halls;

public interface IHallRepository : IGenericRepository<Hall>
{
    Task<IReadOnlyCollection<Hall>> PaginateAsync(
        PagingAndSortingParams pagingAndSortingParams,
        HallFilterParams hallFilterParams,
        CancellationToken cancellationToken = default
    );
}
