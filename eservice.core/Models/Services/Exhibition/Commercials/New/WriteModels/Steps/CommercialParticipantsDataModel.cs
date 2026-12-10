namespace core.Models.Services.Exhibition.Commercials.New.WriteModels.Steps;

public class CommercialParticipantsDataModel
{
    /// <summary>
    /// عدد المشاركين الدوليين
    /// </summary>
    public int? InternationalParticipantsCount { get; set; }

    /// <summary>
    /// عدد المشاركين المحليين
    /// </summary>
    public int? LocalParticipantsCount { get; set; }

    /// <summary>
    /// هل يوجد رعاة فعالية
    /// </summary>
    public bool? HasEventSponsors { get; set; }

    /// <summary>
    /// هل يوجد فعالية مصاحبة للعرض
    /// </summary>
    public bool? HasAccompanyingEvents { get; set; }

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

    public ICollection<CommercialProductModel> CommercialProduct { get; set; } = new List<CommercialProductModel>();
    public ICollection<CommercialSideEventModel> CommercialSideEvent { get; set; } =
        new List<CommercialSideEventModel>();
    public ICollection<CommercialSponsorsModel> CommercialSponsors { get; set; } = new List<CommercialSponsorsModel>();
    public ICollection<CommercialTargetEntitiesModel> CommercialTargetEntities { get; set; } =
        new List<CommercialTargetEntitiesModel>();
}
