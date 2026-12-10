using core.Models.Services.Summit.Modification;

namespace core.Models.Services.Summit.Forums.Modification;

public class ForumModificationCreateModel : SummitModificationCreateModel
{
    public int? FKForumId { get; set; } = default!;

}
