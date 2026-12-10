using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;
using core.Entities.Lookup;
using Core.Models.Auth;

namespace core.Entities.Auth;

[Table("AspNetInternalUserProfile")]
public class InternalUserProfile : TransactionEntityBase
{
    public string FullNameEn { get; set; }
    public string FullNameAr { get; set; }
    public string NationalId { get; set; }
    public string Email { get; set; }
    public string PhoneNumber { get; set; }
    public int FkJobId { get; set; }
    public int FkDepartmentId { get; set; }
    public bool IsActive { get; set; }
    public string FkUserId { get; set; }
    public ApplicationUser User { get; set; }

    public LookUp? Job { get; set; }
    public LookUp? Department { get; set; }
}
