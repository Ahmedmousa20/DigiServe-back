using core.Models.Setting;

namespace services.Modules.Setting.EnumValue;

public interface IEnumValueService
{
    Task<List<CustomizedEnumValueModel>> GetAllGlopalLockup(int kind);
    Task<List<CustomizedEnumValueModel>> GetAllNationality();
}
