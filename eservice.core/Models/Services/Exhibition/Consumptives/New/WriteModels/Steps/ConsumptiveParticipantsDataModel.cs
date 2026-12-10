namespace core.Models.Services.Exhibition.Consumptives.New.WriteModels.Steps;

public class ConsumptiveParticipantsDataModel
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

    ///// <summary>
    /////   هل يوجد محاضرات او ورش عمل مصاحبه للمعرض
    ///// </summary>
    //public bool? HasAssociatedLecturesOrWorkshops { get; set; }

    ///// <summary>
    /////   عد المتحدثين
    ///// </summary>
    //public int? SpeakersCount { get; set; }

    ///// <summary>
    /////   المحاضرات والورش المصاحبة للمعرض
    ///// </summary>
    //public string? ExhibitionAssociatedLecturesAndWorkshops { get; set; }

    /// <summary>
    ///   منتجات اخري
    /// </summary>
    public string? OtherProduct { get; set; }

    public ICollection<ConsumptiveProductModel> ConsumptiveProduct { get; set; } = new List<ConsumptiveProductModel>();
    public ICollection<ConsumptiveSideEventModel> ConsumptiveSideEvent { get; set; } =
        new List<ConsumptiveSideEventModel>();
    public ICollection<ConsumptiveSponsorsModel> ConsumptiveSponsors { get; set; } =
        new List<ConsumptiveSponsorsModel>();
    public ICollection<ConsumptiveTargetEntitiesModel> ConsumptiveTargetEntities { get; set; } =
        new List<ConsumptiveTargetEntitiesModel>();
}
