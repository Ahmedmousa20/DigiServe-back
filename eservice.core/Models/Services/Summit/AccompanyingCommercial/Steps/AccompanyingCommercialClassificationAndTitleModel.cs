using core.Models.Services.Exhibition.Summits.New.WriteModels.Steps;


namespace core.Models.Services.Summit.AccompanyingCommercial.New.Steps;

public class AccompanyingCommercialClassificationAndTitleModel : SummitClassificationAndTitleModel
{
    public ICollection<SummitInternationalPreviousEventLocationModel>? AccompanyingCommercialInternationalPreviousEventLocation { get; set; } =
        new List<SummitInternationalPreviousEventLocationModel>();
    public ICollection<SummitLocalPreviousEventLocationModel>? AccompanyingCommercialLocalPreviousEventLocation { get; set; } =
        new List<SummitLocalPreviousEventLocationModel>();

    public ICollection<SummitMediaCoverageLevelModel>? AccompanyingCommercialMediaCoverageLevels { get; set; } =
        new List<SummitMediaCoverageLevelModel>();
}
