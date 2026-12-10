using Core.FilterParamsModels;

namespace core.FilterParamsModels.Auth;

public sealed class ListEmpoyeesFilter : BaseFilterParams
{
    public string? ExcludedUserId { get; set; }
    public override string Schema => "dbo";
}
