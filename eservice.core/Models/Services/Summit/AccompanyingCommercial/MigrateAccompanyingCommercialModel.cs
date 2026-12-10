using core.Models.Services.Exhibition.Summits.New.WriteModels.Steps;

namespace core.Models.Services.Summit.AccompanyingCommercial;

public class MigrateAccompanyingCommercialModel : MigrateSummitModel
{
    public SummitClassificationAndTitleModel? SummitClassificationAndTitle { get; set; }
}
