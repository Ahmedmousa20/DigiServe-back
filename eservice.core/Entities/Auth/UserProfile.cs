using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using core.Entities.Accounts;
using core.Entities.Lookup;
using Core.Entities.Admin.Setting;
using Core.Models.Auth;

namespace Core.Entities.Auth;

[Table(name: "AspNetUserProfiles", Schema = "dbo")]
public class UserProfile : TransactionEntityBase
{
    [StringLength(600)]
    public string? FullNameEn { get; set; }

    [StringLength(600)]
    public string FullNameAr { get; set; }

    [StringLength(250)]
    public string NationalId { get; set; }

    [StringLength(250)]
    public string? PassportNumber { get; set; }

    [StringLength(1000)]
    public string? Address { get; set; }

    [StringLength(250)]
    public string? Email { get; set; }

    [StringLength(250)]
    public string? PhoneNumber { get; set; }

    [StringLength(250)]
    public string? Phone { get; set; }

    [StringLength(250)]
    public string? CommissionName { get; set; }
    public int? FkGenderId { get; set; }
    public string FkUserId { get; set; }
    public string? ProfilePhoto { get; set; }
    public int? FkCityId { get; set; }
    public bool? IsActive { get; set; } = true;
    public bool IsPhoneVerified { get; set; }
    public bool IsEmailVerified { get; set; }
    public bool IsIndividual { get; set; }
    public int? FkPreferredCommunicationLanguageId { get; set; }
    public ICollection<Privilege>? Privileges { get; set; }
    public ApplicationUser User { get; set; }
    public DateTime BirthDate { get; set; }
    public int? NationalityId { get; set; }
    public int? RegionId { get; set; }
    public int? FkJobId { get; set; }
    public int? FkDepartmentId { get; set; }

    [ForeignKey("FkJobId")]
    public LookUp? Job { get; set; }
    [ForeignKey("FkDepartmentId")]
    public LookUp? Department { get; set; }

    [ForeignKey("NationalityId")]
    public LookUp? Nationality { get; set; }

    [ForeignKey("FkGenderId")]
    public LookUp? Gender { get; set; }

    [ForeignKey("FkCityId")]
    public SubLookup? City { get; set; }

    [ForeignKey("EducationLevelId")]
    public LookUp? EducationLevel { get; set; }

    [ForeignKey("RegionId")]
    public LookUp? Region { get; set; }

    [ForeignKey(nameof(FkPreferredCommunicationLanguageId))]
    public EnumValue FkPreferredCommunicationLanguage { get; set; }
    public int? EducationLevelId { get; set; }
    public ICollection<LinkedAccount>? LinkedAccounts { get; set; } = new List<LinkedAccount>();
}
