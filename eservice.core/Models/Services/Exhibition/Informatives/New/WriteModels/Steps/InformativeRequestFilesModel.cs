using core.Models.Services.Exhibition.New.WriteModels;

namespace core.Models.Services.Exhibition.Informatives.New.WriteModels.Steps;

public class InformativeRequestFilesModel : ExhibitionRequestFilesModel
{
    public int? FkInformativeId { get; set; }
}
