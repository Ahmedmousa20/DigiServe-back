using core.Models.Services.Summit.Modification;

namespace core.Models.Services.Summit.Forums.Modification;

public class ForumModificationPlaceModel : SummitModificationPlaceModel
{
    public ICollection<ForumModificationHallModel> Halls { get; set; }
}
