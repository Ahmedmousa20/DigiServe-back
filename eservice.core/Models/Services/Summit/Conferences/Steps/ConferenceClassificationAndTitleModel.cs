using core.Models.Services.Exhibition.Summits.New.WriteModels.Steps;


namespace core.Models.Services.Summit.Conference.New.Steps;

public class ConferenceClassificationAndTitleModel : SummitClassificationAndTitleModel
{
    public ICollection<SummitInternationalPreviousEventLocationModel>? SummitInternationalPreviousEventLocation { get; set; } =
        new List<SummitInternationalPreviousEventLocationModel>();
    public ICollection<SummitLocalPreviousEventLocationModel>? SummitLocalPreviousEventLocation { get; set; } =
        new List<SummitLocalPreviousEventLocationModel>();

    public ICollection<SummitMediaCoverageLevelModel>? SummitMediaCoverageLevels { get; set; } =
        new List<SummitMediaCoverageLevelModel>();
}
