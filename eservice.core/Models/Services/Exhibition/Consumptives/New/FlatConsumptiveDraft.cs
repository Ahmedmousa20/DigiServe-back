using core.Models.services.Exhibition;
using core.Models.Services.Exhibition.Consumptives.Modification;
using core.Models.Services.Exhibition.Modification;

namespace core.Models.Services.Exhibition.Consumptives.New;

public class FlatConsumptiveDraft
{
    public ConsumptiveModificationModel? ConsumptiveModification { get; set; }
    public ExhibitionReasonModificationModel? ReasonModification { get; set; }
    public ExhibitionDeclarationModel? Declaration { get; set; }
}
