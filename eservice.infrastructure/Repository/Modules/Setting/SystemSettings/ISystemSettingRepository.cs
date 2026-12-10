using Core.FilterParamsModels;
using core.FilterParamsModels.Setting;
using core.Models.Setting;
using Core.SharedModels.Response;

namespace infra.Repository.Modules.Setting.SystemSettings;

public interface ISystemSettingRepository
{
    Task<PaginatedResult<SystemSettingModel>> GetPagedAsync(
        SystemSettingFilterParams? filter,
        PagingAndSortingParams pagingAndSortingParams,
        CancellationToken cancellationToken = default
    );
}
