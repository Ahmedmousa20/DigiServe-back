using core.Models.EditServices.Exhibition.EditedInformative;
using core.Models.services.Exhibition;
using core.Models.Services.Exhibition.Modification;

namespace core.Models.Services.Exhibition.Informatives;

public class FlatInformativeDraft
{
    public InformativeModificationModel? InformativeModificationModel { get; set; }
    public ExhibitionReasonModificationModel? ReasonModification { get; set; }
    public ExhibitionDeclarationModel? Declaration { get; set; }
}
