using core.Models.Accounts.Speakers.WriteModels;
using core.Models.Admin.Lookup;
using core.Models.Orders;

namespace core.Models.Accounts.Speakers.ReadModels;

public sealed class ReadSpeakerModel : WriteSpeakerModel
{
    public int UserProfileId { get; set; }

    public int FkLinkedAccountId { get; set; }

    public string RequestNumber { get; set; }

    public DateTime CreationDate { get; set; }

    /// <summary>
    /// الجنسية
    /// </summary>
    public LookupModel Nationality { get; set; }

    /// <summary>
    ///  الجنس
    /// </summary>
    public LookupModel? Gender { get; set; }

    /// <summary>
    /// مستوي التعليم
    /// </summary>
    public LookupModel? EducationLevel { get; set; }

    /// <summary>
    /// المدينة
    /// </summary>
    public LookupModel? City { get; set; }

    /// <summary>
    /// المنطقة
    /// </summary>
    public LookupModel? Region { get; set; }

    /// <summary>
    /// بلد الاقامة
    /// </summary>
    public LookupModel? ResidenceCountry { get; set; }

    public List<ReadSpeakerEventModel> SpeakerEvents { get; set; }

    public LinkedAccountModel LinkedAccount { get; set; }
}
