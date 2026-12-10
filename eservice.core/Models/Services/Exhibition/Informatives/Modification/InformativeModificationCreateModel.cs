using Core.Entities;
using core.Models.ReplyMessages;
using core.Models.services.Exhibition;
using core.Models.services.Exhibition.Informatives.Steps;
using core.Models.Services.Exhibition.Modification;

namespace core.Models.Services.Exhibition.Informatives.Modification;

public class InformativeModificationCreateModel : TransactionEntityBaseWithoutReleations, IModelMarker
{
    public string? RequestNumber { get; set; } = default!;
    public int FKServiceId { get; set; } = default!;

    // specifiy that the incoming request number is for Informative modification or only Informative or draft
    public bool? IsModificationRequestNumber { get; set; }

    public InformativeModificationModifiyToggelModel InformativeModifyToggle { get; set; }
    public InformativeModificationPlaceModel InformativePlace { get; set; }
    public InformativeDateModel InformativeDate { get; set; }
    public ExhibitionDeclarationModel Declaration { get; set; }
    public ExhibitionReasonModificationModel InformativeModifyReason { get; set; }
    public ReplyMessageModel? Note { get; set; }
}
