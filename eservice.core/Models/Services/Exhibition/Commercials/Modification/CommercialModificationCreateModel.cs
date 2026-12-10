using Core.Entities;
using core.Models.ReplyMessages;
using core.Models.services.Exhibition;
using core.Models.Services.Exhibition.Commercials.New.WriteModels.Steps;
using core.Models.Services.Exhibition.Modification;

namespace core.Models.Services.Exhibition.Commercials.Modification;

public class CommercialModificationCreateModel : TransactionEntityBaseWithoutReleations, IModelMarker
{
    public string? RequestNumber { get; set; } = default!;
    public int FKServiceId { get; set; } = default!;

    // specifiy that the incoming request number is for commercial modification or only Commercial or draft
    public bool? IsModificationRequestNumber { get; set; }

    public CommercialModificationModifiyToggelModel CommercialModifyToggle { get; set; }
    public CommercialModificationPlaceModel CommercialPlace { get; set; }
    public CommercialDateModel CommercialDate { get; set; }
    public ExhibitionDeclarationModel Declaration { get; set; }
    public ExhibitionReasonModificationModel CommercialModifyReason { get; set; }
    public ReplyMessageModel? Note { get; set; }
}
