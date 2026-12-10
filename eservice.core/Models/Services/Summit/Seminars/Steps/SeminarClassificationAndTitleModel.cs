using core.Models.Services.Exhibition.Summits.New.WriteModels.Steps;


namespace core.Models.Services.Summit.Seminar.New.Steps;

public class SeminarClassificationAndTitleModel : SummitClassificationAndTitleModel
{
    public ICollection<SummitInternationalPreviousEventLocationModel>? SeminarInternationalPreviousEventLocation { get; set; } =
        new List<SummitInternationalPreviousEventLocationModel>();
    public ICollection<SummitLocalPreviousEventLocationModel>? SeminarLocalPreviousEventLocation { get; set; } =
        new List<SummitLocalPreviousEventLocationModel>();

    public ICollection<SummitMediaCoverageLevelModel>? SeminarMediaCoverageLevels { get; set; } =
        new List<SummitMediaCoverageLevelModel>();
}
