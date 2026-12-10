using core.Models.Services.Exhibition.Summits.New.WriteModels.Steps;

namespace core.Models.Services.Summit.Seminars.Modification;

public class MigrateSeminarModel : MigrateSummitModel
{
    public SummitClassificationAndTitleModel SummitClassificationAndTitle { get; set; }
}
