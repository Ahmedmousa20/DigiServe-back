using Core.FilterParamsModels;
using core.FilterParamsModels.Setting;
using core.Models.Setting;
using Core.SharedModels.Response;
using MediatR;

namespace services.Modules.Setting.SystemSetting.Queries.GetWithPaging;

public sealed class GetSystemSettingsWithPagingQuery : IRequest<PaginatedResult<SystemSettingModel>>
{
    public SystemSettingFilterParams? Filter { get; set; }
    public PagingAndSortingParams PagingAndSortingParams { get; set; }

    public GetSystemSettingsWithPagingQuery(
        SystemSettingFilterParams? filter,
        PagingAndSortingParams pagingAndSortingParams
    )
    {
        Filter = filter;
        PagingAndSortingParams = pagingAndSortingParams;
    }
}
