using core.FilterParamsModels.Setting;
using core.Models.Setting;
using Core.FilterParamsModels;
using Core.SharedModels.Response;
using Infrastructure.Interfaces;
using NonObjectionTable = core.Entities.Setting.NonObjection;

namespace infra.Repository.Modules.Setting.NonObjection;

public interface INonObjectionRepository : IGenericRepository<NonObjectionTable>
{
    Task<PaginatedResult<NonObjectionModel>> GetAllNonObjectionByLinqAsync(
        PagingAndSortingParams PagingAndSortingParams,
        NonObjectionFilterParam? Filter = null,
        CancellationToken cancellationToken = default
    );
}
