namespace core.Models.Accounts.Profiles;

public class HeaderData
{
    public string AccountManagerName { get; set; }
    public string AccountManagerNameAr { get; set; }
    public string PhoneNumber { get; set; }
    public string Email { get; set; }
    public string? WebsiteUrl { get; set; }
    public string? NationalId { get; set; }

    public string StatusName { get; set; }
    public string StatusNameAr { get; set; }
    public string? NationalityAr { get; set; }
    public string? NationalityEn { get; set; }
    public DateTime? BirthDate { get; set; }
    public string? GenderAr { get; set; }
    public string? GenderEn { get; set; }
    public string? EducationLevelAr { get; set; }
    public string? EducationLevelEn { get; set; }

    // Location Info
    public string? RegionAr { get; set; }
    public string? RegionEn { get; set; }
    public string? CityAr { get; set; }
    public string? CityEn { get; set; }
    public string? UserName { get; set; }
}
