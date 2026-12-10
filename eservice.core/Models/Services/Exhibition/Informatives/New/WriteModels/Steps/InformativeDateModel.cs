using core.Models.Services.Exhibition.New.WriteModels;

namespace core.Models.services.Exhibition.Informatives.Steps;

public class InformativeDateModel : ExhibitionDateModel
{
    public TimeOnly? TimeFrom { get; set; }

    public TimeOnly? TimeTo { get; set; }
}
