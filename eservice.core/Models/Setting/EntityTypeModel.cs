using core.Models.Admin.Master;
using Core.Models;

namespace core.Models.Setting;

public class EntityTypeModel : TransactionEntityBaseModel
{
    public string Name { get; set; }
    public string NameAr { get; set; }
    public string Link { get; set; }
    public bool IsActive { get; set; }
    public ICollection<SupportServiceModel>? SupportService { get; set; } = new List<SupportServiceModel>();
}
