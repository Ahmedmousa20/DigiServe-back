using core.Models.services.Exhibition;
using core.Models.Services.Exhibition.Commercials.New.WriteModels.Steps;
using core.Models.Services.Exhibition.Modification;
using Core.Entities;

namespace core.Models.Services.Exhibition.Commercials.Modification;

public class CommercialModificationReadModel : TransactionEntityBaseWithoutReleations, IModelMarker
{
    public string? NameAr { get; set; } = default!;
    public string? NameEn { get; set; } = default!;

    public string? ServiceNameAr { get; set; } = default!;
    public string? ServiceNameEn { get; set; } = default!;
    public string? StatusNameAr { get; set; } = default!;
    public string? StatusNameEn { get; set; } = default!;
    public string? AssigneeName { get; set; } = default!;
    public string? AssigneeNameAr { get; set; } = default!;
    public int? FKCommercialId { get; set; } = default!;
    public int? DurationDays { get; set; } = default!;
    public int? LocalAttendeesNumber { get; set; }
    public int? InternationalAttendeesNumber { get; set; }
    public string? RequestNumber { get; set; } = default!;
    public int FKServiceId { get; set; } = default!;

    // specifiy that the incoming request number is for commercial modification or only Commercial or draft
    public bool? IsModificationRequestNumber { get; set; }

    public CommercialModificationModifiyToggelModel CommercialModifyToggle { get; set; }
    public CommercialModificationPlaceModel CommercialPlace { get; set; }
    public CommercialDateModel CommercialDate { get; set; }
    public ExhibitionDeclarationModel Declaration { get; set; }
    public ExhibitionReasonModificationModel CommercialModifyReason { get; set; }
    public CommercialDetailsModel? CommercialDetails { get; set; }
}
