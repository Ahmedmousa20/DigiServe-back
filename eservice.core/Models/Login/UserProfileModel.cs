using System.ComponentModel.DataAnnotations;
using Core.Entities;
using core.Models.Admin.Lookup;
using core.Models.Orders;

namespace Core.Models.Login;

public class UserProfileModel : TransactionEntityBaseWithoutReleations
{
    public UserProfileModel()
    {
        Roles = new();
    }

    public string UserName { get; set; }

    public string UserId { get; set; }

    [StringLength(600)]
    public string? FullNameEn { get; set; }

    [StringLength(600)]
    public string? FullNameAr { get; set; }

    [StringLength(600)]
    public string? FirstName { get; set; }

    [StringLength(250)]
    public string? FirstNameAr { get; set; }

    [StringLength(250)]
    public string? MiddleName { get; set; }

    [StringLength(250)]
    public string? MiddleNameAr { get; set; }

    [StringLength(250)]
    public string? LastName { get; set; }

    [StringLength(250)]
    public string? LastNameAr { get; set; }

    [StringLength(250)]
    public string? NationalId { get; set; }

    [StringLength(250)]
    public string? PassportNumber { get; set; }

    [StringLength(250)]
    public string? Address { get; set; }

    [StringLength(250)]
    public string Email { get; set; }

    [StringLength(250)]
    public string PhoneNumber { get; set; }

    [StringLength(250)]
    public string? Phone { get; set; }

    [StringLength(250)]
    public string? CommissionName { get; set; }
    public int? FkGenderId { get; set; }
    public string? FkUserId { get; set; }
    public bool? IsSecret { get; set; }
    public string? Password { get; set; }
    public string? ProfilePhoto { get; set; }
    public int? FkCityId { get; set; }
    public bool? IsActive { get; set; } = true;
    public bool? IsEventLeader { get; set; } = false;
    public bool? IsVacation { get; set; } = false;
    public bool? CanPrint { get; set; } = false;
    public bool IsPhoneVerified { get; set; }
    public bool IsEmailVerified { get; set; }
    public int FkJobId { get; set; }
    public int FkDepartmentId { get; set; }
    public List<RoleModel> Roles { get; set; }
    public List<LinkedAccountModel>? LinkedAccounts { get; set; }
    public LinkedAccountModel? LinkedAccount { get; set; }
    public List<string> RolesToUser { get; set; }
    public DateTime BirthDate { get; set; }
    public int? NationalityId { get; set; }
    public int? RegionId { get; set; }
    public int EducationLevelId { get; set; }
    public LookupModel? Nationality { get; set; }
    public SubLookupModel? City { get; set; }
    public LookupModel? EducationLevel { get; set; }
    public LookupModel? Gander { get; set; }
    public LookupModel? Region { get; set; }
    public ICollection<PrivilegeModel>? Privileges { get; set; }
}
