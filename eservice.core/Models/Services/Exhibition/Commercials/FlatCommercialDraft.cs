using core.Models.services.Exhibition;
using core.Models.Services.Exhibition.Commercials.Modification;
using core.Models.Services.Exhibition.Modification;

namespace core.Models.Services.Exhibition.Commercials;

public class FlatCommercialDraft
{
    public CommercialModificationModel? CommercialModification { get; set; }
    public ExhibitionReasonModificationModel? ReasonModification { get; set; }
    public ExhibitionDeclarationModel? Declaration { get; set; }
}
