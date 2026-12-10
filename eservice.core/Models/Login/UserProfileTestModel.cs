using System.ComponentModel.DataAnnotations;
using Core.Entities;

namespace Core.Models.Login;

public class UserProfileTestModel : TransactionEntityBaseWithoutReleations
{
    [StringLength(250)]
    public string FullNameAr { get; set; }

    [StringLength(250)]
    public string FirstNameAr { get; set; }

    [StringLength(250)]
    public string LastNameAr { get; set; }

    [StringLength(250)]
    public string FullName { get; set; }

    [StringLength(250)]
    public string FirstName { get; set; }

    [StringLength(250)]
    public string LastName { get; set; }

    [StringLength(250)]
    public string NationalId { get; set; }

    [StringLength(250)]
    public string Email { get; set; }

    [StringLength(250)]
    public string PhoneNumber { get; set; }
    public string? FkUserId { get; set; }
    public string RoleId { get; set; }
    public int FkOutsideEntityId { get; set; }
}
