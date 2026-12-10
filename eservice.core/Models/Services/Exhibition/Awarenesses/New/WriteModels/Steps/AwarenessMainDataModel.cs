using core.Models.Admin.Master;
using core.Models.Services.Exhibition.New.WriteModels;

namespace core.Models.Services.Exhibition.Awarenesses.New.Steps;

public class AwarenessMainDataModel : ExhibitionMainDataModel
{
    public string? Goals { get; set; } = default!;
    public List<AwarenessProductServiceTypeModel>? ProductServiceType { get; set; } = new();
    public ServiceModel Service { get; set; } = new();
}
