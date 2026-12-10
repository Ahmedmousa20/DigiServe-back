using core.Models.Accounts.Speakers.WriteModels;
using core.Models.Admin.Lookup;
using core.Models.Admin.Master;
using core.Models.EconomicClassification;

namespace core.Models.Accounts.Speakers.ReadModels;

public sealed class ReadSpeakerEventModel : WriteSpeakerEventModel
{
    /// <summary>
    /// القسم
    /// </summary>
    public EconomicSectionModel EconomicSection { get; set; }

    /// <summary>
    /// المجموعة
    /// </summary>
    public ClassificationGroupModel ClassificationGroup { get; set; }

    /// <summary>
    ///الفئة
    /// </summary>
    public CategoryModel Category { get; set; }

    /// <summary>
    /// نوع الفعالية
    /// </summary>
    public ServiceModel Service { get; set; }

    /// <summary>
    /// دولة انعقاد الفعالية
    /// </summary>
    public LookupModel Country { get; set; }
}
