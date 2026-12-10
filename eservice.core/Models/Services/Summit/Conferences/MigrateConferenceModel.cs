using core.Models.Services.Summit.Conference.New.Steps;

namespace core.Models.Services.Summit.Conferences;

public class MigrateConferenceModel : MigrateSummitModel
{
    public ConferenceClassificationAndTitleModel SummitClassificationAndTitle { get; set; }
}
