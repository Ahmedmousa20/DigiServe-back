using core.Models.Services.Summit.Steps;

namespace core.Models.Services.Summit.Conference.New.Steps;

public class ConferenceParticipantsDataModel : SummitParticipantsDataModel
{
    /// هل يوجد فعالية مصاحبة للعرض
    /// </summary>
    public bool? HasAccompanyingEvents { get; set; }

    /// <summary>
    ///هل يوجد معرض مصاحب للفعالية خاص بالرعاة و المشاركين و الداعمين فقط
    /// </summary>
    public bool? HasAccompanyingExhibition { get; set; }

    /// <summary>
    /// هل يوجد معرض مصاحب للفعالية خاص بالرعاة والمشاركين والداعمين فقط
    /// </summary>
    public bool? HasSponsorsAndParticipantsExhibition { get; set; }

    /// <summary>
    /// مقدار المساحة الاجماليه المخطط تاجيرها للرعاه والمشاركين والداعمين
    /// </summary>
    public decimal? AmountOfRentedSpaceForParticipants { get; set; }

    /// <summary>
    /// عدد الجهات العارضه داخل المملكه
    /// </summary>
    public int? InternationalParticipantsCount { get; set; }

    /// <summary>
    /// عدد الجهات العارضه خارج المملكه
    /// </summary>
    public int? LocalParticipantsCount { get; set; }
    public ICollection<SummitSponsorsModel> SummitSponsors { get; set; } = new List<SummitSponsorsModel>();

    public ICollection<SummitSideEventModel> SummitSideEvent { get; set; } = new List<SummitSideEventModel>();
    public ICollection<SummitTargetEntitiesModel> SummitTargetEntities { get; set; } =
        new List<SummitTargetEntitiesModel>();
}
