using core.Models.Services.Exhibition.Informatives;
using core.Models.Services.Exhibition.New.WriteModels;

namespace core.Models.services.Exhibition.Informatives.Steps;

public class InformativeMainDataModel : ExhibitionMainDataModel
{
    public string? DescriptionAr { get; set; } = default!;

    public string? Description { get; set; } = default!;

    public string? Goals { get; set; } = default!;
    public int FKServiceId { get; set; }

    public List<ProductServiceTypeModel>? ProductServiceType { get; set; } = new();
    public List<InformativeMediaCoverageLevelModel>? InformativeMediaCoverageLevels { get; set; } = new();
}
