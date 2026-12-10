namespace core.Models.Services.Summit.Steps;

public class SummitDateModel
{
    /// <summary>
    ///  تاريخ البداية - ميلادي
    /// </summary>
    public DateTime? IssueDateGregorian { get; set; }

    /// <summary>
    ///  تاريخ النهاية - ميلادي
    /// </summary>
    public DateTime? DueDateGregorian { get; set; }

    /// <summary>
    ///  تاريخ البداية - هجري
    /// </summary>
    public string? IssueDateHijri { get; set; }

    /// <summary>
    ///  تاريخ النهاية - هجري
    /// </summary>
    public string? DueDateHijri { get; set; }
    public TimeOnly? TimeFrom { get; set; }

    public TimeOnly? TimeTo { get; set; }
}
