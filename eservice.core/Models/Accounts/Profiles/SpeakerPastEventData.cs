namespace core.Models.Accounts.Profiles;

public sealed class SpeakerPastEventData
{
    public string Name { get; set; }
    public DateTime IssueDate { get; set; }
    public string Description { get; set; }
    public string? EconomicSectionAr { get; set; }
    public string? EconomicSectionEn { get; set; }
    public string? ClassificationGroupAr { get; set; }
    public string? ClassificationGroupEn { get; set; }
    public string? CategoryAr { get; set; }
    public string? CategoryEn { get; set; }
    public string? CountryAr { get; set; }
    public string? CountryEn { get; set; }
    public string? ServiceAr { get; set; }
    public string? ServiceEn { get; set; }
}
