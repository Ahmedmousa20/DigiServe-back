using core.Models.Services.Summit.Modification;

namespace core.Models.Services.Summit.AccompanyingConsumptives.Modification;

public class AccompanyingConsumptiveModificationPlaceModel : SummitModificationPlaceModel
{
    public ICollection<AccompanyingConsumptiveModificationHallModel> Halls { get; set; }
}
