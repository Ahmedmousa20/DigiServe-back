using Core.FilterParamsModels;

namespace core.FilterParamsModels.Accounts.CapabilitiesHeadquarters;

public sealed class CapabilitiesHeadquarterFilterParams : BaseFilterParams
{
    public int? FkCityId { get; set; }
    public int? FkLocationCategoryId { get; set; }
    public override string Schema => nameof(Accounts);
}
