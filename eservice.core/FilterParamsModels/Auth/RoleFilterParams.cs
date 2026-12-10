using Core.FilterParamsModels;

namespace core.FilterParamsModels.Auth;

public class RoleFilterParams : BaseFilterParams
{
    public string RoleName { get; set; }
    public string RoleNameAr { get; set; }
    public string Name { get; set; }

    public override string Schema => "dbo";
}
