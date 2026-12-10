using Core.Entities;

namespace core.Models.Login;

public class InternalUserProfileModel : TransactionEntityBaseWithoutReleations
{
    public string FullNameEn { get; set; }
    public string FullNameAr { get; set; }
    public string? UserName { get; set; }
    public string NationalId { get; set; }
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    public int? FkJobId { get; set; }
    public int? FkDepartmentId { get; set; }
    public string? DepartmentNameAr { get; set; }
    public string? DepartmentNameEn { get; set; }
    public string? JobNameAr { get; set; }
    public string? JobNameEn { get; set; }
    public bool IsActive { get; set; }
    public string FkUserId { get; set; }

    public List<string>? RolesToUser { get; set; }
}
