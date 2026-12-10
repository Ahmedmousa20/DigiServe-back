namespace core.Models.Services.Summit.Steps;

public class SummitParticipantsDataModel
{
    /// <summary>
    /// هل يوجد رعاة فعالية
    /// </summary>
    public bool? HasEventSponsors { get; set; }

    /// <summary>
    /// جهة مستهدفة أخرى
    /// </summary>
    public string? OtherTargetEntity { get; set; }

    /// <summary>
    ///   هل يوجد محاضرات او ورش عمل مصاحبه للمعرض
    /// </summary>
    public bool? HasAssociatedLecturesOrWorkshops { get; set; }

    /// <summary>
    ///   عد المتحدثين
    /// </summary>
    public int? SpeakersCount { get; set; }

    /// <summary>
    ///   المحاضرات والورش المصاحبة للمعرض
    /// </summary>
    public string? ExhibitionAssociatedLecturesAndWorkshops { get; set; }
}
