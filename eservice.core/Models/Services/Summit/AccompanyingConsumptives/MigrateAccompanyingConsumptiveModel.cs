using core.Models.Services.Exhibition.Summits.New.WriteModels.Steps;

namespace core.Models.Services.Summit.AccompanyingConsumptives;

public class MigrateAccompanyingConsumptiveModel : MigrateSummitModel
{
    public SummitClassificationAndTitleModel? SummitClassificationAndTitle { get; set; }
}
