using core.Models.Services.Exhibition.New.WriteModels;

namespace core.Models.Services.Exhibition.Commercials.New.WriteModels.Steps;

public class CommercialDateModel : ExhibitionDateModel
{
    public TimeOnly? TimeFrom { get; set; }

    public TimeOnly? TimeTo { get; set; }
}
