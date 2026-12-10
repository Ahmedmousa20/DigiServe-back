using System.ComponentModel.DataAnnotations;

namespace Core.Models.Auth.Register;

public class RegisterModel
{
    [MaxLength(50)]
    public required string NationalId { get; set; }
    public int? Id { get; set; }
    public required string FullNameAr { get; set; }
    public required string FullNameEn { get; set; }
    public required DateTime BirthDate { get; set; }
    public required int EducationLevelId { get; set; }
    public required int GenderID { get; set; }

    [MinLength(8)]
    public required string Password { get; set; }

    [Compare("Password", ErrorMessage = "Password not match")]
    public required string ConfirmPassword { get; set; }
    public required int NationalityId { get; set; }

    public required int CityId { get; set; }
    public required int RegionId { get; set; }
    public required string Email { get; set; }
    public required string PhoneNumber { get; set; }
}
