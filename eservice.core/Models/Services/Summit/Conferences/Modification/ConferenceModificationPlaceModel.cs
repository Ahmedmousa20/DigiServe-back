using core.Models.Services.Summit.Modification;

namespace core.Models.Services.Summit.Conferences.Modification;

public class ConferenceModificationPlaceModel : SummitModificationPlaceModel
{
    public ICollection<ConferenceModificationHallModel> Halls { get; set; }
}
