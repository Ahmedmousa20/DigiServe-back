using Core.Entities;
using core.Models.EditServices.Exhibition.LicensingOfficerEditRequest;
using core.Models.services.Exhibition;
using core.Models.services.Exhibition.Informatives.Steps;
using core.Models.Services.Exhibition.Modification;

namespace core.Models.Services.Exhibition.Informatives.Modification;

public class InformativeModificationReadModel : TransactionEntityBaseWithoutReleations, IModelMarker
{
    public string? NameAr { get; set; } = default!;
    public string? NameEn { get; set; } = default!;

    public string? ServiceNameAr { get; set; } = default!;
    public string? ServiceNameEn { get; set; } = default!;
    public string? StatusNameAr { get; set; } = default!;
    public string? StatusNameEn { get; set; } = default!;
    public string? AssigneeName { get; set; } = default!;
    public string? AssigneeNameAr { get; set; } = default!;
    public int? FKInformativeId { get; set; } = default!;
    public int? DurationDays { get; set; } = default!;
    public int? LocalAttendeesNumber { get; set; }
    public int? InternationalAttendeesNumber { get; set; }
    public string? RequestNumber { get; set; } = default!;
    public int FKServiceId { get; set; } = default!;

    // specifiy that the incoming request number is for Informative modification or only Informative or draft
    public bool? IsModificationRequestNumber { get; set; }

    public InformativeModificationModifiyToggelModel InformativeModifyToggle { get; set; }
    public InformativeModificationPlaceModel InformativePlace { get; set; }
    public InformativeDateModel InformativeDate { get; set; }
    public ExhibitionDeclarationModel Declaration { get; set; }
    public ExhibitionReasonModificationModel InformativeModifyReason { get; set; }
    public InformativeDetailsModel? InformativeDetails { get; set; }
}
