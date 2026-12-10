using core.Entities.Accounts.CapabilitiesHeadquarters;
using Core.FilterParamsModels;
using core.FilterParamsModels.Accounts.CapabilitiesHeadquarters;
using core.Models.Accounts.CapabilitiesHeadquarters.ReadModels;
using Infrastructure.Interfaces;

namespace infra.Repository.Modules.Accounts.CapabilitiesHeadquarters;

public interface ICapabilitiesHeadquarterRepository : IGenericRepository<CapabilitiesHeadquarter>
{
    Task<IReadOnlyCollection<ListCapabilitiesHeadquartersModel>> ListAsync(
        PagingAndSortingParams pagingAndSortingParams,
        CapabilitiesHeadquarterFilterParams capabilitiesHeadquarterFilterParams,
        CancellationToken cancellationToken = default
    );

    Task<CapabilitiesHeadquarter> GetByLinkedAccountIdAsync(
        int linkedAccountId,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// يجلب المقر بالمعرف مع الحساب المرتبط والملف الشخصي لمدير الحساب
    /// </summary>
    Task<CapabilitiesHeadquarter> GetByIdWithDetailsAsync(int id, CancellationToken cancellationToken = default);

    Task<CapabilitiesHeadquarter> GetByRequestNumberAsync(
        string requestNumber,
        CancellationToken cancellationToken = default
    );

    Task<double> GetLocationTotalAreaByIdAsync(int locationId, CancellationToken cancellationToken = default);
}
