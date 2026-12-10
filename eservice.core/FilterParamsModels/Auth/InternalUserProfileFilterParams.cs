using Core.FilterParamsModels;

namespace core.FilterParamsModels.Auth;

public class InternalUserProfileFilterParams : BaseFilterParams
{
    public string? FullNameEn { get; set; }
    public string? FullNameAr { get; set; }
    public string? UserName { get; set; }
    public string? NationalId { get; set; }
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    public int? FkJobId { get; set; }
    public int? FkDepartmentId { get; set; }
    public bool? IsActive { get; set; }

    public override string Schema => "dbo";
}
