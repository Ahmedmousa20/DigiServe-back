using core.Models.Services.Exhibition.Summits.New.WriteModels.Steps;

namespace core.Models.Services.Summit.AccompanyingConsumptive.New.Steps;

public class AccompanyingConsumptiveClassificationAndTitleModel : SummitClassificationAndTitleModel
{
    public ICollection<SummitInternationalPreviousEventLocationModel>? SummitInternationalPreviousEventLocation { get; set; } =
        new List<SummitInternationalPreviousEventLocationModel>();
    public ICollection<SummitLocalPreviousEventLocationModel>? AccompanyingConsumptiveLocalPreviousEventLocation { get; set; } =
        new List<SummitLocalPreviousEventLocationModel>();

    public ICollection<SummitMediaCoverageLevelModel>? AccompanyingConsumptiveMediaCoverageLevels { get; set; } =
        new List<SummitMediaCoverageLevelModel>();
}
