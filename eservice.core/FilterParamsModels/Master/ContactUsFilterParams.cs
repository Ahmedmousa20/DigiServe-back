using Core.FilterParamsModels;

namespace core.FilterParamsModels.Master;

public class ContactUsFilterParams : BaseFilterParams
{
    public int FkLookupId { get; set; }
    public string ContactReason { get; set; }
    public override string Schema => "Master";
}
