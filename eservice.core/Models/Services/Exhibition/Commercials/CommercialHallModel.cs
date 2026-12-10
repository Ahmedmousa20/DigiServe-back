using core.Models.services.Exhibition;

namespace core.Models.Services.Exhibition.Commercials;

public class CommercialHallModel : ExhibitionHallModel
{
    public int? FKCommercialId { get; set; }
}
