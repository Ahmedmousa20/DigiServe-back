using Core.FilterParamsModels;

namespace core.FilterParamsModels.services;

public class LiveEventFilterParams : BaseFilterParams
{
    public int? FKServiceId { get; set; }
    public DateTime? DateFrom { get; set; }
    public DateTime? DateTo { get; set; }

    public override string Schema => nameof(services);
}
