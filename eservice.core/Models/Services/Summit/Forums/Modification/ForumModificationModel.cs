using core.Models.Services.Summit.Modification;
using core.Models.Services.Summit.Steps;

namespace core.Models.Services.Summit.Forums.Modification;

//: ExhibitionModificationRequestModel
public class ForumModificationModel : SummitModificationModel
{
    public int? FKForumId { get; set; } = default!;
    public SummitModificationModifiyToggelModel ForumModifiyToggel { get; set; }
    public ForumModificationPlaceModel ForumModificationPlace { get; set; }
    public SummitDateModel ForumDate { get; set; }
}
