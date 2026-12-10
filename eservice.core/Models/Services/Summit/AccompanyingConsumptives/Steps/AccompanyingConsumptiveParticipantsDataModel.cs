using core.Models.Services.Summit.AccompanyingConsumptives;
using core.Models.Services.Summit.Steps;

namespace core.Models.Services.Summit.AccompanyingConsumptive.New.Steps;

public class AccompanyingConsumptiveParticipantsDataModel : SummitParticipantsDataModel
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
    ///  المساحة الاجماليه المخطط تاجيرها للرعاه والمشاركين والداعمين
    /// </summary>
    public decimal? AmountOfRentedSpaceForParticipants { get; set; }

    /// <summary>
    /// هل يوجد فعالية مصاحبة للعرض
    /// </summary>
    public bool? HasAccompanyingEvents { get; set; }

    /// <summary>
    /// هل يوجد معرض مصاحب للفعالية خاص بالرعاة والمشاركين والداعمين فقط
    /// </summary>
    public bool? HasSponsorsAndParticipantsExhibition { get; set; }

    /// <summary>
    /// عدد الجهات العارضة داخل المملكة
    /// </summary>
    public int? LocalExhibitorsCount { get; set; }

    /// <summary>
    /// عدد الجهات العارضة خارج المملكة
    /// </summary>
    public int? InternationalExhibitorsCount { get; set; }

    /// <summary>
    /// المساحة الإجمالية المخطط تأجيرها للرعاة والمشاركين والداعمين
    /// </summary>
    public decimal? TotalPlannedAllocatedArea { get; set; }

    /// <summary>
    ///   منتجات اخري
    /// </summary>
    public string? OtherProduct { get; set; }

    public ICollection<SummitSponsorsModel> SummitSponsors { get; set; } = new List<SummitSponsorsModel>();

    public ICollection<SummitSideEventModel> SummitSideEvent { get; set; } = new List<SummitSideEventModel>();
    public ICollection<SummitTargetEntitiesModel> SummitTargetEntities { get; set; } =
        new List<SummitTargetEntitiesModel>();

    public ICollection<AccompanyingConsumptiveProductModel> AccompanyingConsumptiveProducts { get; set; } =
        new List<AccompanyingConsumptiveProductModel>();
}
