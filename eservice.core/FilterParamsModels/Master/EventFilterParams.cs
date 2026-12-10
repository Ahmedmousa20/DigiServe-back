using Core.FilterParamsModels;

namespace core.FilterParamsModels.Master;

public class EventFilterParams : BaseFilterParams
{
    public string? NameAr { get; set; }
    public string? Name { get; set; }
    public DateTime? EventDate { get; set; }
    public int? FkEventTypeId { get; set; }
    public bool? IsActive { get; set; }

    public override string Schema => "Org";
}
