using core.Models.Services.Summit.Forum.New.Steps;

namespace core.Models.Services.Summit.Forums;

public class MigrateForumModel : MigrateSummitModel
{
    public ForumClassificationAndTitleModel SummitClassificationAndTitle { get; set; }
}
