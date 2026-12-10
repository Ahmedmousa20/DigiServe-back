namespace core.Models.services.Meetings.New.WriteModels;

// بيانات الفعالية

public record MeetingRequestDataModel
{
    public string? NameEn { get; set; }
    public string? NameAr { get; set; }
    public string? ShortName { get; set; }

    public MeetingRequestDataModel(string nameEn, string nameAr, string? shortName)
    {
        NameEn = nameEn;
        NameAr = nameAr;
        ShortName = shortName;
    }

    public MeetingRequestDataModel() { }
}
