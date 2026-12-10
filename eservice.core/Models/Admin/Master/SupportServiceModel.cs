namespace core.Models.Admin.Master;

public class SupportServiceModel : IModelMarker
{
    public string? NameAr { get; set; }
    public string? Name { get; set; }
    public string? Icon { get; set; }
    public int FkEntityTypeId { get; set; }
}
