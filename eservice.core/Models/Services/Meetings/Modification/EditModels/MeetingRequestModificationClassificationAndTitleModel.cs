namespace core.Models.Services.Meetings.Modification.EditModels;

public sealed class MeetingRequestModificationClassificationAndTitleModel
{
    /// <summary>
    ///  الاسم باللغة الانجليزية
    /// </summary>
    public string NameEn { get; set; }

    /// <summary>
    ///الاسم باللغة العربية
    /// </summary>
    public string NameAr { get; set; }

    /// <summary>
    /// الاسم المختصر
    /// </summary>
    public string ShortName { get; set; }

    public MeetingRequestModificationClassificationAndTitleModel(string nameEn, string nameAr, string shortName)
    {
        NameEn = nameEn;
        NameAr = nameAr;
        ShortName = shortName;
    }
}
