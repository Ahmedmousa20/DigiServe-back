using core.Models.Services.Summit;

namespace core.Models.Services.Exhibition.Summits.New.WriteModels.Steps;

public class SummitClassificationAndTitleModel
{
    public string? NameAr { get; set; } = default!;
    public string? NameEn { get; set; } = default!;

    /// <summary>
    ///  القسم
    /// </summary>
    public int? FKEconomicSectionId { get; set; }

    /// <summary>
    ///  المجموعه
    /// </summary>
    public int? FKClassificationGroupId { get; set; }

    /// <summary>
    ///  الفئه
    /// </summary>
    public int? FKCategoryId { get; set; }
    public string? DescriptionAr { get; set; } = default!;

    public string? Description { get; set; } = default!;

    public string? Goals { get; set; } = default!;

    /// <summary>
    ///  الرؤيه
    /// </summary>
    public string? Vision { get; set; }

    /// <summary>
    ///  الرساله
    /// </summary>
    public string? Message { get; set; }

    /// <summary>
    ///  الاسم المختصر
    /// </summary>
    public string? ShortName { get; set; }

    /// <summary>
    ///  الموقع الالكتروني
    /// </summary>
    public string? Website { get; set; }

    /// <summary>
    ///   عدد تكرار اقامه الفعاليه محليافى السنه
    /// </summary>
    public int? EventLocalOccurrencesPerYear { get; set; }

    /// <summary>
    ///   عدد تكرار اقامه الفعاليه دوليا فى السنه
    /// </summary>
    public int? EventUInternationalOccurrencesPerYear { get; set; }

    /// <summary>
    ///   وصف الموضوع
    /// </summary>
    public string? TopicDescription { get; set; } = default!;

    /// <summary>
    ///   هل الفعالية مكرره
    /// </summary>
    public bool? IsRepeated { get; set; }
    public int FKServiceId { get; set; }

    public ICollection<SummitInternationalPreviousEventLocationModel>? SummitInternationalPreviousEventLocation { get; set; } =
        new List<SummitInternationalPreviousEventLocationModel>();
    public ICollection<SummitLocalPreviousEventLocationModel>? SummitLocalPreviousEventLocation { get; set; } =
        new List<SummitLocalPreviousEventLocationModel>();

    public ICollection<SummitMediaCoverageLevelModel>? SummitMediaCoverageLevels { get; set; } =
        new List<SummitMediaCoverageLevelModel>();
}
