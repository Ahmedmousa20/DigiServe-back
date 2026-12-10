using Core.Models;

namespace core.Models.Setting;

public class SystemSettingModel : TransactionEntityBaseModel, IModelMarker
{
    public int TypeId { get; set; }
    public string NameAr { get; set; }
    public string NameEn { get; set; }
    public int Value { get; set; }
    public string? Key { get; set; }
    public string? ServiceNameAr { get; set; }
    public string? ServiceNameEn { get; set; }
}
