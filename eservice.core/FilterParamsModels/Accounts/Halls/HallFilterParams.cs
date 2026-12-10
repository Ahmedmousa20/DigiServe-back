using Core.FilterParamsModels;

namespace core.FilterParamsModels.Accounts.Halls;

public sealed class HallFilterParams : BaseFilterParams
{
    public int? LocationId { get; set; }
    public override string Schema => nameof(Accounts);
}
