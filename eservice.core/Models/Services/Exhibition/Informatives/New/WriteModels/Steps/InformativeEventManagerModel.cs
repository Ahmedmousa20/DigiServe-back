using core.Models.Services.Exhibition.New.WriteModels;

namespace core.Models.services.Exhibition.Informatives.Steps;

public class InformativeEventManagerModel : ExhibitionEventManagerModel
{
    public int? NumberOfPermanentJobs { get; set; }

    public int? NumberOfTemporaryJobs { get; set; }
}
