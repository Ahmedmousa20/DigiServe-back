using Core.Entities;

namespace core.Models.Admin.Master.ContactUsAdminPageModels;

public class ContactUsInfoModel : TransactionEntityBaseWithoutReleations
{
    public string? Email { get; set; }
    public string? City { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Fax { get; set; }
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public string? DayAr { get; set; }
    public string? Day { get; set; }
    public TimeOnly? TimeFrom { get; set; }
    public TimeOnly? TimeTo { get; set; }
}
