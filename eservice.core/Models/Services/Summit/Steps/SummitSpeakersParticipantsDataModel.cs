namespace core.Models.Services.Summit.Steps;

public class SummitSpeakersParticipantsDataModel
{
    // step 7

    /// <summary>
    /// عدد المشاركين الرجال المحليين (المتحدثين)
    /// </summary>
    public int? LocalMaleSpeakersCount { get; set; }

    /// <summary>
    /// عدد المشاركين الرجال الدوليين (المتحدثين)
    /// </summary>
    public int? InternationalMaleSpeakersCount { get; set; }

    /// <summary>
    /// عدد المشاركين النساء المحليين (المتحدثين)
    /// </summary>
    public int? LocalFemaleSpeakersCount { get; set; }

    /// <summary>
    /// عدد المشاركين النساء الدوليين (المتحدثين)
    /// </summary>
    public int? InternationalFemaleSpeakersCount { get; set; }

    /// <summary>
    /// عدد الدول المشاركة بالفعالية لكلا من المتحدث | الراعي
    /// </summary>
    public int? ParticipatingCountriesCountForSpeakerOrSponsor { get; set; }

    /// <summary>
    /// هل هناك متحدثين من المسجلين بالهيئة
    /// </summary>
    public bool? HasRegisteredAuthoritySpeakers { get; set; }

    /// <summary>
    /// هل هناك متحدثين خارجيين
    /// </summary>
    public bool? HasExternalSpeakers { get; set; }

    /// <summary>
    ///  ملف المتحدثين الخارجيين
    /// </summary>
    public string? ExternalSpeakersDocId { get; set; }
}
