using core.Models.Services.Exhibition.New.WriteModels;

namespace core.Models.Services.Exhibition.Commercials.New.WriteModels.Steps;

public class CommercialRequestFilesModel : ExhibitionRequestFilesModel
{
    public int? FkCommercialId { get; set; }
}
