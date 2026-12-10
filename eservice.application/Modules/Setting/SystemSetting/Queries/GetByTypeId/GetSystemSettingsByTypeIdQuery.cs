using core.Models.Setting;
using MediatR;

namespace services.Modules.Setting.SystemSetting.GetByTypeId
{
    public class GetSystemSettingsByTypeIdQuery : IRequest<List<SystemSettingModel>>
    {
        public int TypeId { get; }

        public GetSystemSettingsByTypeIdQuery(int typeId)
        {
            TypeId = typeId;
        }
    }
}
