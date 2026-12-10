using core.Models.Setting;
using Core.SharedModels.Response;
using infra.Repository.Modules.Setting.SystemSettings;
using MediatR;

namespace services.Modules.Setting.SystemSetting.Queries.GetWithPaging;

public class GetSystemSettingsWithPagingHandler(ISystemSettingRepository systemSettingRepository)
    : IRequestHandler<GetSystemSettingsWithPagingQuery, PaginatedResult<SystemSettingModel>>
{
    public async Task<PaginatedResult<SystemSettingModel>> Handle(
        GetSystemSettingsWithPagingQuery request,
        CancellationToken cancellationToken
    )
    {
        return await systemSettingRepository.GetPagedAsync(
            request.Filter,
            request.PagingAndSortingParams,
            cancellationToken
        );
    }
}
