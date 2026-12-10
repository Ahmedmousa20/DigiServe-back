using Core.FilterParamsModels;

namespace core.FilterParamsModels.Login;

public class UserProfileFilterParams : BaseFilterParams
{
    public string? FullNameEn { get; set; }
    public string? FullNameAr { get; set; }
    public string? NationalId { get; set; }
    public string? Address { get; set; }
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Phone { get; set; }
    public string? ManagementName { get; set; }
    public string? CommissionName { get; set; }
    public int? FkGenderId { get; set; }
    public string? FkUserId { get; set; }
    public int? FkCityId { get; set; }
    public bool? IsActive { get; set; }
    public string? UserName { get; set; }
    public int? FkJobId { get; set; }
    public int? FkDepartmentId { get; set; }
    public bool? IsVacation { get; set; }
    public bool? IsIndividual { get; set; }


    public override string Schema => "Login";
}
