using Core.FilterParamsModels;

namespace core.FilterParamsModels.Auth;

public class UserRolesFilterParams : BaseFilterParams
{
    public string? RoleId { get; set; }
    public string? RoleName { get; set; }
    public string? FullNameEn { get; set; }
    public string? FullNameAr { get; set; }
    public string? UserName { get; set; }
    public string? RoleNameAr { get; set; }
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    public bool? IsActive { get; set; }
    public override string Schema => "dbo";
}
