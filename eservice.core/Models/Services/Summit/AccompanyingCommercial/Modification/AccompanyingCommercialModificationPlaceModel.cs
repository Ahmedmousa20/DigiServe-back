using core.Models.Services.Summit.Modification;

namespace core.Models.Services.Summit.AccompanyingCommercials.Modification;

public class AccompanyingCommercialModificationPlaceModel : SummitModificationPlaceModel
{
    public new ICollection<AccompanyingCommercialModificationHallModel> Halls { get; set; } =
        new List<AccompanyingCommercialModificationHallModel>();
}
