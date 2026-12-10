using core.Models.Services.Summit.Modification;

namespace core.Models.Services.Summit.Seminars.Modification;

public class SeminarModificationPlaceModel : SummitModificationPlaceModel
{
    public ICollection<SeminarModificationHallModel> Halls { get; set; }
}
