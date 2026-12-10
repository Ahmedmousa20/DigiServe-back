using Core.FilterParamsModels;

namespace core.FilterParamsModels.Master;

public class TermsAndConditionsFilterParams : BaseFilterParams
{
    public string? Address { get; set; }
    public string? AddressAr { get; set; }
    public string? Descreption { get; set; }
    public string? DescreptionAr { get; set; }
    public bool? IsActive { get; set; }
    public override string Schema => "Master";
}
