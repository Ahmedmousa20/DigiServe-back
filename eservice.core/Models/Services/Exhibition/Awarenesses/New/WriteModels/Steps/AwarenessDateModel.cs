using core.Models.Services.Exhibition.New.WriteModels;

namespace core.Models.Services.Exhibition.Awarenesses.New.Steps;

public class AwarenessDateModel : ExhibitionDateModel
{
    public TimeOnly? TimeFrom { get; set; }

    public TimeOnly? TimeTo { get; set; }
}
